#!/usr/bin/env python3
"""Run the M2 standalone data/profile acceptance across two Player processes."""

from __future__ import annotations

import argparse
import hashlib
import json
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path


KNOWN_LOCAL_FILES = (
    "fixture_state.json",
    "original_profile.bin",
    "phase_a_runtime.json",
    "phase_b_runtime.json",
    "phase_a.log",
    "phase_b.log",
    "phase_b_target_identity.png",
)


def write_text_lf(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(content)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def load_json(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8-sig"))


def artifact(build: dict, suffix: str) -> dict | None:
    normalized = suffix.replace("\\", "/").lower()
    matches = [item for item in build.get("playerArtifacts", []) if item["path"].lower().endswith(normalized)]
    return matches[0] if len(matches) == 1 else None


def run_phase(executable: Path, phase: str, local_dir: Path, timeout: int) -> tuple[int, Path]:
    log_path = local_dir / f"phase_{phase.lower()}.log"
    command = [
        str(executable),
        f"--projectx-acceptance-phase={phase}",
        f"--projectx-acceptance-dir={local_dir}",
        "-screen-fullscreen", "0",
        "-screen-width", "1334",
        "-screen-height", "750",
        "-logFile", str(log_path),
    ]
    completed = subprocess.run(command, cwd=executable.parent, timeout=timeout, check=False)
    return completed.returncode, log_path


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", type=Path, required=True)
    parser.add_argument("--build-id", default="standalone-dev-m2")
    parser.add_argument("--timeout", type=int, default=90)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    unity_root = workspace / "unity_game"
    generated = unity_root / "Generated/DataPipeline" / args.build_id
    build_report_path = generated / "player_build_report.json"
    final_path = generated / "player_acceptance_report.json"
    local_dir = unity_root / ".local/DataPipeline/player-acceptance" / args.build_id
    local_dir.mkdir(parents=True, exist_ok=True)
    for name in KNOWN_LOCAL_FILES:
        path = local_dir / name
        if path.is_file():
            path.unlink()
        temporary = path.with_suffix(path.suffix + ".tmp")
        if temporary.is_file():
            temporary.unlink()

    failures: list[str] = []
    warnings: list[str] = []
    phase_a = phase_b = {}
    phase_a_exit = phase_b_exit = -999
    phase_a_log = local_dir / "phase_a.log"
    phase_b_log = local_dir / "phase_b.log"

    if not build_report_path.is_file():
        failures.append("Player build report missing")
        build = {}
        executable = Path()
    else:
        build = load_json(build_report_path)
        if not build.get("success") or build.get("totalErrors") != 0 or build.get("totalWarnings") != 0:
            failures.append("Player build report is not clean")
        executable = Path(build.get("executablePath", ""))
        if not executable.is_file():
            failures.append("Player executable missing")

    verified_artifacts = []
    if not failures:
        build_root = Path(build["buildDirectory"])
        for item in build.get("playerArtifacts", []):
            path = build_root / item["path"]
            if not path.is_file() or path.stat().st_size != item["size"] or sha256(path) != item["sha256"]:
                failures.append("Player artifact drifted: " + item["path"])
            verified_artifacts.append(item)
        for required in (
            "ProjectXStandaloneDataAcceptance.exe",
            "Managed/Assembly-CSharp.dll",
            "Plugins/x86_64/xlua.dll",
            "StreamingAssets/ProjectX/Data/standalone-dev/catalog.json",
        ):
            if artifact(build, required) is None:
                failures.append("Required Player artifact is missing or ambiguous: " + required)

    if not failures:
        try:
            phase_a_exit, phase_a_log = run_phase(executable, "A", local_dir, args.timeout)
        except subprocess.TimeoutExpired:
            failures.append("Player phase A timed out")
        phase_a_path = local_dir / "phase_a_runtime.json"
        if phase_a_path.is_file():
            phase_a = load_json(phase_a_path)
        else:
            failures.append("Player phase A runtime report missing")
        if phase_a_exit != 0:
            failures.append(f"Player phase A exit code {phase_a_exit}")
        if phase_a and not phase_a.get("success"):
            failures.append("Player phase A runtime assertions failed")

    # Phase B is also the recovery path. Run it whenever phase A left fixture state.
    if (local_dir / "fixture_state.json").is_file():
        try:
            phase_b_exit, phase_b_log = run_phase(executable, "B", local_dir, args.timeout)
        except subprocess.TimeoutExpired:
            failures.append("Player phase B timed out")
        phase_b_path = local_dir / "phase_b_runtime.json"
        if phase_b_path.is_file():
            phase_b = load_json(phase_b_path)
        else:
            failures.append("Player phase B runtime report missing")
        if phase_b_exit != 0:
            failures.append(f"Player phase B exit code {phase_b_exit}")
        if phase_b and not phase_b.get("success"):
            failures.append("Player phase B runtime assertions failed")
    else:
        failures.append("Phase A did not leave recovery fixture state for phase B")

    screenshot = local_dir / "phase_b_target_identity.png"
    if not screenshot.is_file():
        failures.append("Phase B identity screenshot missing")
    if phase_a and phase_b:
        if phase_a.get("processId") == phase_b.get("processId"):
            failures.append("Phase A and B did not use distinct Player processes")
        if not phase_b.get("restartPersistenceVerified"):
            failures.append("Cross-process persistence was not verified")
        if not phase_b.get("fixtureRestored") or phase_b.get("residualTemporaryFiles") != 0:
            failures.append("Fixture restore/residual gate failed")
        if phase_a.get("profileAfterSha256") != phase_b.get("profileBeforeSha256"):
            failures.append("Phase A/B save SHA is not identical")
        if phase_a.get("catalogSha256") != build.get("catalogSha256") or phase_b.get("catalogSha256") != build.get("catalogSha256"):
            failures.append("Runtime catalog SHA does not match Player build")
        profile_path = Path(phase_b.get("profilePath", ""))
        if phase_b.get("originalExisted"):
            if not profile_path.is_file() or sha256(profile_path) != phase_b.get("originalSha256"):
                failures.append("Original profile was not restored byte-for-byte")
        elif profile_path.is_file():
            failures.append("Acceptance-created profile remains after restore")

    residual_fixture_files = sum((local_dir / name).is_file() for name in ("fixture_state.json", "original_profile.bin"))
    if residual_fixture_files:
        failures.append("Sensitive fixture backup/state remains after phase B")

    def evidence(path: Path) -> dict:
        return {
            "path": path.as_posix(),
            "size": path.stat().st_size if path.is_file() else 0,
            "sha256": sha256(path) if path.is_file() else "",
        }

    accepted = not failures and bool(phase_a) and bool(phase_b)
    final = {
        "schema_version": "projectx-standalone-player-acceptance-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "scope": "standalone.login_defaults and local profile cross-process persistence",
        "completion_state": "accepted" if accepted else "runtime_passed",
        "coded": True,
        "protocol_state": "not_applicable",
        "runtime_passed": bool(phase_a.get("success")) and bool(phase_b.get("restartPersistenceVerified")),
        "accepted": accepted,
        "actual_login_ui_opened": False,
        "actual_login_ui_status": "frozen_not_claimed",
        "target_ui_identity": phase_b.get("targetUiIdentity", ""),
        "target_ui_identity_matched": bool(phase_b.get("targetUiIdentityMatched")),
        "player_processes_distinct": bool(phase_a and phase_b and phase_a.get("processId") != phase_b.get("processId")),
        "phase_a_exit_code": phase_a_exit,
        "phase_b_exit_code": phase_b_exit,
        "phase_a": phase_a,
        "phase_b": phase_b,
        "same_batch": {
            "player_build_report": evidence(build_report_path),
            "player_executable": evidence(executable) if executable.is_file() else {"path": str(executable), "size": 0, "sha256": ""},
            "assembly_csharp": artifact(build, "Managed/Assembly-CSharp.dll"),
            "xlua_native": artifact(build, "Plugins/x86_64/xlua.dll"),
            "catalog_in_player": artifact(build, "StreamingAssets/ProjectX/Data/standalone-dev/catalog.json"),
            "source_manifest_sha256": build.get("sourceManifestSha256", ""),
            "source_lua_sha256": build.get("sourceLuaSha256", ""),
            "acceptance_lua_sha256": build.get("acceptanceLuaSha256", ""),
            "data_service_sha256": build.get("dataServiceSha256", ""),
            "player_bridge_sha256": build.get("playerBridgeSha256", ""),
            "phase_a_runtime_report": evidence(local_dir / "phase_a_runtime.json"),
            "phase_b_runtime_report": evidence(local_dir / "phase_b_runtime.json"),
            "phase_a_log": evidence(phase_a_log),
            "phase_b_log": evidence(phase_b_log),
            "identity_screenshot": evidence(screenshot),
        },
        "fixture": {
            "original_existed": phase_b.get("originalExisted") if phase_b else None,
            "original_sha256": phase_b.get("originalSha256", "") if phase_b else "",
            "phase_a_save_sha256": phase_a.get("profileAfterSha256", "") if phase_a else "",
            "phase_b_loaded_sha256": phase_b.get("profileBeforeSha256", "") if phase_b else "",
            "restored_sha256": phase_b.get("profileRestoredSha256", "") if phase_b else "",
            "residual_temporary_files": phase_b.get("residualTemporaryFiles", -1) if phase_b else -1,
            "residual_fixture_files": residual_fixture_files,
        },
        "strict_failures": sorted(set(failures)),
        "warnings": warnings,
    }
    generated.mkdir(parents=True, exist_ok=True)
    write_text_lf(final_path, json.dumps(final, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({
        "accepted": accepted,
        "completion_state": final["completion_state"],
        "phase_a_exit_code": phase_a_exit,
        "phase_b_exit_code": phase_b_exit,
        "player_processes_distinct": final["player_processes_distinct"],
        "fixture": final["fixture"],
        "strict_failures": final["strict_failures"],
        "report": final_path.relative_to(workspace).as_posix(),
    }, ensure_ascii=False, indent=2))
    return 1 if args.strict and not accepted else 0


if __name__ == "__main__":
    sys.exit(main())
