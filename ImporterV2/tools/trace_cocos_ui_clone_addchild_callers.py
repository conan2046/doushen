#!/usr/bin/env python3
"""Trace source-proven Lua clone/addChild chains through explicit callers.

The analysis is deliberately conservative. It follows literal CSLoader roots,
literal getChildByName/getChildByTag paths, aliases, field assignments, formal
parameters and exact colon-call arguments. Runtime data, inferred types,
business collections and name-based guesses remain unresolved.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter, defaultdict
from dataclasses import dataclass, field
from datetime import datetime, timezone
from pathlib import Path
from typing import Any


FUNCTION_RE = re.compile(r"^\s*function\s+([A-Za-z_]\w*(?:[.:][A-Za-z_]\w*)*)\s*\(([^)]*)\)")
ASSIGN_RE = re.compile(r"^\s*(?:local\s+)?([A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*)\s*=\s*(.+?)\s*;?\s*$")
CALL_RE = re.compile(r"([A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*)\s*:\s*([A-Za-z_]\w*)\s*\(")
CSB_RE = re.compile(r"CSLoader\s*:\s*createNode\s*\(\s*(['\"])([^'\"]+?\.csb)\1\s*\)")
CHILD_RE = re.compile(r":\s*getChildByName\s*\(\s*(['\"])([^'\"]+)\1\s*\)|:\s*getChildByTag\s*\(\s*(-?\d+)\s*\)")
IDENT_RE = re.compile(r"^[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*$")
RUNTIME_CONTAINER_RE = re.compile(r"\bcc(?:ui)?\.(TableViewCell|Node|Layer|Layout)\s*:\s*(?:new|create)\s*\(")


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def posix(value: Path | str) -> str:
    return str(value).replace("\\", "/")


def normalize_csb(value: str) -> str:
    value = value.replace("\\", "/")
    marker = value.lower().find("csd/")
    return value[marker:] if marker >= 0 else value


def strip_comment(value: str) -> str:
    quote = ""
    index = 0
    while index < len(value):
        char = value[index]
        if quote:
            if char == quote and (index == 0 or value[index - 1] != "\\"):
                quote = ""
        elif char in "'\"":
            quote = char
        elif value[index:index + 2] == "--":
            return value[:index].rstrip()
        index += 1
    return value.strip()


def split_args(value: str) -> list[str]:
    result: list[str] = []
    start = 0
    depth = 0
    quote = ""
    for index, char in enumerate(value):
        if quote:
            if char == quote and (index == 0 or value[index - 1] != "\\"):
                quote = ""
            continue
        if char in "'\"":
            quote = char
        elif char in "([{":
            depth += 1
        elif char in ")]}":
            depth = max(0, depth - 1)
        elif char == "," and depth == 0:
            result.append(value[start:index].strip())
            start = index + 1
    result.append(value[start:].strip())
    return result


def balanced_argument_text(text: str, open_index: int) -> str | None:
    depth = 0
    quote = ""
    for index in range(open_index, len(text)):
        char = text[index]
        if quote:
            if char == quote and (index == 0 or text[index - 1] != "\\"):
                quote = ""
            continue
        if char in "'\"":
            quote = char
        elif char == "(":
            depth += 1
        elif char == ")":
            depth -= 1
            if depth == 0:
                return text[open_index + 1:index]
    return None


def canonical_function(name: str) -> tuple[str, str, str]:
    separator = max(name.rfind(":"), name.rfind("."))
    if separator < 0:
        return name, "", name
    owner, method = name[:separator], name[separator + 1:]
    return f"{owner}:{method}", owner, method


@dataclass
class LuaFunction:
    qname: str
    owner: str
    method: str
    parameters: list[str]
    source_file: str
    start_line: int
    end_line: int = 0


@dataclass
class Assignment:
    target: str
    expression: str
    source_file: str
    line: int
    function: str


@dataclass
class CallSite:
    callee: str
    source_file: str
    line: int
    function: str
    receiver: str
    arguments: list[str]
    text: str


@dataclass
class PathProof:
    csb_path: str
    node_path: str
    evidence: list[dict[str, Any]] = field(default_factory=list)

    @property
    def key(self) -> tuple[str, str]:
        return self.csb_path, self.node_path


class Analyzer:
    def __init__(self, root: Path, authority: dict[str, Any]):
        self.root = root
        self.lua_root = root / "client" / "ProjectX" / "src"
        self.texts: dict[str, str] = {}
        self.lines: dict[str, list[str]] = {}
        self.functions: dict[str, list[LuaFunction]] = defaultdict(list)
        self.functions_by_file: dict[str, list[LuaFunction]] = defaultdict(list)
        self.assignments: dict[tuple[str, str], list[Assignment]] = defaultdict(list)
        self.calls: dict[str, list[CallSite]] = defaultdict(list)
        self.literal_csbs: dict[str, set[str]] = defaultdict(set)
        self.nodes_by_path: dict[tuple[str, str], dict[str, Any]] = {}
        self.children_by_parent: dict[tuple[str, str], list[dict[str, Any]]] = defaultdict(list)
        self.roots: dict[str, str] = {}
        for node in authority["nodes"]:
            csb, path = node["csbPath"], node["path"]
            self.nodes_by_path[(csb, path)] = node
            parent = path.rsplit("/", 1)[0] if "/" in path else ""
            self.children_by_parent[(csb, parent)].append(node)
        for csb, path in self.nodes_by_path:
            if csb not in self.roots or path.count("/") < self.roots[csb].count("/"):
                self.roots[csb] = path
        self._parse_sources()

    def _relative(self, path: Path) -> str:
        return posix(path.relative_to(self.root))

    def _parse_sources(self) -> None:
        for path in sorted(self.lua_root.rglob("*.lua")):
            source_file = self._relative(path)
            text = path.read_text(encoding="utf-8-sig", errors="replace")
            lines = text.splitlines()
            self.texts[source_file] = text
            self.lines[source_file] = lines
            starts: list[LuaFunction] = []
            for line_no, line in enumerate(lines, 1):
                match = FUNCTION_RE.match(strip_comment(line))
                if not match:
                    continue
                qname, owner, method = canonical_function(match.group(1))
                parameters = [item.strip() for item in split_args(match.group(2)) if item.strip()]
                starts.append(LuaFunction(qname, owner, method, parameters, source_file, line_no))
            for index, item in enumerate(starts):
                item.end_line = starts[index + 1].start_line - 1 if index + 1 < len(starts) else len(lines)
                self.functions[item.qname].append(item)
                self.functions_by_file[source_file].append(item)
            for match in CSB_RE.finditer(text):
                self.literal_csbs[source_file].add(normalize_csb(match.group(2)))
            for line_no, line in enumerate(lines, 1):
                clean = strip_comment(line)
                function = self.function_at(source_file, line_no)
                assignment = ASSIGN_RE.match(clean)
                if assignment:
                    item = Assignment(assignment.group(1), assignment.group(2).strip(), source_file, line_no, function.qname if function else "")
                    self.assignments[(source_file, item.target)].append(item)
                if clean.lstrip().startswith("function "):
                    continue
                for call_match in CALL_RE.finditer(clean):
                    args_text = balanced_argument_text(clean, call_match.end() - 1)
                    if args_text is None:
                        continue
                    receiver, method = call_match.group(1), call_match.group(2)
                    caller_name = function.qname if function else ""
                    callee = ""
                    if receiver == "self" and function and function.owner:
                        callee = f"{function.owner}:{method}"
                    elif receiver == "o" and function and function.method.lower() == "new" and function.owner:
                        callee = f"{function.owner}:{method}"
                    else:
                        callee = f"{receiver}:{method}"
                    # Keep pending calls even when the callee's file sorts later.
                    # Resolution happens only against an exact parsed definition,
                    # after every Lua file has been indexed.
                    self.calls[callee].append(CallSite(callee, source_file, line_no, caller_name, receiver, split_args(args_text), clean))

    def function_at(self, source_file: str, line: int) -> LuaFunction | None:
        candidates = [item for item in self.functions_by_file[source_file] if item.start_line <= line <= item.end_line]
        return max(candidates, key=lambda item: item.start_line, default=None)

    def definition(self, qname: str, source_file: str | None = None) -> LuaFunction | None:
        items = self.functions.get(qname, [])
        if source_file:
            items = [item for item in items if item.source_file == source_file]
        return items[0] if len(items) == 1 else None

    def _dedupe(self, proofs: list[PathProof]) -> list[PathProof]:
        merged: dict[tuple[str, str], PathProof] = {}
        for proof in proofs:
            if proof.key not in merged:
                merged[proof.key] = proof
            else:
                known = {(item.get("kind"), item.get("sourceFile"), item.get("line"), item.get("expression")) for item in merged[proof.key].evidence}
                merged[proof.key].evidence.extend(item for item in proof.evidence if (item.get("kind"), item.get("sourceFile"), item.get("line"), item.get("expression")) not in known)
        return sorted(merged.values(), key=lambda item: item.key)

    def _append_child(self, proofs: list[PathProof], name: str | None, tag: int | None, evidence: dict[str, Any]) -> list[PathProof]:
        result: list[PathProof] = []
        for proof in proofs:
            children = self.children_by_parent.get((proof.csb_path, proof.node_path), [])
            matches = [node for node in children if (name is not None and node.get("name") == name) or (tag is not None and node.get("tag") == tag)]
            for node in matches:
                result.append(PathProof(proof.csb_path, node["path"], proof.evidence + [evidence]))
        return self._dedupe(result)

    def resolve(self, source_file: str, function_name: str, expression: str, depth: int = 0, visited: set[tuple[str, str, str]] | None = None) -> list[PathProof]:
        # Deep but finite delegate chains commonly pass a template through
        # New -> Init -> field -> several literal child aliases.
        if depth > 32:
            return []
        expression = strip_comment(expression).strip().rstrip(";")
        expression = re.sub(r"\s+", " ", expression)
        if not expression or expression in ("nil", "true", "false"):
            return []
        visited = set() if visited is None else set(visited)
        visit_key = (source_file, function_name, expression)
        if visit_key in visited:
            return []
        visited.add(visit_key)
        roots: list[PathProof] = []
        for match in CSB_RE.finditer(expression):
            csb = normalize_csb(match.group(2))
            if csb in self.roots:
                roots.append(PathProof(csb, self.roots[csb], [{"kind": "literal-csb-root", "sourceFile": source_file, "expression": match.group(0)}]))
        if roots:
            return self._dedupe(roots)

        child_calls = list(CHILD_RE.finditer(expression))
        if child_calls:
            base = expression[:child_calls[0].start()].strip()
            proofs = self.resolve(source_file, function_name, base, depth + 1, visited)
            for child in child_calls:
                name = child.group(2) if child.group(2) is not None else None
                tag = int(child.group(3)) if child.group(3) is not None else None
                proofs = self._append_child(proofs, name, tag, {
                    "kind": "literal-child-name" if name is not None else "literal-child-tag",
                    "sourceFile": source_file, "expression": child.group(0), "name": name, "tag": tag,
                })
            return proofs

        if not IDENT_RE.fullmatch(expression):
            return []
        function = self.definition(function_name, source_file)
        if function and expression in function.parameters:
            index = function.parameters.index(expression)
            results: list[PathProof] = []
            for call in self.calls.get(function.qname, []):
                if index >= len(call.arguments):
                    continue
                actual = call.arguments[index]
                resolved = self.resolve(call.source_file, call.function, actual, depth + 1, visited)
                evidence = {"kind": "explicit-caller-argument", "sourceFile": call.source_file, "line": call.line,
                            "callee": function.qname, "parameter": expression, "argument": actual}
                for proof in resolved:
                    results.append(PathProof(proof.csb_path, proof.node_path, proof.evidence + [evidence]))
            return self._dedupe(results)

        assignments = self.assignments.get((source_file, expression), [])
        if expression.startswith("self.") and function and function.owner:
            assignments = [item for item in assignments if not item.function or self.definition(item.function, source_file) and self.definition(item.function, source_file).owner == function.owner]
        elif function:
            assignments = [item for item in assignments if item.function == function.qname]
        results = []
        for assignment in assignments:
            if assignment.expression.strip().startswith("nil"):
                continue
            resolved = self.resolve(source_file, assignment.function, assignment.expression, depth + 1, visited)
            evidence = {"kind": "literal-assignment", "sourceFile": source_file, "line": assignment.line,
                        "target": expression, "expression": assignment.expression}
            for proof in resolved:
                results.append(PathProof(proof.csb_path, proof.node_path, proof.evidence + [evidence]))
        if results:
            return self._dedupe(results)

        if expression == "self.m_pUILayer":
            for csb in sorted(self.literal_csbs.get(source_file, set())):
                if csb in self.roots:
                    results.append(PathProof(csb, self.roots[csb], [{"kind": "file-literal-csb-root", "sourceFile": source_file, "csbPath": csb}]))
        return self._dedupe(results)

    def runtime_container_type(self, source_file: str, function_name: str, expression: str) -> str:
        seen: set[str] = set()
        queue = [expression.strip()]
        while queue and len(seen) < 32:
            current = queue.pop(0)
            if current in seen:
                continue
            seen.add(current)
            match = RUNTIME_CONTAINER_RE.search(current)
            if match:
                return "cc." + match.group(1)
            for assignment in self.assignments.get((source_file, current), []):
                if assignment.function == function_name and not assignment.expression.strip().startswith("nil"):
                    queue.append(assignment.expression.strip())
        return ""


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
    analyzer = Analyzer(root, authority)

    clone_targets = [record for record in source["records"] if record["activeCode"] and record["kind"] == "clone"
                     and record["proofStatus"] in ("bounded-source-candidates", "unresolved-static")]
    add_targets = [record for record in source["records"] if record["activeCode"] and record["kind"] == "addChild"
                   and record["proofStatus"] in ("bounded-source-candidates", "unresolved-static")]
    add_by_location = {(record["sourceFile"], record["line"]): record for record in add_targets}
    results: list[dict[str, Any]] = []
    runtime_cases: dict[tuple[str, str, str, str], dict[str, Any]] = {}

    for record in clone_targets:
        source_file = record["sourceFile"]
        enclosing = analyzer.function_at(source_file, record["line"])
        # The lexical baseline intentionally reports the nearest named Lua
        # function, including nested callbacks. For dataflow and attachment
        # range checks, use the enclosing parsed class method when available.
        function_name = enclosing.qname if enclosing else record["function"]["name"]
        receiver = record.get("receiverExpression", "").strip()
        proofs = analyzer.resolve(source_file, function_name, receiver)
        line_text = analyzer.lines[source_file][record["line"] - 1] if record["line"] <= len(analyzer.lines[source_file]) else ""
        clone_var = ""
        clone_match = re.search(r"(?:local\s+)?([A-Za-z_]\w*)\s*=\s*" + re.escape(receiver) + r"\s*:\s*clone\s*\(", strip_comment(line_text)) if receiver else None
        if clone_match:
            clone_var = clone_match.group(1)
        paired: list[dict[str, Any]] = []
        function = analyzer.definition(function_name, source_file)
        if clone_var and function:
            for line_no in range(record["line"] + 1, function.end_line + 1):
                text = strip_comment(analyzer.lines[source_file][line_no - 1])
                pair_match = re.search(r"([A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*)\s*:\s*addChild\s*\(\s*" + re.escape(clone_var) + r"(?:\s*[,)] )?", text + " ")
                if not pair_match:
                    pair_match = re.search(r"([A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*)\s*:\s*addChild\s*\(\s*" + re.escape(clone_var) + r"\s*(?:,|\))", text)
                if not pair_match:
                    continue
                parent_expr = pair_match.group(1)
                parent_paths = analyzer.resolve(source_file, function_name, parent_expr)
                runtime_type = analyzer.runtime_container_type(source_file, function_name, parent_expr)
                add_record = add_by_location.get((source_file, line_no))
                paired.append({
                    "addChildRecordId": add_record["id"] if add_record else "", "line": line_no,
                    "parentExpression": parent_expr, "runtimeContainerType": runtime_type,
                    "parentPaths": [{"csbPath": proof.csb_path, "nodePath": proof.node_path, "evidence": proof.evidence} for proof in parent_paths],
                    "proofStatus": "source-proven-runtime-container" if runtime_type else ("source-proven-original-parent" if parent_paths else "unresolved-parent"),
                })
                break
        cross_file = any(any(item.get("kind") == "explicit-caller-argument" and item.get("sourceFile") != source_file for item in proof.evidence) for proof in proofs)
        caller_family = len(proofs) > 1 and all(any(item.get("kind") == "explicit-caller-argument" for item in proof.evidence) for proof in proofs)
        proof_status = ("source-proven-template" if len(proofs) == 1 else
                        "source-proven-caller-family" if caller_family else
                        "ambiguous-source-templates" if len(proofs) > 1 else "unresolved-template")
        item = {
            "cloneRecordId": record["id"], "sourceFile": source_file, "line": record["line"],
            "function": record["function"], "analysisFunction": function_name, "receiverExpression": receiver,
            "proofStatus": proof_status, "crossFileCallerBound": cross_file,
            "templatePaths": [{"csbPath": proof.csb_path, "nodePath": proof.node_path, "evidence": proof.evidence} for proof in proofs],
            "pairedAddChild": paired,
        }
        results.append(item)
        if proof_status in ("source-proven-template", "source-proven-caller-family"):
            for proof in proofs:
                if paired and paired[0]["proofStatus"] != "unresolved-parent":
                    attachment_kind = "runtime-container" if paired[0]["runtimeContainerType"] else "original-parent"
                    parent_identity = paired[0]["runtimeContainerType"] or paired[0]["parentPaths"][0]["nodePath"]
                    key = (proof.csb_path, proof.node_path, attachment_kind, parent_identity)
                    runtime_cases[key] = {
                        "csbPath": proof.csb_path, "templatePath": proof.node_path,
                        "attachmentKind": attachment_kind, "parentIdentity": parent_identity,
                        "sourceFile": source_file, "cloneLine": record["line"], "addChildLine": paired[0]["line"],
                        "cloneRecordId": record["id"], "addChildRecordId": paired[0]["addChildRecordId"],
                        "crossFileCallerBound": cross_file,
                    }

    proof_counts = Counter(item["proofStatus"] for item in results)
    paired_counts = Counter(pair["proofStatus"] for item in results for pair in item["pairedAddChild"])
    proven = [item for item in results if item["proofStatus"] in ("source-proven-template", "source-proven-caller-family")]
    cross_file = [item for item in proven if item["crossFileCallerBound"]]
    errors: list[str] = []
    if len(clone_targets) != 77:
        errors.append(f"Expected 77 active unproven clone records, got {len(clone_targets)}")
    if len(add_targets) != 447:
        errors.append(f"Expected 447 active unproven addChild records, got {len(add_targets)}")
    if not proven:
        errors.append("No clone template was source-proven")
    if not cross_file:
        errors.append("No cross-file caller-bound clone template was source-proven")
    if not runtime_cases:
        errors.append("No source-proven clone/addChild runtime case was produced")
    report = {
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(), "success": not errors,
        "scope": "Explicit caller arguments and literal Cocos node paths only; no Lua execution, business data, protocols, server, save, map switching, or steam_game access.",
        "activeUnprovenCloneRecords": len(clone_targets), "activeUnprovenAddChildRecords": len(add_targets),
        "sourceProvenCloneCalls": len(proven),
        "sourceProvenTemplateVariants": sum(len(item["templatePaths"]) for item in proven),
        "crossFileCallerBoundTemplates": len(cross_file),
        "uniqueRuntimeCases": len(runtime_cases), "cloneProofStatusCounts": dict(sorted(proof_counts.items())),
        "pairedAddChildStatusCounts": dict(sorted(paired_counts.items())), "errors": errors,
        "limitations": [
            "Only exact colon-call bindings, literal CSB roots, literal child names/tags and assignment aliases are followed.",
            "Runtime collections, data-selected templates, imported constants, ambiguous paths and runtime graphics remain frozen.",
        ],
    }
    output = root / "unity_game" / "Generated" / "CocosUi" / "CallerBinding"
    output.mkdir(parents=True, exist_ok=True)
    manifest_path = output / "cocos_ui_clone_addchild_caller_manifest.json"
    report_path = output / "cocos_ui_clone_addchild_caller_report.json"
    manifest = {"schemaVersion": 1, "summary": report, "cloneChains": results,
                "runtimeCases": sorted(runtime_cases.values(), key=lambda item: (item["csbPath"].lower(), item["templatePath"], item["attachmentKind"], item["parentIdentity"]))}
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
