#!/usr/bin/env python3
"""Build an auditable xLua dependency baseline from the read-only Cocos client."""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path


LITERAL_REQUIRE_RE = re.compile(
    r"\brequire\s*(?:\(\s*)?([\"'])([^\"']+)\1\s*\)?"
)
ANY_REQUIRE_RE = re.compile(r"\brequire\s*(?:\(([^\n)]*)\)|([^\s;,)]+))")
API_RE = re.compile(r"\b(ccui|cc)(?:[.:][A-Za-z_][A-Za-z0-9_]*)+")
METHOD_RE = re.compile(
    r":(getChildByName|getChildByTag|setVisible|isVisible|clone|addChild|removeFromParent|"
    r"removeSelf|registerScriptHandler|addClickEventListener|setTouchEnabled|"
    r"setSwallowTouches|setContentSize|setPosition|setScale)\s*\("
)
CSB_RE = re.compile(r"[\"']([^\"']+\.csb)[\"']", re.IGNORECASE)
PROTOCOL_RE = re.compile(
    r"\b(?:LuaNetCmd\.[A-Za-z_][A-Za-z0-9_]*|"
    r"LuaNetSendMsg:[A-Za-z_][A-Za-z0-9_]*|"
    r"LuaNetRecvdMsg[.:][A-Za-z_][A-Za-z0-9_]*)"
)
CONFIG_ACCESS_RE = re.compile(
    r"\b(?:LDataConstMgr|JsonConfig)[.:][A-Za-z_][A-Za-z0-9_]*"
)
CONFIG_PATH_RE = re.compile(r"[\"']([^\"']+\.(?:dat|json|xml))[\"']", re.IGNORECASE)
GLOBAL_RE = re.compile(r"\b(?:g_[A-Za-z_][A-Za-z0-9_]*|[A-Z][A-Za-z0-9_]{2,})\b")
LOCAL_DECL_RE = re.compile(r"\blocal\s+([A-Za-z_][A-Za-z0-9_]*)")
FUNC_PARAM_RE = re.compile(r"\bfunction\b[^\n(]*\(([^)]*)\)")
TOLUA_MODULE_RE = re.compile(r"tolua_beginmodule\s*\([^,]+,\s*\"([^\"]+)\"\s*\)")
TOLUA_FUNCTION_RE = re.compile(r"tolua_function\s*\([^,]+,\s*\"([^\"]+)\"")
REGISTER_CALL_RE = re.compile(r"\b(register_all_[A-Za-z0-9_]+)\s*\(")

BUILTIN_GLOBALS = {
    "CS", "GC", "Lua", "LuaJIT", "UTF8", "API", "UI", "XML", "JSON", "SDK",
}
SELECTED_MODULE = "View.WelfareActivity.ReceiveTiliUI"
SELECTED_RELATIVE = Path("View/WelfareActivity/ReceiveTiliUI.lua")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def strip_comments(text: str) -> str:
    text = re.sub(r"--\[\[.*?\]\]", "", text, flags=re.DOTALL)
    return re.sub(r"--[^\n]*", "", text)


def module_name(relative: Path) -> str:
    return relative.with_suffix("").as_posix().replace("/", ".")


def analyze_lua(src_root: Path) -> tuple[
    list[dict], Counter, Counter, Counter, Counter, Counter, list[dict]
]:
    modules: list[dict] = []
    api_counts: Counter = Counter()
    global_counts: Counter = Counter()
    protocol_counts: Counter = Counter()
    config_access_counts: Counter = Counter()
    config_path_counts: Counter = Counter()
    dynamic_requires: list[dict] = []

    for path in sorted(src_root.rglob("*.lua")):
        relative = path.relative_to(src_root)
        raw = path.read_text(encoding="utf-8-sig", errors="replace")
        text = strip_comments(raw)
        literals = [match.group(2) for match in LITERAL_REQUIRE_RE.finditer(text)]
        literal_spans = [match.span() for match in LITERAL_REQUIRE_RE.finditer(text)]
        file_dynamic: list[dict] = []
        for match in ANY_REQUIRE_RE.finditer(text):
            if any(start <= match.start() < end for start, end in literal_spans):
                continue
            expr = (match.group(1) or match.group(2) or "").strip()
            line = text.count("\n", 0, match.start()) + 1
            item = {"file": relative.as_posix(), "line": line, "expression": expr[:240]}
            file_dynamic.append(item)
            dynamic_requires.append(item)

        apis = Counter(match.group(0) for match in API_RE.finditer(text))
        methods = Counter(match.group(1) for match in METHOD_RE.finditer(text))
        api_counts.update(apis)
        api_counts.update({f"method:{key}": value for key, value in methods.items()})

        locals_in_file = set(LOCAL_DECL_RE.findall(text))
        for params in FUNC_PARAM_RE.findall(text):
            locals_in_file.update(
                token.strip() for token in params.split(",")
                if re.fullmatch(r"[A-Za-z_][A-Za-z0-9_]*", token.strip())
            )
        globals_for_file = Counter(
            token for token in GLOBAL_RE.findall(text)
            if token not in locals_in_file and token not in BUILTIN_GLOBALS
        )
        global_counts.update(globals_for_file)
        protocol_refs = Counter(PROTOCOL_RE.findall(text))
        config_accesses = Counter(CONFIG_ACCESS_RE.findall(text))
        config_paths = Counter(CONFIG_PATH_RE.findall(text))
        protocol_counts.update(protocol_refs)
        config_access_counts.update(config_accesses)
        config_path_counts.update(config_paths)

        modules.append({
            "module": module_name(relative),
            "source": relative.as_posix(),
            "sha256": sha256(path),
            "literal_requires": sorted(set(literals)),
            "dynamic_requires": file_dynamic,
            "cocos_apis": dict(sorted(apis.items())),
            "node_methods": dict(sorted(methods.items())),
            "global_candidates": dict(globals_for_file.most_common(40)),
            "csb_paths": sorted(set(CSB_RE.findall(text))),
            "protocol_references": dict(sorted(protocol_refs.items())),
            "config_access_references": dict(sorted(config_accesses.items())),
            "config_path_references": dict(sorted(config_paths.items())),
        })
    return (
        modules,
        api_counts,
        global_counts,
        protocol_counts,
        config_access_counts,
        config_path_counts,
        dynamic_requires,
    )


