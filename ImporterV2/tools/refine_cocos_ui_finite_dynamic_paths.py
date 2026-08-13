#!/usr/bin/env python3
"""Resolve finite Lua getChildByName families from explicit source bounds.

Only literal strings, literal numeric loop bounds, literal table entries and
literal assignments are evaluated. Business collections, function parameters
and runtime constants remain unresolved.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path
from typing import Any


ASSIGN_RE = re.compile(r"^\s*(?:local\s+)?([A-Za-z_]\w*)\s*=\s*(.+?)\s*;?\s*$")
FOR_RE = re.compile(r"^\s*for\s+([A-Za-z_]\w*)\s*=\s*(\d+)\s*,\s*([#A-Za-z_]?[\w.]*)\s*(?:,\s*(\d+)\s*)?do\s*$")
TABLE_RE = re.compile(r"(?m)^\s*(?:local\s+)?([A-Za-z_]\w*)\s*=\s*\{([^}\r\n]*)\}")
STRING_RE = re.compile(r"^(['\"])(.*)\1$")
CHILD_CALL_RE = re.compile(r":\s*getChildByName\s*\(\s*(['\"])([^'\"]+)\1\s*\)")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def posix(value: Path | str) -> str:
    return str(value).replace("\\", "/")


def strip_comment(value: str) -> str:
    quote = ""
    for index, char in enumerate(value):
        if quote:
            if char == quote and (index == 0 or value[index - 1] != "\\"):
                quote = ""
        elif char in "'\"":
            quote = char
        elif value[index:index + 2] == "--":
            return value[:index].rstrip()
    return value.strip()


def split_concat(expression: str) -> list[str]:
    parts: list[str] = []
    quote = ""
    start = 0
    index = 0
    while index < len(expression):
        char = expression[index]
        if quote:
            if char == quote and (index == 0 or expression[index - 1] != "\\"):
                quote = ""
        elif char in "'\"":
            quote = char
        elif expression[index:index + 2] == "..":
            parts.append(expression[start:index].strip())
            start = index + 2
            index += 1
        index += 1
    parts.append(expression[start:].strip())
    return parts


def literal_constants(lines: list[str], before: int) -> dict[str, str]:
    result: dict[str, str] = {}
    for line in lines[:before]:
        match = ASSIGN_RE.match(strip_comment(line))
        if not match:
            continue
        value = match.group(2).strip().rstrip(";")
        literal = STRING_RE.match(value)
        if literal:
            result[match.group(1)] = literal.group(2)
        elif re.fullmatch(r"\d+", value):
            result[match.group(1)] = value
    return result


def literal_tables(text: str) -> dict[str, list[str]]:
    result: dict[str, list[str]] = {}
    for match in TABLE_RE.finditer(text):
        values = []
        for token in match.group(2).split(","):
            literal = STRING_RE.match(token.strip())
            if literal:
                values.append(literal.group(2))
            elif token.strip():
                values = []
                break
        if values:
            result[match.group(1)] = values
    return result


def nearby_assignment(lines: list[str], line_index: int, variable: str) -> tuple[str, int] | None:
    for index in range(line_index - 1, max(-1, line_index - 8), -1):
        match = ASSIGN_RE.match(strip_comment(lines[index]))
        if match and match.group(1) == variable:
            return match.group(2).strip().rstrip(";"), index
    return None


def nearby_loop(lines: list[str], line_index: int, expression_line: int, constants: dict[str, str], tables: dict[str, list[str]]) -> tuple[str, list[int], int] | None:
    def values(match: re.Match[str]) -> tuple[str, list[int]] | None:
        end_token = match.group(3)
        if end_token.isdigit():
            end = int(end_token)
        elif end_token.startswith("#") and end_token[1:] in tables:
            end = len(tables[end_token[1:]])
        elif end_token in constants and str(constants[end_token]).isdigit():
            end = int(constants[end_token])
        else:
            return None
        start, step = int(match.group(2)), int(match.group(4) or 1)
        if step <= 0 or end < start or ((end - start) // step) + 1 > 128:
            return None
        return match.group(1), list(range(start, end + 1, step))
    for index in range(expression_line - 1, max(-1, expression_line - 8), -1):
        match = FOR_RE.match(strip_comment(lines[index]))
        if match:
            resolved = values(match)
            return (resolved[0], resolved[1], index) if resolved else None
    for index in range(line_index - 1, max(-1, line_index - 12), -1):
        match = FOR_RE.match(strip_comment(lines[index]))
        if match:
            resolved = values(match)
            return (resolved[0], resolved[1], index) if resolved else None
    return None


def evaluate_atom(atom: str, env: dict[str, str | int]) -> str | None:
    atom = atom.strip()
    literal = STRING_RE.match(atom)
    if literal:
        return literal.group(2)
    if re.fullmatch(r"\d+", atom):
        return atom
    if atom in env:
        return str(env[atom])
    return None


def evaluate_expression(expression: str, env: dict[str, str | int], tables: dict[str, list[str]]) -> str | None:
    expression = expression.strip().rstrip(";")
    array = re.fullmatch(r"([A-Za-z_]\w*)\s*\[\s*([A-Za-z_]\w*)\s*\]", expression)
    if array and array.group(1) in tables and array.group(2) in env:
        index = int(env[array.group(2)]) - 1
        values = tables[array.group(1)]
        return values[index] if 0 <= index < len(values) else None
    fmt = re.fullmatch(r"string\.format\s*\(\s*(['\"])(.*?)\1\s*,\s*([A-Za-z_]\w*)\s*\)", expression)
    if fmt and fmt.group(3) in env and re.fullmatch(r"[^%]*%d[^%]*", fmt.group(2)):
        return fmt.group(2).replace("%d", str(env[fmt.group(3)]), 1)
    parts = split_concat(expression)
    values = [evaluate_atom(part, env) for part in parts]
    return "".join(values) if values and all(value is not None for value in values) else None


def resolve_names(record: dict[str, Any], root: Path) -> tuple[list[str], list[dict[str, Any]], str]:
    source = root / record["sourceFile"]
    text = source.read_text(encoding="utf-8-sig", errors="replace")
    lines = text.splitlines()
    line_index = record["line"] - 1
    expression = record["argumentExpression"].split(",", 1)[0].strip()
    expression_line = line_index
    identifier = re.fullmatch(r"([A-Za-z_]\w*)", expression)
    if identifier:
        assignment = nearby_assignment(lines, line_index, identifier.group(1))
        if assignment:
            expression, expression_line = assignment
    constants = literal_constants(lines, line_index)
    tables = literal_tables(text)
    loop = nearby_loop(lines, line_index, expression_line, constants, tables)
    evidence: list[dict[str, Any]] = []
    names: list[str] = []
    if loop:
        variable, values, loop_line = loop
        for value in values:
            env: dict[str, str | int] = dict(constants)
            env[variable] = value
            resolved = evaluate_expression(expression, env, tables)
            if resolved is None:
                return [], [], "expression-not-finite-literal"
            names.append(resolved)
        evidence.append({"kind": "literal-numeric-loop", "line": loop_line + 1, "variable": variable, "values": values})
    else:
        resolved = evaluate_expression(expression, constants, tables)
        if resolved is None:
            return [], [], "no-literal-finite-bound"
        names.append(resolved)
    evidence.append({"kind": "literal-expression", "line": expression_line + 1, "expression": expression})
    return sorted(set(names)), evidence, "resolved"


def variable_paths(text: str, csbs: list[str], nodes_by_path: dict[tuple[str, str], dict[str, Any]]) -> dict[str, set[tuple[str, str]]]:
    result: dict[str, set[tuple[str, str]]] = {}
    roots = [(csb, min((path for source, path in nodes_by_path if source == csb), key=lambda value: value.count("/"), default="")) for csb in csbs]
    lines = text.splitlines()
    for _ in range(5):
        changed = False
        for line in lines:
            clean = strip_comment(line)
            assignment = re.match(r"^\s*(?:local\s+)?([A-Za-z_][\w.\[\]]*)\s*=\s*(.+?)\s*;?\s*$", clean)
            if not assignment:
                continue
            target, rhs = assignment.group(1), assignment.group(2)
            new_paths: set[tuple[str, str]] = set()
            if "CSLoader:createNode" in rhs:
                new_paths.update((csb, path) for csb, path in roots if path)
            alias = re.fullmatch(r"([A-Za-z_][\w.\[\]]*)", rhs)
            if alias:
                new_paths.update(result.get(alias.group(1), set()))
            child_calls = list(CHILD_CALL_RE.finditer(rhs))
            if child_calls:
                first = child_calls[0]
                base = rhs[:first.start()].strip()
                current = set(result.get(base, set()))
                if not current and base in ("self.m_pUILayer", "self.resourceNode_", "self.m_pBgLayer"):
                    current.update((csb, path) for csb, path in roots if path)
                for call in child_calls:
                    name = call.group(2)
                    next_paths: set[tuple[str, str]] = set()
                    for csb, parent in current:
                        path = parent + "/" + name
                        if (csb, path) in nodes_by_path:
                            next_paths.add((csb, path))
                    current = next_paths
                new_paths.update(current)
            if new_paths and not new_paths.issubset(result.setdefault(target, set())):
                result[target].update(new_paths)
                changed = True
        if not changed:
            break
    return result


def dynamic_receiver(call_context: str) -> str:
    match = re.search(r"([A-Za-z_][\w.\[\]]*)\s*:\s*getChildByName\s*\((?!\s*['\"])", call_context)
    return match.group(1) if match else ""


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    root = Path(args.workspace).resolve()
    source_path = root / "unity_game" / "Generated" / "CocosUi" / "DynamicCompatibility" / "cocos_ui_dynamic_reference_manifest.json"
    authority_path = root / "unity_game" / "Generated" / "CocosUi" / "AuthoritativeMapping" / "cocos_ui_authoritative_mapping_manifest.json"
    source = json.loads(source_path.read_text(encoding="utf-8-sig"))
    authority = json.loads(authority_path.read_text(encoding="utf-8-sig"))
    nodes_by_csb_name: dict[tuple[str, str], list[dict[str, Any]]] = {}
    nodes_by_path: dict[tuple[str, str], dict[str, Any]] = {}
    for node in authority["nodes"]:
        nodes_by_csb_name.setdefault((node["csbPath"], node.get("name", "")), []).append(node)
        nodes_by_path[(node["csbPath"], node["path"])] = node

    results: list[dict[str, Any]] = []
    cases: dict[tuple[str, str], dict[str, Any]] = {}
    candidates = [
        record for record in source["records"]
        if record["kind"] == "dynamicGetChildByName" and record["activeCode"]
        and record["proofStatus"] in ("bounded-source-candidates", "unresolved-static")
    ]
    for record in candidates:
        names, evidence, status = resolve_names(record, root)
        lua_text = (root / record["sourceFile"]).read_text(encoding="utf-8-sig", errors="replace")
        receiver = dynamic_receiver(record["callContext"])
        paths = variable_paths(lua_text, record["candidateCsbPaths"], nodes_by_path)
        parent_paths = sorted(paths.get(receiver, set()))
        matched: list[dict[str, Any]] = []
        missing: list[str] = []
        for name in names:
            name_matches = []
            for csb, parent_path in parent_paths:
                node = nodes_by_path.get((csb, parent_path + "/" + name))
                if node:
                    name_matches.append(node)
            if not name_matches:
                missing.append(name)
            for node in name_matches:
                item = {"csbPath": node["csbPath"], "nodePath": node["path"], "name": name, "className": node.get("className", "")}
                matched.append(item)
                cases[(item["csbPath"], item["nodePath"])] = item
        proof = "source-proven-finite-family" if names and parent_paths and matched and not missing else ("source-family-missing-node" if names and parent_paths else "unresolved")
        results.append({
            "recordId": record["id"], "sourceFile": record["sourceFile"], "line": record["line"],
            "function": record["function"], "argumentExpression": record["argumentExpression"],
            "candidateCsbPaths": record["candidateCsbPaths"], "resolvedNames": names,
            "receiverExpression": receiver, "candidateParentPaths": [{"csbPath": item[0], "nodePath": item[1]} for item in parent_paths],
            "matchedNodes": matched, "missingNames": missing, "evidence": evidence,
            "resolution": status, "proofStatus": proof,
        })

    proof_counts = Counter(item["proofStatus"] for item in results)
    proven_calls = [item for item in results if item["proofStatus"] == "source-proven-finite-family"]
    errors: list[str] = []
    if len(candidates) != 43:
        errors.append(f"Expected 43 previously unproven active dynamic child calls, got {len(candidates)}")
    if not proven_calls:
        errors.append("No finite dynamic path family was proven")
    report = {
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(), "success": not errors,
        "scope": "Finite literal Lua child-name families only; no Lua execution, business collection length, function-parameter inference, protocol, server, save, or steam_game access.",
        "activeDynamicChildCalls": len(candidates), "sourceProvenFiniteCalls": len(proven_calls),
        "sourceProvenFiniteNames": sum(len(item["resolvedNames"]) for item in proven_calls),
        "uniqueRuntimeCases": len(cases), "proofStatusCounts": dict(sorted(proof_counts.items())),
        "errors": errors,
        "limitations": [
            "Only literal numeric loops, literal string concatenation, one-%d string.format, and literal string tables are evaluated.",
            "Runtime collection sizes, pairs/ipairs data, function parameters, imported constants, and ambiguous CSB callers remain frozen.",
        ],
    }
    output = root / "unity_game" / "Generated" / "CocosUi" / "DynamicPathClosure"
    output.mkdir(parents=True, exist_ok=True)
    manifest_path = output / "cocos_ui_finite_dynamic_path_manifest.json"
    report_path = output / "cocos_ui_finite_dynamic_path_report.json"
    manifest = {"schemaVersion": 1, "summary": report, "calls": results, "runtimeCases": sorted(cases.values(), key=lambda item: (item["csbPath"].lower(), item["nodePath"]))}
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    report["evidence"] = {
        "manifestPath": posix(manifest_path.relative_to(root)), "manifestSha256": sha256(manifest_path),
        "sourceDynamicManifestSha256": sha256(source_path), "authoritativeManifestSha256": sha256(authority_path),
    }
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 2 if args.strict and errors else 0


if __name__ == "__main__":
    raise SystemExit(main())
