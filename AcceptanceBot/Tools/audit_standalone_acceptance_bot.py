#!/usr/bin/env python3
import argparse
import hashlib
import json
import re
from datetime import datetime, timezone
from pathlib import Path


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def write_json(path: Path, value: object) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(json.dumps(value, ensure_ascii=False, indent=2) + "\n")


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = Path(args.workspace).resolve()
    unity = workspace / "unity_game"
    bot = workspace / "client/ProjectX/src/Logic/SelfTestBot.lua"
    coverage = workspace / "client/ProjectX/src/Logic/modules_coverage.lua"
    registry_path = unity / "game/kapai/Assets/StreamingAssets/ProjectX/AcceptanceBot/registry.json"
    schema_path = unity / "AcceptanceBot/Schemas/standalone_acceptance_bot_registry.schema.json"
    scenario_path = unity / "game/kapai/Assets/ProjectX/Lua/Resources/ProjectXLua/Acceptance/standalone_bot_login_profile.lua.txt"
    required = [bot, coverage, registry_path, schema_path, scenario_path]
    failures = [f"missing: {path}" for path in required if not path.is_file()]
    if failures:
        for failure in failures:
            print(failure)
        return 2

    bot_text = bot.read_text(encoding="utf-8")
    coverage_text = coverage.read_text(encoding="utf-8")
    registry = json.loads(registry_path.read_text(encoding="utf-8"))
    modules = registry.get("modules") or []
    if registry.get("schema_version") != "projectx-standalone-acceptance-bot-registry-v1":
        failures.append("registry schema version mismatch")
    if registry.get("default_mode") != "safe" or registry.get("execution") != "serial":
        failures.append("registry must be serial safe mode")
    ids = [module.get("id") for module in modules]
    if len(ids) != len(set(ids)) or not ids:
        failures.append("registry module IDs must be unique and non-empty")
    forbidden = re.compile(r"(?:pos\s*=\s*999|id\s*=\s*0|empty[_ -]?reply|safe[_ -]?failure)", re.I)
    for module in modules:
        if module.get("safe") is not True or module.get("destructive") is not False:
            failures.append(f"module is not safe/non-destructive: {module.get('id')}")
        if module.get("actual_ui_claim") not in {"harness_only_login_ui_not_opened", "acceptance_harness_pet_equipment_panel_opened"}:
            failures.append(f"module UI claim drift: {module.get('id')}")
        phase_actions = list(module.get("phase_a_actions") or []) + list(module.get("phase_b_actions") or [])
        if list(dict.fromkeys(phase_actions)) != list(module.get("required_actions") or []):
            failures.append(f"phase action union drift: {module.get('id')}")
        serialized = json.dumps(module, ensure_ascii=False)
        if forbidden.search(serialized):
            failures.append(f"forbidden placeholder behavior in registry: {module.get('id')}")

    source_audit = {
        "schema_version": "projectx-standalone-bot-source-audit-v1",
        "generated_at_utc": datetime.now(timezone.utc).isoformat(),
        "read_only_sources": [
            {"path": "client/ProjectX/src/Logic/SelfTestBot.lua", "sha256": sha256(bot), "lines": len(bot_text.splitlines())},
            {"path": "client/ProjectX/src/Logic/modules_coverage.lua", "sha256": sha256(coverage), "lines": len(coverage_text.splitlines())},
        ],
        "source_module_count": len(re.findall(r'Coverage\.modules\["', coverage_text)),
        "source_capabilities": {
            "serial_dispatch": "DelayToCallFunc chain",
            "modes": ["safe", "deep"],
            "module_selection": "selftest.on",
            "windowed_log_analysis": "local_protocol.log sequence window",
            "summary_verdicts": ["PASS", "WARN", "FAIL"],
        },
        "not_reused": [
            "Cocos Director and Utils:OpenFunction dependencies",
            "live protocol dispatch and server reply assumptions",
            "placeholder id=0 or pos=999 destructive actions",
            "empty-list or generic one-byte replies as functional success",
            "persistent done file as a substitute for fresh acceptance",
        ],
        "source_placeholder_lexical_hits": {
            "id_zero": len(re.findall(r"id=0|\(0[,)]", coverage_text)),
            "pos_999": len(re.findall(r"pos=999|\(999[,)]", coverage_text)),
            "empty_list": len(re.findall(r"空列表", coverage_text)),
        },
        "failures": [],
    }
    contract = {
        "schema_version": "projectx-standalone-bot-contract-report-v1",
        "generated_at_utc": datetime.now(timezone.utc).isoformat(),
        "registry_path": registry_path.relative_to(unity).as_posix(),
        "registry_sha256": sha256(registry_path),
        "schema_sha256": sha256(schema_path),
        "scenario_sha256": sha256(scenario_path),
        "module_count": len(modules),
        "action_count": sum(len(module.get("required_actions") or []) for module in modules),
        "execution": registry.get("execution"),
        "default_mode": registry.get("default_mode"),
        "player_required": True,
        "development_player_required": False,
        "network_permission_required": False,
        "stable_build_path_required": True,
        "real_event_system_required": True,
        "state_sha_before_after_required": True,
        "fixture_restore_required": True,
        "residual_zero_required": True,
        "actual_login_ui_opened": False,
        "failures": failures,
    }
    source_audit["failures"] = list(failures)
    generated = unity / "Generated/AcceptanceBot/standalone-dev-m3"
    write_json(generated / "source_audit_report.json", source_audit)
    write_json(generated / "contract_report.json", contract)
    print(json.dumps({"modules": len(modules), "actions": contract["action_count"], "failures": failures}, ensure_ascii=False))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
