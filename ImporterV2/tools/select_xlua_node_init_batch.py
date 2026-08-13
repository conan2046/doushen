#!/usr/bin/env python3
"""Pin constructor-reachable original Lua node-query modules for xLua acceptance."""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from datetime import datetime, timezone
from pathlib import Path


CASES = (
    {
        "module": "View.tmp.CultivateJiBanUI",
        "source": "View/tmp/CultivateJiBanUI.lua",
        "sha256": "F0B6821DE98F7B3D351CCE366F61AB1203DD8A2708C19EAD9C4536504AA04782",
        "csb": "csd/Common_jiban.csb",
        "authority_csb": "csd/zhuangbeiyangcheng/Common_jiban.csb",
        "reachable": ["New", "Init", "InitMembers", "onExit", "RegistMsgs"],
        "isolated": ["AddTouchEvt", "InitBreakConfig", "ProcessEvent"],
        "node_lookups_per_instance": 9,
        "dynamic_names": ["shuxing_1", "shuxing_2", "shuxing_3", "shuxing_4"],
        "required_fields": ["m_Title", "m_Text", "m_attrText[1..4]", "m_btn"],
        "isolated_risk": "LuaNetSendMsg:PetBreakUp exists only in unreachable AddTouchEvt",
    },
)

REJECTED = ({
    "module": "View.tmp.CultivateDuiHuanUI",
    "source": "View/tmp/CultivateDuiHuanUI.lua",
    "sha256": "BB7FBCC2087809C2E08F08A5A53479E12ED617BB647A4041F1CF4E3653BBB5D1",
    "source_query": "shengxingchenggong/Popup",
    "authority_csb": "csd/zhuangbeiyangcheng/yijianduihuan.csb",
    "authority_root_path": "Layer/Bg",
    "reason": "constructor-reachable source node path does not exist in authoritative CSB; no Unity alias fallback allowed",
},)


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def active_lua(text: str) -> str:
    text = re.sub(r"--\[\[.*?\]\]", "", text, flags=re.S)
    return "\n".join(line.split("--", 1)[0] for line in text.splitlines())


def function_body(active: str, class_name: str, method: str) -> str:
    match = re.search(rf"function\s+{re.escape(class_name)}:{re.escape(method)}\([^)]*\)(.*?)(?=\nfunction\s+|\nreturn\s+{re.escape(class_name)}|\Z)", active, re.S)
    return match.group(1) if match else ""


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True, type=Path)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    source_root = workspace / "client/ProjectX/src"
    dependency_path = workspace / "Generated/LuaCompatibility/DependencyAudit/projectx_xlua_dependency_matrix.json"
    dependency = json.loads(dependency_path.read_text(encoding="utf-8"))
    registry_path = workspace / "unity_game/game/kapai/Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset"
    registry_paths = re.findall(r"^\s*- csbPath:\s*(.+?)\s*$", registry_path.read_text(encoding="utf-8"), re.M)
    by_module = {item["module"]: item for item in dependency["modules"]}
    failures: list[str] = []
    records: list[dict] = []

    for case in CASES:
        source = source_root / case["source"]
        text = source.read_text(encoding="utf-8")
        active = active_lua(text)
        class_name = case["module"].rsplit(".", 1)[1]
        new_body = function_body(active, class_name, "New")
        init_body = function_body(active, class_name, "Init")
        members_body = function_body(active, class_name, "InitMembers")
        audit = by_module.get(case["module"])
        checks = {
            "source_sha_pinned": sha256(source) == case["sha256"],
            "no_literal_require": bool(audit) and not audit["literal_requires"],
            "no_dynamic_require": bool(audit) and not audit["dynamic_requires"],
            "single_expected_csb": bool(audit) and audit["csb_paths"] == [case["csb"]],
            "authority_path_exists": case["authority_csb"] in registry_paths,
            "source_basename_is_unique": sum(path.rsplit("/", 1)[-1].lower() == case["csb"].rsplit("/", 1)[-1].lower() for path in registry_paths) == 1,
            "new_calls_only_init": "o:Init()" in new_body and "AddTouchEvt" not in new_body,
            "init_calls_members_not_touch": "self:InitMembers()" in init_body and "AddTouchEvt" not in init_body,
            "members_has_expected_csb": case["csb"] in members_body,
            "members_only_node_queries": "getChildByName" in members_body and not any(token in members_body for token in ("LuaNetSendMsg", "LGameMsg", "SendMsg(", "UserData", "Server", "Save")),
            "empty_message_ids": bool(re.search(r"self\.msgIds\s*=\s*\{\s*\}", active, re.S)),
            "exit_handler_registered": "registerScriptHandler(onNodeEvent)" in init_body,
            "isolated_methods_not_called_by_constructor": all(name not in new_body + init_body + members_body for name in case["isolated"]),
        }
        for name, passed in checks.items():
            if not passed:
                failures.append(f"{case['module']}: {name}")
        record = dict(case)
        record.update({"actual_sha256": sha256(source), "checks": checks})
        records.append(record)

    report = {
        "schema": "projectx-xlua-node-init-selection-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "dependency_matrix": str(dependency_path),
        "dependency_matrix_sha256": sha256(dependency_path),
        "selected_count": len(records),
        "expected_node_lookups_per_instance": sum(item["node_lookups_per_instance"] for item in records),
        "expected_runtime_instances": len(records) * 2,
        "expected_runtime_node_lookups": sum(item["node_lookups_per_instance"] for item in records) * 2,
        "selected_modules": records,
        "rejected_modules": list(REJECTED),
        "strict_failures": failures,
    }
    output = workspace / "Generated/LuaCompatibility/NodeInit/projectx_xlua_node_init_selection.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"report": str(output), "report_sha256": sha256(output), "selected_count": len(records),
                      "expected_runtime_node_lookups": report["expected_runtime_node_lookups"], "strict_failures": failures},
                     ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
