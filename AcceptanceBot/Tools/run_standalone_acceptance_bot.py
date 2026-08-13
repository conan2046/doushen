#!/usr/bin/env python3
import argparse
import hashlib
import json
import os
import subprocess
import time
from datetime import datetime, timezone
from pathlib import Path


DEFAULT_MODULE = "standalone.pet_equipment.vertical_slice"
MODULE_ACTIONS = {
    "standalone.login_defaults.profile": {
        "A": ["snapshot_fixture", "open_profile", "save_revision", "reload_profile", "assert_identity"],
        "B": ["load_restart", "assert_identity", "restore_fixture", "assert_residual_zero"],
    },
    "standalone.pet_equipment.vertical_slice": {
        "A": ["snapshot_equipment_fixture", "open_equipment_bag", "equip_selected_item", "assert_equipped", "persist_equipment_state"],
        "B": ["load_equipment_restart", "assert_equipped", "unequip_selected_item", "assert_unequipped", "restore_equipment_fixture", "assert_equipment_residual_zero"],
    },
}


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def sha_bytes(value: bytes) -> str:
    return hashlib.sha256(value).hexdigest().upper()


def read_json(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def write_json(path: Path, value: object) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_suffix(path.suffix + ".tmp")
    with temporary.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(json.dumps(value, ensure_ascii=False, indent=2) + "\n")
    os.replace(temporary, path)


def artifact_manifest(build_dir: Path) -> tuple[int, str]:
    rows = []
    for path in sorted((p for p in build_dir.rglob("*") if p.is_file()), key=lambda p: p.relative_to(build_dir).as_posix()):
        relative = path.relative_to(build_dir).as_posix()
        rows.append(f"{relative}|{path.stat().st_size}|{sha256(path)}\n")
    return len(rows), sha_bytes("".join(rows).encode("utf-8"))


def restore_interrupted_fixture(output: Path) -> list[str]:
    errors = []
    fixture_path = output / "fixture_state.json"
    backup_path = output / "original_profile.bin"
    if not fixture_path.exists():
        equipment_fixture = output / "equipment_fixture_state.json"
        equipment_backup = output / "original_pet_equipment.bin"
        if not equipment_fixture.exists():
            return errors
        try:
            fixture = read_json(equipment_fixture)
            state = Path(fixture["profilePath"])
            if fixture["originalExisted"]:
                if not equipment_backup.is_file() or sha256(equipment_backup) != fixture["originalSha256"]:
                    raise RuntimeError("interrupted equipment backup missing or SHA mismatch")
                state.parent.mkdir(parents=True, exist_ok=True)
                temporary = state.with_suffix(state.suffix + ".bot-python-restore")
                temporary.write_bytes(equipment_backup.read_bytes())
                os.replace(temporary, state)
            elif state.exists():
                state.unlink()
            equipment_fixture.unlink(missing_ok=True); equipment_backup.unlink(missing_ok=True)
            for path in state.parent.glob("pet_equipment.json.*"):
                if any(token in path.name.lower() for token in ("tmp", "backup", "restore")): path.unlink(missing_ok=True)
        except Exception as exception:
            errors.append(str(exception))
        return errors
    try:
        fixture = read_json(fixture_path)
        profile = Path(fixture["profilePath"])
        original_existed = bool(fixture["originalExisted"])
        original_sha = fixture["originalSha256"]
        if original_existed:
            if not backup_path.is_file() or sha256(backup_path) != original_sha:
                raise RuntimeError("interrupted Bot backup missing or SHA mismatch")
            profile.parent.mkdir(parents=True, exist_ok=True)
            temporary = profile.with_suffix(profile.suffix + ".bot-python-restore")
            temporary.write_bytes(backup_path.read_bytes())
            os.replace(temporary, profile)
            if sha256(profile) != original_sha:
                raise RuntimeError("interrupted Bot profile restore SHA mismatch")
        elif profile.exists():
            profile.unlink()
        fixture_path.unlink(missing_ok=True)
        backup_path.unlink(missing_ok=True)
        for path in profile.parent.glob("singleplayer.json.*"):
            lowered = path.name.lower()
            if ".tmp" in lowered or "backup" in lowered or "restore" in lowered:
                path.unlink(missing_ok=True)
    except Exception as exception:
        errors.append(str(exception))
    return errors


def run_phase(executable: Path, output: Path, phase: str, module: str) -> tuple[int, int, float]:
    log = output / f"phase_{phase.lower()}.log"
    command = [
        str(executable),
        "-screen-width", "1334",
        "-screen-height", "750",
        "-screen-fullscreen", "0",
        "-logFile", str(log),
        f"--projectx-bot-module={module}",
        f"--projectx-bot-phase={phase}",
        "--projectx-bot-mode=safe",
        f"--projectx-bot-dir={output}",
    ]
    started = time.monotonic()
    process = subprocess.Popen(command, cwd=executable.parent)
    try:
        exit_code = process.wait(timeout=90)
    except subprocess.TimeoutExpired:
        process.kill()
        process.wait(timeout=10)
        raise RuntimeError(f"Bot phase {phase} timed out")
    return process.pid, exit_code, time.monotonic() - started


def validate_phase(report: dict, phase: str, pid: int, exit_code: int, module: str) -> list[str]:
    failures = []
    if exit_code != 0:
        failures.append(f"phase {phase} exit code {exit_code}")
    if report.get("success") is not True or report.get("phase") != phase or report.get("processId") != pid:
        failures.append(f"phase {phase} report identity or success mismatch")
    if report.get("moduleId") != module or report.get("mode") != "safe":
        failures.append(f"phase {phase} module/mode mismatch")
    steps = report.get("steps") or []
    actions = [step.get("actionId") for step in steps]
    if actions != MODULE_ACTIONS[module][phase]:
        failures.append(f"phase {phase} action sequence mismatch: {actions}")
    if any(step.get("eventSystemInvoked") is not True or step.get("callbackDelta") != 1 or step.get("success") is not True for step in steps):
        failures.append(f"phase {phase} did not use exactly one real EventSystem callback per step")
    if report.get("completedActionCount") != len(MODULE_ACTIONS[module][phase]) or report.get("eventSystemActionCount") != len(MODULE_ACTIONS[module][phase]):
        failures.append(f"phase {phase} action counters mismatch")
    if module == DEFAULT_MODULE:
        if report.get("equipmentHarnessPanelOpened") is not True or report.get("actualUiClaim") != "acceptance_harness_pet_equipment_panel_opened":
            failures.append(f"phase {phase} equipment acceptance panel claim drift")
    elif report.get("actualLoginUiOpened") is not False or report.get("actualLoginUiStatus") != "harness_only_login_ui_not_opened":
        failures.append(f"phase {phase} actual login UI claim drift")
    return failures


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    parser.add_argument("--module", choices=sorted(MODULE_ACTIONS), default=DEFAULT_MODULE)
    args = parser.parse_args()
    workspace = Path(args.workspace).resolve()
    module = args.module
    unity = workspace / "unity_game"
    generated = unity / "Generated/AcceptanceBot/standalone-dev-m3"
    build_report_path = generated / "player_build_report.json"
    output = unity / ".local/AcceptanceBot/standalone-dev-m3"
    output.mkdir(parents=True, exist_ok=True)
    failures = restore_interrupted_fixture(output)
    if failures:
        raise SystemExit(" | ".join(failures))
    for name in ["phase_a_runtime.json", "phase_b_runtime.json", "phase_a.log", "phase_b.log", "phase_b_bot.png"]:
        (output / name).unlink(missing_ok=True)
    build = read_json(build_report_path)
    if build.get("success") is not True or build.get("buildResult") != "Succeeded" or build.get("actionableWarnings") != 0 or build.get("totalErrors") != 0:
        failures.append("Bot Player build report is not clean")
    if len(build.get("transportWarnings") or []) != build.get("totalWarnings"):
        failures.append("Bot Player raw warnings were not fully classified")
    if build.get("developmentBuild") is not False or build.get("networkPermissionExpected") is not False:
        failures.append("Bot Player must be non-Development and require no network permission")
    executable = Path(build.get("executablePath", ""))
    build_dir = Path(build.get("buildDirectory", ""))
    if not executable.is_file() or not build_dir.is_dir():
        failures.append("Bot Player build output is missing")
    elif build_dir.name != "standalone-dev-m3-bot":
        failures.append("Bot Player build path is not stable")
    else:
        count, manifest_sha = artifact_manifest(build_dir)
        if count != build.get("playerArtifactCount") or manifest_sha != build.get("playerArtifactManifestSha256"):
            failures.append("Bot Player artifact manifest drift")
        for artifact in build.get("criticalArtifacts") or []:
            path = build_dir / artifact["path"]
            if not path.is_file() or path.stat().st_size != artifact["size"] or sha256(path) != artifact["sha256"]:
                failures.append("critical Bot artifact drift: " + artifact["path"])
    registry = unity / "game/kapai/Assets/StreamingAssets/ProjectX/AcceptanceBot/registry.json"
    audit = generated / "source_audit_report.json"
    contract = generated / "contract_report.json"
    if sha256(registry) != build.get("botRegistrySha256") or sha256(audit) != build.get("sourceAuditSha256") or sha256(contract) != build.get("contractReportSha256"):
        failures.append("Bot build/source evidence SHA binding drift")

    phase_a = phase_b = {}
    pid_a = pid_b = exit_a = exit_b = None
    duration_a = duration_b = None
    try:
        if failures:
            raise RuntimeError("preflight failed")
        pid_a, exit_a, duration_a = run_phase(executable, output, "A", module)
        phase_a = read_json(output / "phase_a_runtime.json")
        failures.extend(validate_phase(phase_a, "A", pid_a, exit_a, module))
        if failures:
            raise RuntimeError("phase A failed")
        pid_b, exit_b, duration_b = run_phase(executable, output, "B", module)
        phase_b = read_json(output / "phase_b_runtime.json")
        failures.extend(validate_phase(phase_b, "B", pid_b, exit_b, module))
        if pid_a == pid_b:
            failures.append("Bot phases did not run in distinct Player processes")
        if phase_a.get("phaseASaveSha256") != phase_b.get("phaseBLoadedSha256"):
            failures.append("Bot cross-process profile SHA mismatch")
        if phase_b.get("restartPersistenceVerified") is not True:
            failures.append("Bot restart persistence was not verified")
        if phase_b.get("fixtureRestored") is not True or phase_b.get("residualTemporaryFiles") != 0 or phase_b.get("residualFixtureFiles") != 0:
            failures.append("Bot fixture restoration or residual-zero gate failed")
        screenshot = output / "phase_b_bot.png"
        if not screenshot.is_file() or screenshot.stat().st_size == 0:
            failures.append("Bot phase B screenshot missing")
    except Exception as exception:
        if str(exception) not in {"preflight failed", "phase A failed"}:
            failures.append(str(exception))
    finally:
        failures.extend(restore_interrupted_fixture(output))

    report = {
        "schema_version": "projectx-standalone-acceptance-bot-report-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "completion_state": "accepted" if not failures else "failed",
        "accepted": not failures,
        "module_id": module,
        "mode": "safe",
        "execution": "serial",
        "development_build": build.get("developmentBuild"),
        "network_permission_expected": build.get("networkPermissionExpected"),
        "build_raw_warnings": build.get("totalWarnings"),
        "build_transport_warnings": len(build.get("transportWarnings") or []),
        "build_actionable_warnings": build.get("actionableWarnings"),
        "stable_build_path": build_dir.name == "standalone-dev-m3-bot" if build_dir else False,
        "player_processes_distinct": pid_a is not None and pid_b is not None and pid_a != pid_b,
        "phase_a_process_id": pid_a,
        "phase_b_process_id": pid_b,
        "phase_a_exit_code": exit_a,
        "phase_b_exit_code": exit_b,
        "phase_a_duration_seconds": duration_a,
        "phase_b_duration_seconds": duration_b,
        "phase_a": phase_a,
        "phase_b": phase_b,
        "real_event_system_actions": (phase_a.get("eventSystemActionCount", 0) + phase_b.get("eventSystemActionCount", 0)) if phase_a and phase_b else 0,
        "expected_event_system_actions": sum(len(v) for v in MODULE_ACTIONS[module].values()),
        "cross_process_profile_sha_exact": bool(phase_a and phase_b and phase_a.get("phaseASaveSha256") == phase_b.get("phaseBLoadedSha256")),
        "fixture_restored": phase_b.get("fixtureRestored") if phase_b else False,
        "residual_temporary_files": phase_b.get("residualTemporaryFiles") if phase_b else None,
        "residual_fixture_files": phase_b.get("residualFixtureFiles") if phase_b else None,
        "actual_login_ui_opened": False,
        "actual_login_ui_status": "harness_only_login_ui_not_opened",
        "equipment_harness_panel_opened": phase_a.get("equipmentHarnessPanelOpened") is True and phase_b.get("equipmentHarnessPanelOpened") is True if phase_a and phase_b else False,
        "actual_ui_claim": "acceptance_harness_pet_equipment_panel_opened" if module == DEFAULT_MODULE else "harness_only_login_ui_not_opened",
        "same_batch": {
            "player_build_report_sha256": sha256(build_report_path),
            "source_audit_report_sha256": sha256(audit),
            "contract_report_sha256": sha256(contract),
            "registry_sha256": sha256(registry),
            "identity_screenshot_sha256": sha256(output / "phase_b_bot.png") if (output / "phase_b_bot.png").is_file() else None,
        },
        "strict_failures": failures,
    }
    write_json(generated / "bot_acceptance_report.json", report)
    print(json.dumps({"accepted": report["accepted"], "phase_a_pid": pid_a, "phase_b_pid": pid_b, "failures": failures}, ensure_ascii=False))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
