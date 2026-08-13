#!/usr/bin/env python3
"""Extract source-proven standalone login defaults into deterministic JSON."""

from __future__ import annotations

import argparse
import hashlib
import json
import re
import sys
from datetime import datetime, timezone
from pathlib import Path


SOURCE_PATH = "client/ProjectX/src/Logic/LGameLogic.lua"
LOGICAL_ID = "standalone.login_defaults"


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


def find_manifest_record(manifest: dict) -> dict | None:
    for source in manifest.get("sources", []):
        for item in source.get("files", []):
            if item.get("path") == SOURCE_PATH:
                return item
    for item in manifest.get("evidence_files", []):
        if item.get("path") == SOURCE_PATH:
            return item
    return None


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", type=Path, required=True)
    parser.add_argument("--profile", default="standalone-dev")
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    unity_root = workspace / "unity_game"
    manifest_path = unity_root / "DataPipeline/SourceManifests/standalone_m2_frozen_sources.json"
    source_path = workspace / SOURCE_PATH
    output = unity_root / ".local/DataPipeline/staging" / args.profile
    failures = []

    if not manifest_path.is_file():
        failures.append("frozen source manifest missing")
        manifest = {}
    else:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        failures.extend(manifest.get("strict_failures", []))
    source_record = find_manifest_record(manifest)
    if source_record is None:
        failures.append("source is not allowlisted by frozen manifest")
    if not source_path.is_file():
        failures.append("source file missing")

    account = password = entry_ui = None
    ui_parameter = None
    source_sha = sha256(source_path) if source_path.is_file() else ""
    if source_record and source_record.get("sha256") != source_sha:
        failures.append("source SHA drifted after snapshot")
    if source_path.is_file():
        text = source_path.read_text(encoding="utf-8-sig")
        start = text.find("function LGameLogic:LoginSocketConnectedSuccess()")
        end = text.find("function LGameLogic:LoginSocketConnectedFailed()", start + 1)
        if start < 0 or end < 0:
            failures.append("login success function boundary not found")
        else:
            body = text[start:end]
            account_matches = re.findall(
                r'LUserConfigMgr:SetUserAccountAndPsd\(\s*"([^"]+)"\s*,\s*"([^"]+)"\s*\)', body
            )
            ui_matches = re.findall(
                r'self\.m_initUIMsg:Change\(\s*"([^"]+)"\s*,\s*AppDef\.UIType\.Normal\s*,\s*(-?\d+)\s*\)', body
            )
            empty_guard = re.search(
                r'account\s*==\s*nil\s+or\s+string\.len\(account\)\s*==\s*0', body
            )
            if len(account_matches) != 1:
                failures.append(f"expected one literal account seed, found {len(account_matches)}")
            else:
                account, password = account_matches[0]
            if len(ui_matches) != 1:
                failures.append(f"expected one literal entry UI route, found {len(ui_matches)}")
            else:
                entry_ui, parameter = ui_matches[0]
                ui_parameter = int(parameter)
            if not empty_guard:
                failures.append("account seed is not guarded by an empty-account check")

    payload = {
        "schema_version": 1,
        "logical_id": LOGICAL_ID,
        "account": account or "",
        "password": password or "",
        "entry_ui": entry_ui or "",
        "ui_parameter": ui_parameter if ui_parameter is not None else -2147483648,
        "source_path": SOURCE_PATH,
        "source_sha256": source_sha,
    }
    output.mkdir(parents=True, exist_ok=True)
    table_path = output / f"{LOGICAL_ID}.json"
    report_path = output / "normalize_report.json"
    write_text_lf(table_path, json.dumps(payload, ensure_ascii=False, indent=2) + "\n")
    report = {
        "schema_version": "projectx-normalize-report-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "profile": args.profile,
        "logical_id": LOGICAL_ID,
        "source_manifest_sha256": sha256(manifest_path) if manifest_path.is_file() else "",
        "source_sha256": source_sha,
        "output": table_path.relative_to(workspace).as_posix(),
        "output_sha256": sha256(table_path),
        "strict_failures": sorted(set(failures)),
    }
    write_text_lf(report_path, json.dumps(report, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    sys.exit(main())
