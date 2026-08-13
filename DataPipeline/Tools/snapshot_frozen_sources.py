#!/usr/bin/env python3
"""Create an auditable, read-only source snapshot for Unity standalone M2.

Only the explicit allowlist below is read. The script writes exclusively to
unity_game/DataPipeline/SourceManifests and never copies external source data.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import sys
from datetime import datetime, timezone
from pathlib import Path


SCHEMA_VERSION = "projectx-frozen-source-manifest-v1"


def write_text_lf(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(content)


SOURCE_RULES = (
    {
        "id": "original_lua",
        "authority": "source_truth_read_only",
        "root": "client/ProjectX/src",
        "suffixes": (".lua",),
        "minimum_files": 500,
    },
    {
        "id": "client_native_bridge",
        "authority": "source_truth_read_only",
        "root": "client/ProjectX/frameworks/runtime-src/Classes",
        "suffixes": (".c", ".cc", ".cpp", ".h", ".hpp"),
        "minimum_files": 10,
    },
    {
        "id": "server_protocol_evidence",
        "authority": "protocol_evidence_read_only",
        "root": "server/src",
        "suffixes": (".c", ".cc", ".cpp", ".h", ".hpp"),
        "minimum_files": 10,
    },
    {
        "id": "authoring_excel",
        "authority": "legacy_authoring_read_only",
        "root": "concept/data/excel",
        "suffixes": (".xlsx",),
        "minimum_files": 150,
    },
    {
        "id": "server_xml",
        "authority": "legacy_runtime_read_only",
        "root": "server/config/xml",
        "suffixes": (".xml",),
        "minimum_files": 70,
    },
    {
        "id": "client_dat",
        "authority": "legacy_runtime_read_only",
        "root": "client/ProjectX/res/ConfigData",
        "suffixes": (".dat",),
        "minimum_files": 80,
    },
    {
        "id": "client_json",
        "authority": "legacy_runtime_read_only",
        "root": "client/ProjectX/res/JsonData",
        "suffixes": (".json",),
        "minimum_files": 20,
    },
    {
        "id": "workbuddy_frozen_data",
        "authority": "frozen_workbuddy_snapshot",
        "root": "steam_game/data",
        "suffixes": (".json", ".dat"),
        "minimum_files": 1,
    },
)

EVIDENCE_FILES = (
    "client/ProjectX/src/NetWork/LuaNetCmd.lua",
    "client/ProjectX/src/NetWork/LuaNetSendMsg.lua",
    "client/ProjectX/src/NetWork/LuaNetRecvdMsg.lua",
    "client/ProjectX/src/Data/LDataConstMgr.lua",
    "client/ProjectX/src/Data/JsonConfig.lua",
    "server/src/protocol.h",
    "server/src/pack_deal.cpp",
    "steam_game/docs/单机化进度总结与问题反思.md",
    "steam_game/tools/excel_to_json.py",
    "deploy/README.md",
)

FORBIDDEN_PREFIXES = (
    "server/config/config/",
    "server/说明文档/",
    "steam_game/out/",
    "steam_game/game/",
    "steam_game/logs/",
)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def relative(path: Path, workspace: Path) -> str:
    return path.resolve().relative_to(workspace.resolve()).as_posix()


def record(path: Path, workspace: Path) -> dict:
    return {
        "path": relative(path, workspace),
        "size": path.stat().st_size,
        "sha256": sha256(path),
    }


def root_digest(files: list[dict]) -> str:
    canonical = "".join(
        f"{item['path']}\0{item['size']}\0{item['sha256']}\n" for item in files
    ).encode("utf-8")
    return hashlib.sha256(canonical).hexdigest().upper()


def collect_rule(workspace: Path, rule: dict) -> tuple[dict, list[str]]:
    root = workspace / rule["root"]
    failures = []
    files = []
    if not root.is_dir():
        failures.append(f"missing root: {rule['root']}")
    else:
        suffixes = {suffix.lower() for suffix in rule["suffixes"]}
        for path in sorted(root.rglob("*"), key=lambda item: item.as_posix().lower()):
            if path.is_file() and path.suffix.lower() in suffixes:
                files.append(record(path, workspace))
    if len(files) < rule["minimum_files"]:
        failures.append(
            f"{rule['id']} file count {len(files)} < {rule['minimum_files']}"
        )
    return {
        "id": rule["id"],
        "authority": rule["authority"],
        "root": rule["root"],
        "suffixes": list(rule["suffixes"]),
        "file_count": len(files),
        "content_sha256": root_digest(files),
        "files": files,
    }, failures


def markdown(manifest: dict) -> str:
    lines = [
        "# Unity 单机版 M2 冻结来源清单",
        "",
        f"生成时间：`{manifest['generated_at']}`",
        "",
        "> 外部目录全部只读；清单只记录明确授权的输入，不复制业务数据。",
        "",
        "| 来源 | 权威类型 | 文件数 | 内容 SHA-256 |",
        "|---|---|---:|---|",
    ]
    for source in manifest["sources"]:
        lines.append(
            f"| `{source['root']}` | `{source['authority']}` | "
            f"{source['file_count']} | `{source['content_sha256']}` |"
        )
    lines += [
        "",
        "## 边界",
        "",
        "- `client/ProjectX`、`server`、`concept`、`deploy`、`steam_game` 均不写入。",
        "- `steam_game/game`、输出目录、日志、缓存与服务端凭据目录不进入清单。",
        "- DAT 只登记 SHA；没有样本等价解码器前禁止规范化或发布。",
        "- 后续报告必须绑定本清单各来源内容 SHA，不得复用旧批次运行结论。",
        "",
        f"严格失败：`{len(manifest['strict_failures'])}`",
        "",
    ]
    return "\n".join(lines)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", type=Path, required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    workspace = args.workspace.resolve()
    unity_root = workspace / "unity_game"
    output = unity_root / "DataPipeline/SourceManifests"
    if not unity_root.is_dir():
        print("Unity root missing", file=sys.stderr)
        return 2

    sources = []
    failures = []
    for rule in SOURCE_RULES:
        source, rule_failures = collect_rule(workspace, rule)
        sources.append(source)
        failures.extend(rule_failures)

    evidence = []
    for item in EVIDENCE_FILES:
        path = workspace / item
        if path.is_file():
            evidence.append(record(path, workspace))
        else:
            failures.append(f"missing evidence: {item}")

    all_paths = [
        item["path"] for source in sources for item in source["files"]
    ] + [item["path"] for item in evidence]
    for path in all_paths:
        lowered = path.lower()
        if any(lowered.startswith(prefix.lower()) for prefix in FORBIDDEN_PREFIXES):
            failures.append(f"forbidden path included: {path}")

    tool_path = Path(__file__).resolve()
    manifest = {
        "schema_version": SCHEMA_VERSION,
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "workspace_contract": {
            "external_sources": "read_only",
            "write_root": "unity_game",
            "runtime_dependency_on_external_sources": False,
            "sensitive_content_read": False,
            "workbuddy_snapshot_state": "frozen",
        },
        "tool": record(tool_path, workspace),
        "sources": sources,
        "evidence_files": evidence,
        "forbidden_prefixes": list(FORBIDDEN_PREFIXES),
        "strict_failures": sorted(set(failures)),
    }

    output.mkdir(parents=True, exist_ok=True)
    json_path = output / "standalone_m2_frozen_sources.json"
    md_path = output / "standalone_m2_frozen_sources.md"
    write_text_lf(json_path, json.dumps(manifest, ensure_ascii=False, indent=2) + "\n")
    write_text_lf(md_path, markdown(manifest))
    print(json.dumps({
        "sources": {source["id"]: source["file_count"] for source in sources},
        "evidence_files": len(evidence),
        "strict_failures": manifest["strict_failures"],
        "manifest": relative(json_path, workspace),
    }, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    sys.exit(main())
