#!/usr/bin/env python3
"""Prove the second xLua batch is empty-state frontend code before import."""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from datetime import datetime, timezone
from pathlib import Path


MODULES = (
    ("View.FuBenMap.DailyFuBenUI", "View/FuBenMap/DailyFuBenUI.lua", "55994DC534C8DCDB5A2996BB92B0FF44C668B54F5849F344BCD27209846675EA"),
    ("View.KaPaiPet.PetBagFragmentSubUI", "View/KaPaiPet/PetBagFragmentSubUI.lua", "75192D63AC1AAB5E100C144BA1C3A50EB9D8A8EFE2DA0F24E22C9C309CD3CB1F"),
    ("View.Social.MasterUI", "View/Social/MasterUI.lua", "370909CA5308611D8534042E99DEB0E3524E003A57B83733283333C73B775D81"),
)
FORBIDDEN_ACTIVE = (
    "LGameMsg", "LuaNetSendMsg", "LTcpSocket", "sendMsg", "SendMsg(",
    "UserData", "DataManager", "Server", "Save", "require(",
)


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def active_lua(text: str) -> str:
    text = re.sub(r"--\[\[.*?\]\]", "", text, flags=re.S)
    return "\n".join(line.split("--", 1)[0] for line in text.splitlines())


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True, type=Path)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    workspace = args.workspace.resolve()
    source_root = workspace / "client/ProjectX/src"
    dependency_path = workspace / "Generated/LuaCompatibility/DependencyAudit/projectx_xlua_dependency_matrix.json"
    dependency = json.loads(dependency_path.read_text(encoding="utf-8"))
    by_module = {item["module"]: item for item in dependency["modules"]}
    failures: list[str] = []
    records: list[dict] = []

    for module, relative, expected_sha in MODULES:
        source = source_root / relative
        text = source.read_text(encoding="utf-8")
        active = active_lua(text)
        audit = by_module.get(module)
        checks = {
            "source_sha_pinned": sha256(source) == expected_sha,
            "no_literal_require": bool(audit) and not audit["literal_requires"],
            "no_dynamic_require": bool(audit) and not audit["dynamic_requires"],
            "single_social_csb": bool(audit) and audit["csb_paths"] == ["csd/SocialLayer.csb"],
            "constructor_calls_init": bool(re.search(r"function\s+\w+:New\(\).*?o:Init\(\)", active, re.S)),
            "empty_message_ids": bool(re.search(r"self\.msgIds\s*=\s*\{\s*\}", active, re.S)),
            "empty_process_event": bool(re.search(r"function\s+\w+:ProcessEvent\([^)]*\)\s*end", active, re.S)),
            "exit_handler_registered": "registerScriptHandler(onNodeEvent)" in active,
            "destroy_on_exit": "self:Destory()" in active,
            "no_protocol_server_save_business_symbols": not any(token in active for token in FORBIDDEN_ACTIVE),
        }
        for name, passed in checks.items():
            if not passed:
                failures.append(f"{module}: {name}")
        records.append({
            "module": module,
            "source": relative,
            "sha256": sha256(source),
            "line_count": len(text.splitlines()),
            "csb_path": "csd/SocialLayer.csb",
            "checks": checks,
            "frozen_behavior": "no protocol, server, save, business data, or message dispatch executed",
        })

    report = {
        "schema": "projectx-xlua-frontend-batch-selection-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "dependency_matrix": str(dependency_path),
        "dependency_matrix_sha256": sha256(dependency_path),
        "selected_count": len(records),
        "selected_modules": records,
        "strict_failures": failures,
    }
    output = workspace / "Generated/LuaCompatibility/FrontendBatch/projectx_xlua_frontend_batch_selection.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({
        "report": str(output), "report_sha256": sha256(output),
        "selected_count": len(records), "strict_failures": failures,
    }, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
