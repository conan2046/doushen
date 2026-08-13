#!/usr/bin/env python3
"""Build a source-evidence matrix for dynamic Cocos UI compatibility calls.

The scanner is deliberately conservative.  A CSB or node candidate is emitted
only when it is backed by a Lua string literal/assignment and by the existing
authoritative CSB node manifest.  Identifiers are never interpreted by name.
It does not execute Lua and never reads steam_game.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter, defaultdict
from datetime import datetime, timezone
from pathlib import Path
from typing import Any


DYNAMIC_CSB_RE = re.compile(r"(?:cc\.)?CSLoader\s*:\s*(createNode|createTimeline)\s*\((?!\s*['\"])")
DYNAMIC_CHILD_RE = re.compile(r"getChildByName\s*\((?!\s*['\"])")
CLONE_RE = re.compile(r"(?<![-\w])clone\s*\(")
ADD_CHILD_RE = re.compile(r"(?<![-\w])addChild\s*\(")
LITERAL_CSB_RE = re.compile(r"(?:cc\.)?CSLoader\s*:\s*(?:createNode|createTimeline)\s*\(\s*(['\"])([^'\"]+?\.csb)\1", re.I)
LITERAL_CHILD_RE = re.compile(r"getChildByName\s*\(\s*(['\"])([^'\"]+)\1")
STRING_ASSIGN_RE = re.compile(r"(?m)^\s*(?:local\s+)?([A-Za-z_]\w*)\s*=\s*(['\"])([^'\"\r\n]+)\2\s*;?\s*(?:--.*)?$")
FUNCTION_RE = re.compile(r"^\s*(?:local\s+)?function\s+([\w.:]+)\s*\(([^)]*)\)")
METHOD_CLONE_RE = re.compile(r"([A-Za-z_][\w.\[\]]*)\s*:\s*clone\s*\(")
METHOD_ADD_RE = re.compile(r"([A-Za-z_][\w.\[\]():]*)\s*:\s*addChild\s*\(")
PROVENANCE_RE = re.compile(
    r"(?m)^\s*(?:local\s+)?([A-Za-z_][\w.\[\]]*)\s*=.*?getChildByName\s*\(\s*(['\"])([^'\"]+)\2"
)
CLONE_ASSIGN_RE = re.compile(
    r"(?m)^\s*(?:local\s+)?([A-Za-z_][\w.\[\]]*)\s*=\s*([A-Za-z_][\w.\[\]]*)\s*:\s*clone\s*\("
)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def posix(path: Path | str) -> str:
    return str(path).replace("\\", "/")


def line_number(text: str, offset: int) -> int:
    return text.count("\n", 0, offset) + 1


def normalize_csb(value: str) -> str:
    value = value.strip().replace("\\", "/")
    while value.startswith("./"):
        value = value[2:]
    return value


def call_text(text: str, start: int) -> str:
    line_end = text.find("\n", start)
    if line_end < 0:
        line_end = len(text)
    return text[start:line_end].strip()


def argument_text(text: str, open_paren: int) -> str:
    depth = 0
    quote = ""
    escaped = False
    for index in range(open_paren, len(text)):
        char = text[index]
        if quote:
            if escaped:
                escaped = False
            elif char == "\\":
                escaped = True
            elif char == quote:
                quote = ""
            continue
        if char in "'\"":
            quote = char
        elif char == "(":
            depth += 1
        elif char == ")":
            depth -= 1
            if depth == 0:
                return text[open_paren + 1:index].strip()
    return text[open_paren + 1:].splitlines()[0].strip()


def function_context(lines: list[str], target_line: int) -> dict[str, Any]:
    # Lua block parsing is intentionally avoided here: the declaration is
    # evidence, while a guessed block end would be stronger than the source.
    for index in range(target_line - 1, -1, -1):
        match = FUNCTION_RE.match(lines[index])
        if match:
            return {"name": match.group(1), "declarationLine": index + 1, "parameters": match.group(2).strip()}
    return {"name": "<file-scope>", "declarationLine": 1, "parameters": ""}


def is_commented(line: str, column: int) -> bool:
    marker = line.find("--")
    return marker >= 0 and marker <= column


def file_constants(text: str) -> dict[str, list[dict[str, Any]]]:
    result: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for match in STRING_ASSIGN_RE.finditer(text):
        result[match.group(1)].append({"value": match.group(3), "line": line_number(text, match.start())})
    return result


def resolve_literal_expression(expression: str, constants: dict[str, list[dict[str, Any]]]) -> list[dict[str, Any]]:
    expression = expression.strip().rstrip(";")
    literal = re.fullmatch(r"(['\"])([^'\"]+)\1", expression)
    if literal:
        return [{"value": literal.group(2), "evidence": "call-literal"}]
    identifier = re.fullmatch(r"([A-Za-z_]\w*)", expression)
    if identifier:
        return [
            {"value": item["value"], "evidence": f"literal-assignment:{identifier.group(1)}:{item['line']}"}
            for item in constants.get(identifier.group(1), [])
        ]
    return []


def provenance(text: str) -> dict[str, list[dict[str, Any]]]:
    result: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for match in PROVENANCE_RE.finditer(text):
        result[match.group(1)].append({"nodeName": match.group(3), "line": line_number(text, match.start())})
    # A clone result has the same original template identity as its proven
    # source.  This follows an explicit assignment only; no identifier-name
    # interpretation is involved.
    clone_assignments = list(CLONE_ASSIGN_RE.finditer(text))
    for _ in range(4):
        changed = False
        for match in clone_assignments:
            target, source = match.group(1), match.group(2)
            for item in result.get(source, []):
                proof = {"nodeName": item["nodeName"], "line": item["line"], "viaCloneLine": line_number(text, match.start())}
                if proof not in result[target]:
                    result[target].append(proof)
                    changed = True
        if not changed:
            break
    return result


def candidate_nodes(
    variable: str,
    variable_evidence: dict[str, list[dict[str, Any]]],
    csbs: list[str],
    nodes_by_csb_name: dict[tuple[str, str], list[dict[str, Any]]],
) -> list[dict[str, Any]]:
    result: list[dict[str, Any]] = []
    for proof in variable_evidence.get(variable, []):
        for csb in csbs:
            for node in nodes_by_csb_name.get((csb, proof["nodeName"]), []):
                evidence = f"getChildByName-literal:{proof['nodeName']}:{proof['line']}"
                if proof.get("viaCloneLine"):
                    evidence += f"->clone-assignment:{proof['viaCloneLine']}"
                result.append({
                    "csbPath": csb,
                    "nodePath": node["path"],
                    "className": node.get("className", ""),
                    "evidence": evidence,
                })
    unique = {(item["csbPath"], item["nodePath"]): item for item in result}
    return sorted(unique.values(), key=lambda item: (item["csbPath"].lower(), item["nodePath"]))


def classify(record: dict[str, Any]) -> str:
    if not record["activeCode"]:
        return "inactive_comment"
    joined = " ".join((record["sourceFile"], record["function"]["name"], record["callContext"])).lower()
    if record["kind"] == "clone" and record.get("cloneForm") == "global-lua-clone":
        return "business_data_clone"
    if "/network/" in joined or any(token in joined for token in ("recvmsg", "sendmsg", "socket", "protocol")):
        return "protocol_server_dependency"
    if record["kind"] == "clone" and record["candidateNodeTemplates"]:
        return "template_copy"
    if record["kind"] == "addChild" and record["candidateNodeTemplates"]:
        return "dynamic_list_or_container_template"
    if record["kind"] in ("dynamicCsb", "dynamicGetChildByName") and record["candidateCsbPaths"]:
        return "source_proven_frontend_lookup"
    if any(token in joined for token in ("userdata", "result", "manager", "data", "msg", "config")):
        return "business_data_driven"
    if record["kind"] == "addChild":
        return "frontend_or_runtime_container_unresolved"
    return "unable_to_prove_statically"


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    root = Path(args.workspace).resolve()
    client = root / "client" / "ProjectX"
    manifest_path = root / "unity_game" / "Generated" / "CocosUi" / "AuthoritativeMapping" / "cocos_ui_authoritative_mapping_manifest.json"
    output = root / "unity_game" / "Generated" / "CocosUi" / "DynamicCompatibility"
    manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig"))

    known_csbs = {entry["csbPath"] for entry in manifest["prefabs"]}
    csb_lower = {value.lower(): value for value in known_csbs}
    nodes_by_csb_name: dict[tuple[str, str], list[dict[str, Any]]] = defaultdict(list)
    for node in manifest["nodes"]:
        nodes_by_csb_name[(node["csbPath"], node.get("name", ""))].append(node)

    records: list[dict[str, Any]] = []
    patterns = (("dynamicCsb", DYNAMIC_CSB_RE), ("dynamicGetChildByName", DYNAMIC_CHILD_RE), ("clone", CLONE_RE), ("addChild", ADD_CHILD_RE))
    for lua_path in sorted((client / "src").rglob("*.lua"), key=lambda item: posix(item).lower()):
        text = lua_path.read_text(encoding="utf-8-sig", errors="replace")
        lines = text.splitlines()
        constants = file_constants(text)
        variable_evidence = provenance(text)

        literal_file_csbs = [normalize_csb(match.group(2)) for match in LITERAL_CSB_RE.finditer(text)]
        resolved_file_csbs = [csb_lower[value.lower()] for value in literal_file_csbs if value.lower() in csb_lower]
        for match in DYNAMIC_CSB_RE.finditer(text):
            args_text = argument_text(text, text.find("(", match.start()))
            for resolved in resolve_literal_expression(args_text.split(",", 1)[0], constants):
                value = normalize_csb(resolved["value"])
                if value.lower() in csb_lower:
                    resolved_file_csbs.append(csb_lower[value.lower()])
        file_csbs = sorted(set(resolved_file_csbs), key=str.lower)

        for kind, regex in patterns:
            for match in regex.finditer(text):
                line_no = line_number(text, match.start())
                line = lines[line_no - 1] if line_no <= len(lines) else ""
                column = match.start() - (text.rfind("\n", 0, match.start()) + 1)
                open_paren = text.find("(", match.start())
                args_text = argument_text(text, open_paren)
                call = call_text(text, match.start())
                function = function_context(lines, line_no)
                active = not is_commented(line, column)
                candidates = list(file_csbs)
                candidate_templates: list[dict[str, Any]] = []
                expression_proof: list[dict[str, Any]] = []
                clone_form = ""
                receiver = ""
                parent_candidates: list[dict[str, Any]] = []
                child_candidates: list[dict[str, Any]] = []

                if kind == "dynamicCsb":
                    expression_proof = resolve_literal_expression(args_text.split(",", 1)[0], constants)
                    candidates = sorted({
                        csb_lower[item["value"].lower()]
                        for item in expression_proof
                        if item["value"].lower() in csb_lower
                    }, key=str.lower)
                elif kind == "dynamicGetChildByName":
                    expression_proof = resolve_literal_expression(args_text.split(",", 1)[0], constants)
                    for item in expression_proof:
                        for csb in file_csbs:
                            for node in nodes_by_csb_name.get((csb, item["value"]), []):
                                candidate_templates.append({
                                    "csbPath": csb,
                                    "nodePath": node["path"],
                                    "className": node.get("className", ""),
                                    "evidence": item["evidence"],
                                })
                elif kind == "clone":
                    method_match = METHOD_CLONE_RE.search(line)
                    if method_match:
                        clone_form = "cocos-node-method"
                        receiver = method_match.group(1)
                        candidate_templates = candidate_nodes(receiver, variable_evidence, file_csbs, nodes_by_csb_name)
                    else:
                        clone_form = "global-lua-clone"
                elif kind == "addChild":
                    method_match = METHOD_ADD_RE.search(line)
                    if method_match:
                        receiver = method_match.group(1)
                        parent_candidates = candidate_nodes(receiver, variable_evidence, file_csbs, nodes_by_csb_name)
                        first_argument = args_text.split(",", 1)[0].strip()
                        if re.fullmatch(r"[A-Za-z_][\w.\[\]]*", first_argument):
                            child_candidates = candidate_nodes(first_argument, variable_evidence, file_csbs, nodes_by_csb_name)
                        candidate_templates = child_candidates

                unique_templates = {(item["csbPath"], item["nodePath"]): item for item in candidate_templates}
                candidate_templates = sorted(unique_templates.values(), key=lambda item: (item["csbPath"].lower(), item["nodePath"]))
                if not active:
                    proof_status = "inactive-comment"
                elif candidate_templates:
                    proof_status = "source-proven"
                elif kind == "dynamicCsb" and len(candidates) == 1:
                    proof_status = "source-proven"
                elif len(candidates) > 0:
                    proof_status = "bounded-source-candidates"
                else:
                    proof_status = "unresolved-static"

                context_start = max(0, line_no - 2)
                context_end = min(len(lines), line_no + 1)
                record = {
                    "id": f"{kind}:{len(records) + 1:04d}",
                    "kind": kind,
                    "sourceFile": posix(lua_path.relative_to(root)),
                    "line": line_no,
                    "function": function,
                    "activeCode": active,
                    "callContext": line.strip(),
                    "sourceWindow": [{"line": index + 1, "text": lines[index].rstrip()} for index in range(context_start, context_end)],
                    "argumentExpression": args_text,
                    "receiverExpression": receiver,
                    "cloneForm": clone_form,
                    "literalExpressionEvidence": expression_proof,
                    "candidateCsbPaths": candidates,
                    "candidateNodeTemplates": candidate_templates,
                    "candidateParentNodes": parent_candidates,
                    "candidateChildNodes": child_candidates,
                    "proofStatus": proof_status,
                }
                record["classification"] = classify(record)
                records.append(record)

    counts = Counter(record["kind"] for record in records)
    proof_counts = Counter(record["proofStatus"] for record in records)
    classification_counts = Counter(record["classification"] for record in records)
    expected = {"dynamicCsb": 20, "dynamicGetChildByName": 89, "clone": 317, "addChild": 645}
    errors = [f"{kind}: expected {value}, got {counts[kind]}" for kind, value in expected.items() if counts[kind] != value]

    cpp_paths = [
        client / "frameworks" / "cocos2d-x" / "cocos" / "2d" / "CCNode.cpp",
        client / "frameworks" / "cocos2d-x" / "cocos" / "ui" / "UIWidget.cpp",
    ]
    cpp_evidence = [{"sourcePath": posix(path.relative_to(root)), "sha256": sha256(path)} for path in cpp_paths]
    report = {
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "success": not errors,
        "scope": "Static source evidence only; no Lua execution, business data, protocol, server, save, map switch, or steam_game access.",
        "counts": dict(sorted(counts.items())),
        "expectedCounts": expected,
        "proofStatusCounts": dict(sorted(proof_counts.items())),
        "classificationCounts": dict(sorted(classification_counts.items())),
        "cppEvidence": cpp_evidence,
        "knownSourceGaps": [
            "client/ProjectX/src/View/KaPaiPet/PetBagPetSubUI.lua:28 -> csd/yingxiongbeibaoUI.csb",
            "client/ProjectX/src/View/tmp/CultivateJingLianUI.lua:40 -> csd/zhuangbeijinglian.csb",
            "client/ProjectX/src/View/tmp/CultivateJueXingUI.lua:41 -> csd/zhuangbeijuexing.csb",
        ],
        "limitations": [
            "A variable is resolved only from explicit string assignments; its name is never treated as evidence.",
            "Function context is the nearest preceding Lua function declaration and is reported as lexical context, not a claimed full Lua AST scope.",
            "Unresolved generic framework calls and business/protocol-driven values remain frozen.",
            "Commented matches remain in the matrix because the authoritative baseline counts them lexically, but they are marked inactive.",
        ],
        "errors": errors,
    }
    output.mkdir(parents=True, exist_ok=True)
    matrix_path = output / "cocos_ui_dynamic_reference_manifest.json"
    report_path = output / "cocos_ui_dynamic_reference_report.json"
    matrix_path.write_text(json.dumps({"schemaVersion": 1, "summary": report, "records": records}, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    report["evidence"] = {
        "manifestPath": posix(matrix_path.relative_to(root)),
        "manifestBytes": matrix_path.stat().st_size,
        "manifestSha256": sha256(matrix_path),
        "authoritativeManifestSha256": sha256(manifest_path),
    }
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 2 if args.strict and errors else 0


if __name__ == "__main__":
    raise SystemExit(main())
