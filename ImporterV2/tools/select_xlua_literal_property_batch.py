#!/usr/bin/env python3
"""Select original Lua constructors with source-literal node property calls."""

from __future__ import annotations

import argparse
import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path


MODULES = (
    {
        "module": "View.Activity.LunDaoTaskDelegate",
        "source": "View/Activity/LunDaoTaskDelegate.lua",
        "sha256": "1222D75598C52B77FC51D5A29CBFEBCC9D5437382EF8404A2918C94A7D637337",
        "csb": "csd/LundaoLayer.csb",
        "injected_root": "Layer/Lundao/Panel_QuestAndRanking/Panel_Quest/shadi",
        "constructor_chain": ["New", "Init", "InitUIControl", "setCloseCallback"],
        "literal_properties": {"setVisible(false)": 5},
    },
    {
        "module": "View.TouchUI",
        "source": "View/TouchUI.lua",
        "sha256": "F104AEEFEA8A25558743F7E07A4B8BF459E9522955D7C642B1479312E7228B70",
        "csb": "csd/TouchLayer.csb",
        "injected_root": None,
        "constructor_chain": ["New", "Init"],
        "literal_properties": {"setTouchEnabled(true)": 1, "setSwallowTouches(false)": 1},
    },
)


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def dump_names(path: Path) -> set[str]:
    names: set[str] = set()
    def visit(value: object) -> None:
        if isinstance(value, dict):
            name = value.get("name")
            if isinstance(name, str):
                names.add(name)
            for child in value.values():
                visit(child)
        elif isinstance(value, list):
            for child in value:
                visit(child)
    if path.is_file():
        visit(json.loads(path.read_text(encoding="utf-8")))
    return names


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True, type=Path)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    source_root = workspace / "client/ProjectX/src"
    generated = workspace / "unity_game/Generated/CocosUi/Dumps"
    dependency = workspace / "Generated/LuaCompatibility/DependencyAudit/projectx_xlua_dependency_matrix.json"
    failures: list[str] = []
    selected: list[dict] = []

    if not dependency.is_file():
        failures.append("dependency matrix missing")
        dependency_sha = ""
    else:
        dependency_sha = sha256(dependency)

    for definition in MODULES:
        source = source_root / definition["source"]
        checks = {
            "source_exists": source.is_file(),
            "source_sha_pinned": source.is_file() and sha256(source) == definition["sha256"],
        }
        text = source.read_text(encoding="utf-8") if source.is_file() else ""
        if definition["module"].endswith("LunDaoTaskDelegate"):
            checks.update({
                "constructor_chain_literal": "o:Init(uiLayer)" in text and "self:InitUIControl()" in text,
                "five_literal_visibility_calls": text.count(":setVisible(false)") == 5,
                "no_require": "require(" not in text,
                "no_message_or_protocol_symbols": all(token not in text for token in ("LuaNetSendMsg", "LGameMsg", "SendMsg(")),
                "caller_root_is_source_explicit": "LunDaoTaskDelegate:New(pShadi)" in (source_root / "View/Activity/LunDaoUI.lua").read_text(encoding="utf-8"),
            })
            dump = generated / "ui_dump_csd_LundaoLayer_csb.json"
            checks["authoritative_nodes_present"] = {"Title", "Target", "Reward1", "Reward2", "Finish"}.issubset(dump_names(dump))
        else:
            checks.update({
                "constructor_chain_literal": "o:Init()" in text,
                "literal_touch_enabled": "panel:setTouchEnabled(true)" in text,
                "literal_swallow_touches": "panel:setSwallowTouches(false)" in text,
                "callback_registered_not_invoked_by_constructor": "panel:addClickEventListener(function(sender)" in text and "panel:invokeClick" not in text,
                "message_code_only_inside_callback": "LGameMsg.m_baseMsg:ChangeEventId" in text and "self:SendMsg" in text,
                "no_require": "require(" not in text,
            })
            dump = generated / "ui_dump_csd_TouchLayer_csb.json"
            checks["authoritative_touch_node_present"] = "TouchLayer" in dump_names(dump)
        failed = [name for name, passed in checks.items() if not passed]
        if failed:
            failures.append(definition["module"] + ": " + ", ".join(failed))
        selected.append({**definition, "checks": checks})

    report = {
        "schema": "projectx-xlua-literal-property-selection-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "scope": "Constructor-reachable literal node properties only; no callback invocation, message dispatch, protocol, server, save, or business data.",
        "dependency_matrix_sha256": dependency_sha,
        "selected_count": len(selected),
        "expected": {
            "set_visible_false": 5,
            "set_touch_enabled_true": 1,
            "set_swallow_touches_false": 1,
            "registered_click_callbacks": 1,
            "invoked_click_callbacks": 0,
            "message_dispatch_calls": 0,
        },
        "selected_modules": selected,
        "deferred_set_string": [
            {"module": "View.FuBenMap.TongguanChapter", "reason": "constructor requires stage business data and GUITips formatting"},
            {"module": "View.Login.LoginBgUI", "reason": "constructor reads GameSdk version state"},
            {"module": "View.Activity.FishControlDelegate", "reason": "constructor registers non-empty messages and creates a timer delegate"},
        ],
        "strict_failures": failures,
    }
    output = workspace / "Generated/LuaCompatibility/LiteralProperties/projectx_xlua_literal_property_selection.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"report": str(output), "sha256": sha256(output), "selected": len(selected), "strict_failures": failures}, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
