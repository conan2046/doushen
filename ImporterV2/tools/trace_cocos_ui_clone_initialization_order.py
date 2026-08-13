#!/usr/bin/env python3
"""Prove clone templates using Cocos UI initialization order.

Only source-explicit constructor, Init call order, literal CreateUINode/CSLoader
roots, literal child paths and field assignments are accepted. Business data,
runtime graphics, partial caller sets and name-based inference remain frozen.
"""

from __future__ import annotations

import argparse
import hashlib
import importlib.util
import json
import re
import sys
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path
from typing import Any


CREATE_UI_RE = re.compile(r"(?:CreateUINode|CSLoader\s*:\s*createNode)\s*\(\s*(['\"])([^'\"]+?\.csb)\1")
SELF_CALL_RE = re.compile(r"\bself\s*:\s*([A-Za-z_]\w*)\s*\(")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def posix(value: Path | str) -> str:
    return str(value).replace("\\", "/")


def load_caller_module(root: Path):
    path = root / "unity_game" / "ImporterV2" / "tools" / "trace_cocos_ui_clone_addchild_callers.py"
    spec = importlib.util.spec_from_file_location("cocos_caller_trace", path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[spec.name] = module
    spec.loader.exec_module(module)
    return module


def function_lines(analyzer, function) -> list[tuple[int, str]]:
    lines = analyzer.lines[function.source_file]
    return [(line, analyzer_module.strip_comment(lines[line - 1])) for line in range(function.start_line, function.end_line + 1)]


def method_call_sequence(analyzer, function) -> list[dict[str, Any]]:
    result = []
    for line, text in function_lines(analyzer, function):
        for match in SELF_CALL_RE.finditer(text):
            result.append({"line": line, "method": match.group(1), "text": text.strip()})
    return result


def unique_call_route(analyzer, source_file: str, start_function, target_method: str,
                      max_depth: int = 4) -> list[dict[str, Any]] | None:
    """Return the only source-explicit self-call route to target_method.

    The route contains the top-level Init call and any nested calls. Ambiguous
    routes are rejected instead of selecting one by name or source order.
    """
    routes: list[list[dict[str, Any]]] = []

    def walk(function, route: list[dict[str, Any]], seen: set[str], depth: int) -> None:
        if depth > max_depth:
            return
        for call in method_call_sequence(analyzer, function):
            step = {**call, "function": function.qname}
            candidate = route + [step]
            if call["method"] == target_method:
                routes.append(candidate)
                continue
            nested = analyzer.definition(function.owner + ":" + call["method"], source_file)
            if nested is None or nested.qname in seen:
                continue
            walk(nested, candidate, seen | {nested.qname}, depth + 1)

    walk(start_function, [], {start_function.qname}, 0)
    return routes[0] if len(routes) == 1 else None


def constructor_proof(analyzer, owner: str) -> tuple[dict[str, Any] | None, str]:
    new = analyzer.definition(owner + ":New")
    init = analyzer.definition(owner + ":Init")
    if new is None or init is None:
        return None, "missing-unique-new-or-init"
    new_lines = function_lines(analyzer, new)
    init_call = next((line for line, text in new_lines if re.search(r"\bo\s*:\s*Init\s*\(", text)), 0)
    return_line = next((line for line, text in new_lines if re.search(r"\breturn\s+o\b", text)), 0)
    if not init_call or not return_line or init_call >= return_line:
        return None, "constructor-does-not-complete-init-before-return"
    return {
        "newFunction": new.qname, "newLine": new.start_line, "initCallLine": init_call,
        "returnLine": return_line, "initFunction": init.qname, "initLine": init.start_line,
        "initCallSequence": method_call_sequence(analyzer, init),
    }, "resolved"


def order_proof(analyzer, clone: dict[str, Any], proof, receiver: str) -> tuple[dict[str, Any] | None, str]:
    source_file = clone["sourceFile"]
    enclosing = analyzer.function_at(source_file, clone["line"])
    if enclosing is None or not enclosing.owner:
        return None, "missing-enclosing-owner"
    owner = enclosing.owner
    constructor, reason = constructor_proof(analyzer, owner)
    if constructor is None:
        return None, reason
    assignments = []
    for assignment in analyzer.assignments.get((source_file, receiver), []):
        if assignment.expression.strip().startswith("nil"):
            continue
        resolved = analyzer.resolve(source_file, assignment.function, assignment.expression)
        if any(item.key == proof.key for item in resolved):
            assignments.append(assignment)
    if len(assignments) != 1:
        return None, "non-unique-template-assignment"
    assignment = assignments[0]
    assignment_function = analyzer.definition(assignment.function, source_file)
    init = analyzer.definition(owner + ":Init", source_file)
    if assignment_function is None or init is None:
        return None, "missing-assignment-or-init-function"
    sequence = constructor["initCallSequence"]
    assignment_index = -1
    assignment_route = []
    if assignment.function == init.qname:
        assignment_index = next((index for index, item in enumerate(sequence) if item["line"] > assignment.line), len(sequence))
    else:
        assignment_route = unique_call_route(analyzer, source_file, init, assignment_function.method) or []
        if assignment_route:
            top_call = assignment_route[0]
            assignment_index = next((index for index, item in enumerate(sequence)
                                     if item["line"] == top_call["line"] and item["method"] == top_call["method"]), -1)
    if assignment_index < 0:
        return None, "assignment-method-not-called-by-init"
    root_evidence = []
    for match in CREATE_UI_RE.finditer(analyzer.texts[source_file]):
        csb = analyzer_module.normalize_csb(match.group(2))
        if csb != proof.csb_path:
            continue
        line = analyzer.texts[source_file].count("\n", 0, match.start()) + 1
        function = analyzer.function_at(source_file, line)
        root_evidence.append({"csbPath": csb, "line": line, "function": function.qname if function else ""})
    valid_roots = []
    for root in root_evidence:
        if root["function"] == init.qname and root["line"] < assignment.line:
            valid_roots.append(root)
            continue
        root_function = analyzer.definition(root["function"], source_file)
        if root_function is None:
            continue
        root_route = unique_call_route(analyzer, source_file, init, root_function.method) or []
        root_index = -1
        if root_route:
            top_call = root_route[0]
            root_index = next((index for index, item in enumerate(sequence)
                              if item["line"] == top_call["line"] and item["method"] == top_call["method"]), -1)
        if 0 <= root_index < assignment_index:
            valid_roots.append(root)
    if len(valid_roots) != 1:
        return None, "root-creation-order-not-unique"
    clone_call_index = next((index for index, item in enumerate(sequence) if item["method"] == enclosing.method), -1)
    if clone_call_index >= 0 and assignment_index >= clone_call_index:
        return None, "clone-called-before-template-assignment"
    lifecycle = "init-call-after-assignment" if clone_call_index >= 0 else "external-method-after-constructor-return"
    return {
        "owner": owner, "constructor": constructor, "rootCreation": valid_roots[0],
        "assignmentFunction": assignment.function, "assignmentLine": assignment.line,
        "assignmentExpression": assignment.expression, "cloneFunction": enclosing.qname,
        "cloneLine": clone["line"], "lifecycleOrdering": lifecycle,
        "assignmentCallRoute": assignment_route,
    }, "resolved"


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    root = Path(args.workspace).resolve()
    global analyzer_module
    analyzer_module = load_caller_module(root)
    authority_path = root / "unity_game" / "Generated" / "CocosUi" / "AuthoritativeMapping" / "cocos_ui_authoritative_mapping_manifest.json"
    caller_path = root / "unity_game" / "Generated" / "CocosUi" / "CallerBinding" / "cocos_ui_clone_addchild_caller_manifest.json"
    dynamic_path = root / "unity_game" / "Generated" / "CocosUi" / "DynamicCompatibility" / "cocos_ui_dynamic_reference_manifest.json"
    authority = json.loads(authority_path.read_text(encoding="utf-8-sig"))
    caller = json.loads(caller_path.read_text(encoding="utf-8-sig"))
    dynamic = json.loads(dynamic_path.read_text(encoding="utf-8-sig"))
    analyzer = analyzer_module.Analyzer(root, authority)
    for source_file, text in analyzer.texts.items():
        for match in CREATE_UI_RE.finditer(text):
            analyzer.literal_csbs[source_file].add(analyzer_module.normalize_csb(match.group(2)))

    classification = {record["id"]: record["classification"] for record in dynamic["records"]}
    unresolved = [item for item in caller["cloneChains"] if item["proofStatus"] == "unresolved-template"]
    results = []
    runtime_cases: dict[tuple[str, str], dict[str, Any]] = {}
    for clone in unresolved:
        receiver = clone["receiverExpression"].strip()
        item = {
            "cloneRecordId": clone["cloneRecordId"], "sourceFile": clone["sourceFile"], "line": clone["line"],
            "function": clone["function"], "receiverExpression": receiver,
            "classification": classification.get(clone["cloneRecordId"], ""),
            "proofStatus": "frozen", "reason": "receiver-is-not-simple-instance-field",
            "templatePaths": [], "initializationOrder": None, "pairedAddChild": clone["pairedAddChild"],
        }
        if item["classification"] in ("business_data_clone", "business_data_driven"):
            item["reason"] = "business-data-dependent"
            results.append(item)
            continue
        if not re.fullmatch(r"self\.[A-Za-z_]\w*", receiver):
            results.append(item)
            continue
        enclosing = analyzer.function_at(clone["sourceFile"], clone["line"])
        function_name = enclosing.qname if enclosing else clone["function"]["name"]
        proofs = analyzer.resolve(clone["sourceFile"], function_name, receiver)
        if len(proofs) != 1:
            item["reason"] = "template-path-not-unique" if proofs else "template-path-unresolved"
            results.append(item)
            continue
        order, reason = order_proof(analyzer, clone, proofs[0], receiver)
        if order is None:
            item["reason"] = reason
            results.append(item)
            continue
        proof = proofs[0]
        item["proofStatus"] = "source-proven-initialization-order"
        item["reason"] = "resolved"
        item["templatePaths"] = [{"csbPath": proof.csb_path, "nodePath": proof.node_path, "evidence": proof.evidence}]
        item["initializationOrder"] = order
        supports_add = bool(clone["pairedAddChild"] and clone["pairedAddChild"][0]["proofStatus"] == "source-proven-runtime-container")
        parent_identity = clone["pairedAddChild"][0]["runtimeContainerType"] if supports_add else ""
        key = proof.key
        case = runtime_cases.setdefault(key, {
            "csbPath": proof.csb_path, "templatePath": proof.node_path, "cloneRecordIds": [],
            "sourceFiles": [], "supportsAddChild": False, "parentIdentity": "", "orderProofs": [],
        })
        case["cloneRecordIds"].append(clone["cloneRecordId"])
        case["sourceFiles"].append(clone["sourceFile"])
        case["orderProofs"].append(order)
        if supports_add:
            case["supportsAddChild"] = True
            case["parentIdentity"] = parent_identity
        results.append(item)

    proven = [item for item in results if item["proofStatus"] == "source-proven-initialization-order"]
    reason_counts = Counter(item["reason"] for item in results if item["proofStatus"] == "frozen")
    add_cases = [item for item in runtime_cases.values() if item["supportsAddChild"]]
    errors = []
    if len(unresolved) != 56:
        errors.append(f"Expected 56 previously unresolved clone records, got {len(unresolved)}")
    if not proven:
        errors.append("No initialization-order clone template was proven")
    if not add_cases:
        errors.append("No new source-paired addChild case was proven")
    report = {
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(), "success": not errors,
        "scope": "Constructor and initialization-order proof for simple instance fields only; no Lua execution, business data, protocols, server, save, map switching, or steam_game access.",
        "previouslyUnresolvedCloneRecords": len(unresolved), "sourceProvenInitializationOrderCalls": len(proven),
        "uniqueRuntimeTemplates": len(runtime_cases), "sourcePairedAddChildTemplates": len(add_cases),
        "sourceViews": len({item["csbPath"] for item in runtime_cases.values()}),
        "remainingFrozenCloneRecords": len(unresolved) - len(proven), "frozenReasonCounts": dict(sorted(reason_counts.items())),
        "errors": errors,
        "limitations": [
            "Only a unique literal source path and a unique constructor/Init/assignment order are accepted.",
            "Generic pools with partially unresolved callers, array-selected templates, runtime graphics and business data remain frozen.",
        ],
    }
    output = root / "unity_game" / "Generated" / "CocosUi" / "InitializationOrder"
    output.mkdir(parents=True, exist_ok=True)
    manifest_path = output / "cocos_ui_clone_initialization_order_manifest.json"
    report_path = output / "cocos_ui_clone_initialization_order_report.json"
    manifest = {"schemaVersion": 1, "summary": report, "cloneCalls": results,
                "runtimeCases": sorted(runtime_cases.values(), key=lambda item: (item["csbPath"].lower(), item["templatePath"]))}
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    report["evidence"] = {
        "manifestPath": posix(manifest_path.relative_to(root)), "manifestSha256": sha256(manifest_path),
        "callerManifestSha256": sha256(caller_path), "authoritativeManifestSha256": sha256(authority_path),
    }
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 2 if args.strict and errors else 0


if __name__ == "__main__":
    raise SystemExit(main())