def startup_order(src_root: Path) -> dict:
    main_path = src_root / "main.lua"
    common_path = src_root / "LCommonRequire.lua"
    main_text = strip_comments(main_path.read_text(encoding="utf-8-sig", errors="replace"))
    common_text = strip_comments(common_path.read_text(encoding="utf-8-sig", errors="replace"))
    main_requires = [match.group(2) for match in LITERAL_REQUIRE_RE.finditer(main_text)]
    array_match = re.search(r"local\s+requireArr\s*=\s*\{(.*?)\}\s*\n\s*local\s+function", common_text, re.DOTALL)
    common_requires = []
    if array_match:
        common_requires = re.findall(r"[\"']([^\"']+)[\"']", array_match.group(1))
    return {
        "main": main_requires,
        "deferred_common_require": common_requires,
        "evidence": {
            "main.lua": sha256(main_path),
            "LCommonRequire.lua": sha256(common_path),
        },
    }


def cpp_exports(client_root: Path) -> dict:
    lua_gen = client_root / "frameworks/runtime-src/Classes/LuaGen"
    app_delegate = client_root / "frameworks/runtime-src/Classes/AppDelegate.cpp"
    files: list[dict] = []
    modules: Counter = Counter()
    functions: Counter = Counter()
    registrations: list[str] = []
    for path in sorted(lua_gen.glob("*.cpp")):
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        file_modules = TOLUA_MODULE_RE.findall(text)
        file_functions = TOLUA_FUNCTION_RE.findall(text)
        file_registers = REGISTER_CALL_RE.findall(text)
        modules.update(file_modules)
        functions.update(file_functions)
        registrations.extend(file_registers)
        files.append({
            "source": path.relative_to(client_root).as_posix(),
            "sha256": sha256(path),
            "modules": sorted(set(file_modules)),
            "functions": sorted(set(file_functions)),
            "register_calls": file_registers,
        })
    app_text = app_delegate.read_text(encoding="utf-8-sig", errors="replace")
    return {
        "source_files": files,
        "module_counts": dict(modules.most_common()),
        "function_counts": dict(functions.most_common()),
        "registration_calls": registrations,
        "app_delegate": {
            "source": app_delegate.relative_to(client_root).as_posix(),
            "sha256": sha256(app_delegate),
            "registration_calls": REGISTER_CALL_RE.findall(app_text),
        },
    }


