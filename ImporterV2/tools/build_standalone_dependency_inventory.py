#!/usr/bin/env python3
"""Build a read-only, auditable inventory for the standalone Unity migration.

The script never executes legacy table builders and never writes outside
unity_game/Generated/StandalonePreparation.  It records static references only;
unresolved references remain unresolved instead of being inferred by name.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import re
import sys
from collections import defaultdict
from datetime import datetime, timezone
from pathlib import Path


TEXT_ENCODINGS = ("utf-8-sig", "utf-8", "gb18030")


def write_text_lf(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(content)


def read_text(path: Path) -> str:
    raw = path.read_bytes()
    for encoding in TEXT_ENCODINGS:
        try:
            return raw.decode(encoding)
        except UnicodeDecodeError:
            pass
    return raw.decode("utf-8", errors="replace")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def rel(path: Path, workspace: Path) -> str:
    return path.resolve().relative_to(workspace.resolve()).as_posix()


def file_record(path: Path, workspace: Path) -> dict:
    return {
        "path": rel(path, workspace),
        "size": path.stat().st_size,
        "sha256": sha256(path),
    }


def unique(values):
    return sorted(set(values))


def strip_lua_comments(text: str) -> str:
    text = re.sub(r"--\[\[.*?\]\]", "", text, flags=re.S)
    return re.sub(r"--[^\r\n]*", "", text)


def parse_numeric_constants(text: str, lua: bool) -> dict[str, int]:
    if lua:
        # LuaNetCmd is declared as a table literal; later compatibility aliases may
        # also use dotted assignments, so accept both forms.
        pattern = re.compile(
            r"(?:LuaNetCmd\.)?([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(0x[0-9A-Fa-f]+|\d+)"
        )
    else:
        pattern = re.compile(
            r"^\s*(?:#\s*define\s+|const\s+(?:u?int(?:8|16|32|64)?|int)\s+)"
            r"([A-Za-z0-9_]+)\s*(?:=\s*)?(0x[0-9A-Fa-f]+|\d+)\b",
            re.M,
        )
    result = {}
    for name, value in pattern.findall(text):
        result[name] = int(value, 0)
    return result


def parse_lua_functions(text: str, owner: str) -> dict[str, str]:
    pattern = re.compile(rf"^\s*function\s+{re.escape(owner)}[:.]([A-Za-z0-9_]+)\s*\(", re.M)
    matches = list(pattern.finditer(text))
    result = {}
    for index, match in enumerate(matches):
        end = matches[index + 1].start() if index + 1 < len(matches) else len(text)
        result[match.group(1)] = text[match.start():end]
    return result


def table_tokens(text: str) -> list[str]:
    paths = re.findall(r"[\"']([^\"']+\.(?:dat|json|xml))[\"']", text, re.I)
    return unique(Path(item.replace("\\", "/")).name for item in paths)


def scan_frontend(workspace: Path) -> tuple[dict, dict]:
    src = workspace / "client/ProjectX/src"
    cmd_path = src / "NetWork/LuaNetCmd.lua"
    send_path = src / "NetWork/LuaNetSendMsg.lua"
    recv_path = src / "NetWork/LuaNetRecvdMsg.lua"
    ldata_path = src / "Data/LDataConstMgr.lua"
    json_path = src / "Data/JsonConfig.lua"

    cmd_text = strip_lua_comments(read_text(cmd_path))
    send_text = strip_lua_comments(read_text(send_path))
    recv_text = strip_lua_comments(read_text(recv_path))
    ldata_text = strip_lua_comments(read_text(ldata_path))
    json_text = strip_lua_comments(read_text(json_path))

    lua_constants = parse_numeric_constants(cmd_text, lua=True)
    send_functions = parse_lua_functions(send_text, "LuaNetSendMsg")
    send_map = {
        name: unique(re.findall(r"LuaNetCmd\.([A-Za-z0-9_]+)", body))
        for name, body in send_functions.items()
    }
    recv_map: dict[str, list[str]] = defaultdict(list)
    for constant, handler in re.findall(
        r"Changer\s*\(\s*LuaNetCmd\.([A-Za-z0-9_]+)\s*,\s*(?:this[.:])?([A-Za-z0-9_]+)", recv_text
    ):
        recv_map[constant].append(handler)

    ldata_functions = parse_lua_functions(ldata_text, "LDataConstMgr")
    ldata_direct = {name: table_tokens(body) for name, body in ldata_functions.items()}
    ldata_fields = {
        name: unique(re.findall(r"(?:self|this)\.([A-Za-z_][A-Za-z0-9_]*)", body))
        for name, body in ldata_functions.items()
    }
    field_tables: dict[str, set[str]] = defaultdict(set)
    for name, fields in ldata_fields.items():
        for field in fields:
            field_tables[field].update(ldata_direct[name])
    # Getter and loader functions are usually separated. Link them only through
    # the exact shared member symbol; do not infer table names from method names.
    ldata_map = {}
    for name, body in ldata_functions.items():
        mapped = set(ldata_direct[name])
        for field in ldata_fields[name]:
            mapped.update(field_tables[field])
        for called in re.findall(r"(?:self|this)\s*[:.]\s*([A-Za-z0-9_]+)\s*\(", body):
            mapped.update(ldata_direct.get(called, []))
        ldata_map[name] = sorted(mapped)

    json_fields: dict[str, list[str]] = defaultdict(list)
    for field, table_path in re.findall(
        r"JsonConfig\.([A-Za-z0-9_]+)\s*=.*?[\"']([^\"']+\.json)[\"']", json_text
    ):
        json_fields[field].append(Path(table_path.replace("\\", "/")).name)

    features = []
    view_root = src / "View"
    for feature_dir in sorted((p for p in view_root.iterdir() if p.is_dir()), key=lambda p: p.name.lower()):
        lua_files = sorted(feature_dir.rglob("*.lua"))
        send_calls, constants, ldata_calls, json_refs, direct_tables = [], [], [], [], []
        source_records = []
        for lua_file in lua_files:
            text = strip_lua_comments(read_text(lua_file))
            source_records.append(file_record(lua_file, workspace))
            send_calls += re.findall(r"LuaNetSendMsg\s*[:.]\s*([A-Za-z0-9_]+)\s*\(", text)
            constants += re.findall(r"LuaNetCmd\.([A-Za-z0-9_]+)", text)
            ldata_calls += re.findall(r"LDataConstMgr\s*[:.]\s*([A-Za-z0-9_]+)\s*\(", text)
            json_refs += re.findall(r"JsonConfig\.([A-Za-z0-9_]+)", text)
            direct_tables += table_tokens(text)

        send_calls = unique(send_calls)
        direct_constants = unique(constants)
        resolved_send_constants = unique(
            constant for method in send_calls for constant in send_map.get(method, [])
        )
        all_constants = unique(direct_constants + resolved_send_constants)
        protocol_rows = []
        for constant in all_constants:
            protocol_rows.append({
                "constant": constant,
                "id": lua_constants.get(constant),
                "source": unique(
                    (["direct"] if constant in direct_constants else [])
                    + (["send_method"] if constant in resolved_send_constants else [])
                ),
                "receive_handlers": unique(recv_map.get(constant, [])),
            })

        resolved_tables = list(direct_tables)
        unresolved_accessors = []
        for accessor in unique(ldata_calls):
            mapped = ldata_map.get(accessor, [])
            resolved_tables += mapped
            if not mapped:
                unresolved_accessors.append(accessor)
        for field in unique(json_refs):
            resolved_tables += json_fields.get(field, [])

        features.append({
            "feature": feature_dir.name,
            "root": rel(feature_dir, workspace),
            "lua_file_count": len(lua_files),
            "sources": source_records,
            "send_methods": send_calls,
            "unresolved_send_methods": unique(m for m in send_calls if m not in send_map),
            "protocols": protocol_rows,
            "config_accessors": unique(ldata_calls),
            "json_config_fields": unique(json_refs),
            "config_tables": unique(resolved_tables),
            "unresolved_config_accessors": unique(unresolved_accessors),
        })

    metadata = {
        "protocol_constant_count": len(lua_constants),
        "send_method_count": len(send_map),
        "receive_registration_count": sum(len(v) for v in recv_map.values()),
        "ldata_accessor_count": len(ldata_map),
        "json_field_count": len(json_fields),
        "evidence": [file_record(p, workspace) for p in (cmd_path, send_path, recv_path, ldata_path, json_path)],
    }
    return {"features": features}, metadata


def scan_server(workspace: Path) -> dict:
    src = workspace / "server/src"
    protocol_path = src / "protocol.h"
    dispatch_path = src / "pack_deal.cpp"
    protocol_constants = parse_numeric_constants(read_text(protocol_path), lua=False)
    dispatch_text = read_text(dispatch_path)
    dispatch_rows = []
    for constant, handler in re.findall(
        r"\{\s*([A-Za-z0-9_]+)\s*,\s*boost::bind\s*\(\s*&CPackageDeal::([A-Za-z0-9_]+)", dispatch_text
    ):
        dispatch_rows.append({"constant": constant, "id": protocol_constants.get(constant), "handler": handler})

    consumers: dict[str, set[str]] = defaultdict(set)
    source_records = []
    for path in sorted(list(src.rglob("*.cpp")) + list(src.rglob("*.h"))):
        text = read_text(path)
        found = re.findall(r"[\"']([^\"']+\.xml)[\"']", text, re.I)
        if found:
            source_records.append(file_record(path, workspace))
        for item in found:
            consumers[Path(item.replace("\\", "/")).name].add(rel(path, workspace))
    return {
        "protocol_define_count": len(protocol_constants),
        "dispatch_registration_count": len(dispatch_rows),
        "dispatch": dispatch_rows,
        "xml_consumers": {key: sorted(value) for key, value in sorted(consumers.items())},
        "evidence": [file_record(protocol_path, workspace), file_record(dispatch_path, workspace)] + source_records,
    }


def link_frontend_to_server(frontend: dict, server: dict) -> None:
    by_id: dict[int, list[dict]] = defaultdict(list)
    for row in server["dispatch"]:
        if row["id"] is not None:
            by_id[row["id"]].append(row)
    for feature in frontend["features"]:
        for protocol in feature["protocols"]:
            protocol["server_dispatch_matches"] = by_id.get(protocol["id"], []) if protocol["id"] is not None else []


def collect_files(root: Path, pattern: str) -> list[Path]:
    return sorted((p for p in root.rglob(pattern) if p.is_file()), key=lambda p: p.as_posix().lower()) if root.exists() else []


def scan_tables(workspace: Path, server: dict) -> dict:
    locations = {
        "authoring_excel": (workspace / "concept/data/excel", "*.xlsx"),
        "server_xml": (workspace / "server/config/xml", "*.xml"),
        "client_dat": (workspace / "client/ProjectX/res/ConfigData", "*.dat"),
        "client_json": (workspace / "client/ProjectX/res/JsonData", "*.json"),
        "steam_snapshot_json": (workspace / "steam_game/data", "*.json"),
        "steam_snapshot_dat": (workspace / "steam_game/data", "*.dat"),
    }
    by_table: dict[str, dict[str, list[dict]]] = defaultdict(lambda: defaultdict(list))
    location_counts = {}
    for label, (root, pattern) in locations.items():
        files = collect_files(root, pattern)
        location_counts[label] = len(files)
        for path in files:
            by_table[path.stem.lower()][label].append(file_record(path, workspace))

    for xml_name, consumers in server["xml_consumers"].items():
        by_table[Path(xml_name).stem.lower()]["server_consumers"] = consumers

    consumer_roots = {
        "client_code_consumers": [
            workspace / "client/ProjectX/src",
            workspace / "client/ProjectX/frameworks/runtime-src/Classes",
        ],
        "steam_code_references": [workspace / "steam_game"],
    }
    consumer_extensions = {".lua", ".cpp", ".c", ".h", ".hpp", ".py", ".md"}
    consumer_counts = {}
    for label, roots in consumer_roots.items():
        matched_files = set()
        for root in roots:
            if not root.exists():
                continue
            for path in root.rglob("*"):
                if not path.is_file() or path.suffix.lower() not in consumer_extensions:
                    continue
                relative_parts = {part.lower() for part in path.relative_to(root).parts}
                if label == "steam_code_references" and "data" in relative_parts:
                    continue
                if path.stat().st_size > 5 * 1024 * 1024:
                    continue
                tokens = table_tokens(read_text(path))
                if tokens:
                    matched_files.add(rel(path, workspace))
                for token in tokens:
                    by_table[Path(token).stem.lower()][label].append(rel(path, workspace))
        consumer_counts[label] = len(matched_files)

    tables = []
    for key, groups in sorted(by_table.items()):
        display_names = []
        for records in groups.values():
            if isinstance(records, list):
                for record in records:
                    if isinstance(record, dict) and "path" in record:
                        display_names.append(Path(record["path"]).stem)
        normalized_groups = {}
        for label, records in groups.items():
            if label.endswith("consumers") or label.endswith("references"):
                normalized_groups[label] = unique(records)
            else:
                normalized_groups[label] = records
        tables.append({"key": key, "display_names": unique(display_names), "locations": normalized_groups})

    tools = []
    candidates = [
        workspace / "concept/data/excel/转表工具/xl2dat.exe",
        workspace / "concept/data/excel/转表工具/xl2json.exe",
        workspace / "concept/data/excel/json转表/xl2json.exe",
        workspace / "steam_game/tools/excel_to_json.py",
        workspace / "deploy/tools/excel_to_ddl.py",
    ]
    for path in candidates:
        if path.is_file():
            tools.append(file_record(path, workspace))

    return {
        "location_counts": location_counts,
        "unique_table_key_count": len(tables),
        "consumer_file_counts": consumer_counts,
        "tables": tables,
        "tool_inventory": tools,
        "pipeline_evidence": {
            "excel_layout_rules": "deploy/README.md",
            "legacy_authoring_root": "concept/data/excel",
            "legacy_server_runtime_root": "server/config/xml",
            "legacy_client_runtime_roots": ["client/ProjectX/res/ConfigData", "client/ProjectX/res/JsonData"],
            "steam_snapshot_root": "steam_game/data",
            "statement": "Directory and static-consumer evidence only; legacy executables were inventoried but not executed.",
        },
    }


def markdown_report(frontend: dict, frontend_meta: dict, server: dict, tables: dict, generated_at: str) -> str:
    lines = [
        "# 单机迁移功能—协议—配置静态依赖矩阵",
        "",
        f"生成时间：`{generated_at}`",
        "",
        "> 仅表示源码静态引用，不等于运行时必经路径。未解析项保持未解析；未执行旧打表程序，未读取凭据内容。",
        "",
        "## 覆盖摘要",
        "",
        "| 项目 | 数量 |",
        "|---|---:|",
        f"| View 一级功能 | {len(frontend['features'])} |",
        f"| 前端 Lua 协议常量 | {frontend_meta['protocol_constant_count']} |",
        f"| 前端发送方法 | {frontend_meta['send_method_count']} |",
        f"| 前端接收注册 | {frontend_meta['receive_registration_count']} |",
        f"| 服务端协议定义 | {server['protocol_define_count']} |",
        f"| 服务端主分发注册 | {server['dispatch_registration_count']} |",
        f"| 服务端 XML 文件 | {tables['location_counts']['server_xml']} |",
        f"| 源 Excel 文件 | {tables['location_counts']['authoring_excel']} |",
        f"| 前端 DAT / JSON | {tables['location_counts']['client_dat']} / {tables['location_counts']['client_json']} |",
        f"| steam_game 数据快照 JSON / DAT | {tables['location_counts']['steam_snapshot_json']} / {tables['location_counts']['steam_snapshot_dat']} |",
        "",
        "## 功能矩阵",
        "",
        "| 功能 | Lua | 协议 ID（静态） | 配置表 | 未解析发送/配置入口 |",
        "|---|---:|---|---|---|",
    ]
    for feature in frontend["features"]:
        protocols = unique(str(p["id"]) if p["id"] is not None else p["constant"] for p in feature["protocols"])
        unresolved = feature["unresolved_send_methods"] + feature["unresolved_config_accessors"]
        def compact(items, limit=10):
            if not items:
                return "-"
            shown = items[:limit]
            suffix = f" …(+{len(items)-limit})" if len(items) > limit else ""
            return ", ".join(shown) + suffix
        lines.append(
            f"| {feature['feature']} | {feature['lua_file_count']} | {compact(protocols)} | "
            f"{compact(feature['config_tables'])} | {compact(unique(unresolved))} |"
        )
    lines += [
        "",
        "## 使用边界",
        "",
        "- JSON/配置字段间接索引、动态协议名、C++ 内部 `op` 分支及 Lua 动态调用需要后续逐功能运行证据补齐。",
        "- `steam_game/data` 仅作为扫描时快照，不作为 Unity 的长期数据源，也不会被 Unity 构建直接引用。",
        "- 完整逐文件 SHA、协议常量、接收处理器、服务端分发和表消费者见同目录 JSON。",
        "",
    ]
    return "\n".join(lines)


def pipeline_markdown(tables: dict, generated_at: str) -> str:
    rows = tables["tables"]
    def has(*labels):
        return sum(all(label in row["locations"] for label in labels) for row in rows)
    lines = [
        "# 旧表链路静态盘点",
        "",
        f"生成时间：`{generated_at}`",
        "",
        "> 按文件 basename 做精确同名关联；后缀、别名或内容语义相似均不自动合并。旧 EXE 未执行。",
        "",
        "## 物理产物",
        "",
        "| 位置 | 文件数 |",
        "|---|---:|",
    ]
    labels = {
        "authoring_excel": "源 Excel",
        "server_xml": "服务端 XML",
        "client_dat": "前端 DAT",
        "client_json": "前端 JSON",
        "steam_snapshot_json": "steam_game JSON 快照",
        "steam_snapshot_dat": "steam_game DAT 快照",
    }
    for key, title in labels.items():
        lines.append(f"| {title} | {tables['location_counts'][key]} |")
    lines += [
        "",
        "## 精确同名链路覆盖",
        "",
        "| 链路 | 表键数 |",
        "|---|---:|",
        f"| Excel → 服务端 XML | {has('authoring_excel', 'server_xml')} |",
        f"| Excel → 前端 DAT | {has('authoring_excel', 'client_dat')} |",
        f"| Excel → 前端 JSON | {has('authoring_excel', 'client_json')} |",
        f"| 前端 DAT → steam_game DAT 快照 | {has('client_dat', 'steam_snapshot_dat')} |",
        f"| 前端 JSON → steam_game JSON 快照 | {has('client_json', 'steam_snapshot_json')} |",
        "",
        "## 历史工具证据",
        "",
        "| 文件 | SHA-256 |",
        "|---|---|",
    ]
    for tool in tables["tool_inventory"]:
        lines.append(f"| `{tool['path']}` | `{tool['sha256']}` |")
    lines += [
        "",
        "## 结论",
        "",
        "- 旧链路同时存在 Excel→XML、Excel→DAT、Excel→JSON，多套目录不是一个可直接复用的统一发布源。",
        "- Unity 新链路应保留 Excel 的编辑便利，但以 schema 校验后的 JSON + catalog 为唯一运行时发布物。",
        "- DAT 与仍在变化的 steam_game 数据只能作为带 SHA 的兼容输入/快照，不能成为 Unity 的直接长期依赖。",
        "- 逐表来源、消费者路径和文件 SHA 见 `table_pipeline_inventory.json`。",
        "",
    ]
    return "\n".join(lines)


def validate(frontend: dict, meta: dict, server: dict, tables: dict) -> list[str]:
    failures = []
    checks = {
        "frontend features >= 40": len(frontend["features"]) >= 40,
        "Lua protocol constants >= 100": meta["protocol_constant_count"] >= 100,
        "send methods >= 80": meta["send_method_count"] >= 80,
        "server dispatch registrations >= 80": server["dispatch_registration_count"] >= 80,
        "server XML files == 76": tables["location_counts"]["server_xml"] == 76,
        "authoring Excel files >= 150": tables["location_counts"]["authoring_excel"] >= 150,
        "legacy table tools found >= 3": len(tables["tool_inventory"]) >= 3,
    }
    for label, ok in checks.items():
        if not ok:
            failures.append(label)
    return failures


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", type=Path, required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    output = workspace / "unity_game/Generated/StandalonePreparation"
    output.mkdir(parents=True, exist_ok=True)

    frontend, frontend_meta = scan_frontend(workspace)
    server = scan_server(workspace)
    link_frontend_to_server(frontend, server)
    tables = scan_tables(workspace, server)
    generated_at = datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds")
    failures = validate(frontend, frontend_meta, server, tables)

    matrix = {
        "schema_version": 1,
        "generated_at": generated_at,
        "scope": {
            "read_only_roots": ["client/ProjectX", "server", "steam_game", "concept/data/excel", "deploy"],
            "write_root": "unity_game/Generated/StandalonePreparation",
            "excluded_sensitive_content": ["server/config/config", "server/说明文档"],
            "runtime_claim": False,
        },
        "frontend_metadata": frontend_meta,
        "frontend": frontend,
        "server": server,
        "strict_failures": failures,
    }
    inventory = {
        "schema_version": 1,
        "generated_at": generated_at,
        "tables": tables,
        "strict_failures": failures,
    }
    write_text_lf(output / "feature_protocol_config_matrix.json", json.dumps(matrix, ensure_ascii=False, indent=2) + "\n")
    write_text_lf(output / "table_pipeline_inventory.json", json.dumps(inventory, ensure_ascii=False, indent=2) + "\n")
    write_text_lf(output / "feature_protocol_config_matrix.md", markdown_report(frontend, frontend_meta, server, tables, generated_at))
    write_text_lf(output / "table_pipeline_inventory.md", pipeline_markdown(tables, generated_at))
    summary = {
        "generated_at": generated_at,
        "features": len(frontend["features"]),
        "lua_protocol_constants": frontend_meta["protocol_constant_count"],
        "send_methods": frontend_meta["send_method_count"],
        "receive_registrations": frontend_meta["receive_registration_count"],
        "server_protocol_defines": server["protocol_define_count"],
        "server_dispatch_registrations": server["dispatch_registration_count"],
        "table_location_counts": tables["location_counts"],
        "unique_table_keys": tables["unique_table_key_count"],
        "strict_failures": failures,
    }
    print(json.dumps(summary, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    sys.exit(main())