def write_markdown(report: dict, path: Path) -> None:
    selected = report["selected_module"]
    summary = report["summary"]
    startup = report["startup_order"]
    lines = [
        "# xLua Cocos Lua 依赖矩阵",
        "",
        f"生成时间：`{report['generated_at']}`",
        "",
        "## 汇总",
        "",
        "| 项 | 数量 |",
        "|---|---:|",
        f"| Lua 文件 | {summary['lua_files']} |",
        f"| 字面 require 边 | {summary['literal_require_edges']} |",
        f"| 动态 require | {summary['dynamic_require_calls']} |",
        f"| 未解析字面 require | {summary['unresolved_literal_requires']} |",
        f"| cc/ccui API 种类 | {summary['cocos_api_kinds']} |",
        f"| 协议引用种类 | {summary['protocol_reference_kinds']} |",
        f"| 配置访问引用种类 | {summary['config_access_reference_kinds']} |",
        f"| 配置路径引用种类 | {summary['config_path_reference_kinds']} |",
        f"| C++ 导出模块 | {summary['cpp_export_modules']} |",
        "",
        "## 启动顺序",
        "",
        "`main.lua`：" + " → ".join(f"`{item}`" for item in startup["main"]),
        "",
        f"`LCommonRequire.lua` 延迟数组：{len(startup['deferred_common_require'])} 项。",
        "",
        "## 首个无业务数据界面",
        "",
        f"- 模块：`{selected['module']}`",
        f"- 源文件：`{selected['source']}`",
        f"- 源 SHA-256：`{selected['sha256']}`",
        f"- CSB：`{', '.join(selected['csb_paths'])}`",
        f"- 字面 require：`{len(selected['literal_requires'])}`",
        f"- 动态 require：`{len(selected['dynamic_requires'])}`",
        "- 冻结：协议、服务器、存档、地图切换、业务状态、真实列表数据。",
        "",
        "## 高频 Cocos API",
        "",
        "| API | 次数 |",
        "|---|---:|",
    ]
    for name, count in report["top_cocos_apis"][:30]:
        lines.append(f"| `{name}` | {count} |")
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True, type=Path)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    workspace = args.workspace.resolve()
    client_root = workspace / "client/ProjectX"
    src_root = client_root / "src"
    output_root = workspace / "unity_game/Generated/LuaCompatibility/DependencyAudit"
    output_root.mkdir(parents=True, exist_ok=True)

    (
        modules,
        api_counts,
        global_counts,
        protocol_counts,
        config_access_counts,
        config_path_counts,
        dynamic_requires,
    ) = analyze_lua(src_root)
    by_name = {item["module"]: item for item in modules}
    known_modules = set(by_name)
    literal_edges = sum(len(item["literal_requires"]) for item in modules)
    unresolved = sorted({
        required
        for item in modules
        for required in item["literal_requires"]
        if required not in known_modules
    })
    selected = by_name.get(SELECTED_MODULE)
    cpp = cpp_exports(client_root)
    report = {
        "schema": "projectx-xlua-dependency-audit-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "source_root": str(src_root),
        "summary": {
            "lua_files": len(modules),
            "literal_require_edges": literal_edges,
            "dynamic_require_calls": len(dynamic_requires),
            "unresolved_literal_requires": len(unresolved),
            "cocos_api_kinds": len(api_counts),
            "global_candidate_kinds": len(global_counts),
            "protocol_reference_kinds": len(protocol_counts),
            "protocol_reference_occurrences": sum(protocol_counts.values()),
            "config_access_reference_kinds": len(config_access_counts),
            "config_access_reference_occurrences": sum(config_access_counts.values()),
            "config_path_reference_kinds": len(config_path_counts),
            "config_path_reference_occurrences": sum(config_path_counts.values()),
            "cpp_export_modules": len(cpp["module_counts"]),
        },
        "startup_order": startup_order(src_root),
        "selected_module": selected,
        "top_cocos_apis": api_counts.most_common(),
        "top_global_candidates": global_counts.most_common(),
        "protocol_references": protocol_counts.most_common(),
        "config_access_references": config_access_counts.most_common(),
        "config_path_references": config_path_counts.most_common(),
        "dynamic_requires": dynamic_requires,
        "unresolved_literal_requires": unresolved,
        "cpp_exports": cpp,
        "modules": modules,
    }

    failures: list[str] = []
    if selected is None:
        failures.append(f"selected module missing: {SELECTED_MODULE}")
    else:
        if selected["literal_requires"] or selected["dynamic_requires"]:
            failures.append("selected module unexpectedly requires another Lua module")
        if selected["protocol_references"] or selected["config_access_references"] or selected["config_path_references"]:
            failures.append("selected module unexpectedly references protocol or configuration data")
        if selected["csb_paths"] != ["csd/tililingquLayer.csb"]:
            failures.append(f"selected CSB drift: {selected['csb_paths']}")
        source_text = strip_comments(
            (src_root / SELECTED_RELATIVE).read_text(encoding="utf-8-sig", errors="replace")
        )
        forbidden = ["LTcpSocket", "LuaNet", "sendPacket", "WriteUInt", "ReadUInt", "save", "MapScene"]
        present = [token for token in forbidden if token in source_text]
        if present:
            failures.append(f"selected module contains frozen dependencies: {present}")

    report["strict_failures"] = failures
    json_path = output_root / "projectx_xlua_dependency_matrix.json"
    md_path = output_root / "projectx_xlua_dependency_matrix.md"
    json_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    write_markdown(report, md_path)

    print(json.dumps({
        "report": str(json_path),
        "report_sha256": sha256(json_path),
        "markdown": str(md_path),
        "summary": report["summary"],
        "selected_module": SELECTED_MODULE,
        "strict_failures": failures,
    }, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
