#!/usr/bin/env python3
"""Build the authoritative Cocos CSB/Lua/C++ to Unity UI mapping.

The tool is deliberately static and read-only with respect to Cocos sources.  It
does not execute Lua, infer business state, or inspect steam_game.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import re
from collections import Counter, defaultdict
from datetime import datetime, timezone
from pathlib import Path
from typing import Any, Iterable


CSB_LITERAL_RE = re.compile(
    r"(?:cc\.)?CSLoader\s*:\s*(createNode|createTimeline)\s*\(\s*(['\"])([^'\"]+?\.csb)\2",
    re.IGNORECASE,
)
CHILD_LITERAL_RE = re.compile(r"getChildByName\s*\(\s*(['\"])([^'\"]+)\1\s*\)")
DYNAMIC_CSB_RE = re.compile(r"(?:cc\.)?CSLoader\s*:\s*(createNode|createTimeline)\s*\((?!\s*['\"])")
DYNAMIC_CHILD_RE = re.compile(r"getChildByName\s*\((?!\s*['\"])")
CLONE_RE = re.compile(r"(?<![-\w])clone\s*\(")
ADD_CHILD_RE = re.compile(r"(?<![-\w])addChild\s*\(")
IMAGE_LITERAL_RE = re.compile(r"(['\"])([^'\"]+\.(?:png|jpg|jpeg|plist|ttf|fnt|ani|ExportJson))\1", re.IGNORECASE)


def sha256(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            h.update(block)
    return h.hexdigest().upper()


def read_json(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8-sig"))


def write_json(path: Path, value: Any, *, compact: bool = False) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    text = json.dumps(
        value,
        ensure_ascii=False,
        indent=None if compact else 2,
        separators=(",", ":") if compact else None,
    )
    path.write_text(text + "\n", encoding="utf-8", newline="\n")


def posix(path: str) -> str:
    return path.replace("\\", "/")


def normalize_csb(path: str) -> str:
    value = posix(path).strip()
    while value.startswith("./"):
        value = value[2:]
    marker = "/res/"
    lower = value.lower()
    if marker in lower:
        value = value[lower.rfind(marker) + len(marker) :]
    return value


def normalize_texture(path: str) -> str:
    value = posix(path).strip()
    lower = value.lower()
    marker = "/res/"
    if marker in lower:
        value = value[lower.rfind(marker) + len(marker) :]
    while value.startswith("./"):
        value = value[2:]
    return value


def prefab_name(csb: str) -> str:
    return normalize_csb(csb)[:-4].replace("/", "_") + ".prefab"


def meta_guid(asset_path: Path) -> str:
    meta = Path(str(asset_path) + ".meta")
    if not meta.is_file():
        return ""
    match = re.search(r"(?m)^guid:\s*([0-9a-fA-F]+)\s*$", meta.read_text(encoding="utf-8-sig", errors="replace"))
    return match.group(1) if match else ""


def build_guid_path_index(assets_root: Path, project: Path) -> dict[str, str]:
    result: dict[str, str] = {}
    for meta in assets_root.rglob("*.meta"):
        match = re.search(r"(?m)^guid:\s*([0-9a-fA-F]+)\s*$", meta.read_text(encoding="utf-8-sig", errors="replace"))
        if not match:
            continue
        asset = Path(str(meta)[:-5])
        result[match.group(1)] = posix(str(asset.relative_to(project)))
    return result


def prefab_serialized_node_assets(prefab: Path, guid_paths: dict[str, str]) -> dict[str, list[dict[str, str]]]:
    """Return all serialized Unity asset GUIDs on each original Cocos node.

    Unity YAML keeps a GameObject's components by fileID. CocosNodeMetadata owns
    the original path, so this joins metadata and every asset reference without
    relying on hierarchy order or generated helper names.
    """
    if not prefab.is_file():
        return {}
    text = prefab.read_text(encoding="utf-8-sig", errors="replace")
    docs: dict[str, tuple[str, str]] = {}
    for match in re.finditer(r"(?m)^--- !u!(\d+) &(\d+)\r?\n", text):
        start = match.end()
        next_match = re.search(r"(?m)^--- !u!\d+ &\d+\r?$", text[start:])
        end = start + next_match.start() if next_match else len(text)
        docs[match.group(2)] = (match.group(1), text[start:end])
    result: dict[str, list[dict[str, str]]] = {}
    for _, (class_id, body) in docs.items():
        if class_id != "1":
            continue
        component_ids = re.findall(r"- component: \{fileID: (\d+)\}", body)
        node_path = ""
        refs: dict[tuple[str, str], dict[str, str]] = {}
        for component_id in component_ids:
            component = docs.get(component_id)
            if not component:
                continue
            component_body = component[1]
            path_match = re.search(r"(?m)^  path:\s*(.+?)\s*$", component_body)
            class_match = re.search(r"(?m)^  className:\s*(.+?)\s*$", component_body)
            if path_match and class_match:
                node_path = path_match.group(1).strip()
            for label, guid in re.findall(r"(?m)^\s*(m_[A-Za-z0-9_]+): \{fileID: [^,}]+, guid: ([0-9a-fA-F]+), type: \d+\}\s*$", component_body):
                refs[(label, guid)] = {"property": label, "guid": guid, "assetPath": guid_paths.get(guid, "")}
        if node_path:
            result[node_path] = sorted(refs.values(), key=lambda x: (x["property"], x["guid"]))
    return result


def walk_nodes(node: dict[str, Any]) -> Iterable[dict[str, Any]]:
    yield node
    for child in node.get("children") or []:
        yield from walk_nodes(child)


def rect_key(texture: str, renderer: dict[str, Any]) -> str:
    frame = renderer.get("spriteFrame") or {}
    rect = frame.get("rect") or {}
    rotated = 1 if frame.get("rotated") else 0
    values = [rect.get(k, 0) for k in ("x", "y", "w", "h")]
    values = [int(v) if isinstance(v, (int, float)) and float(v).is_integer() else v for v in values]
    return f"{texture}|{values[0]}|{values[1]}|{values[2]}|{values[3]}|{rotated}"


def border_key(insets: dict[str, Any] | None) -> str:
    if not insets:
        return ""
    x, y, w, h = (insets.get(k, 0) for k in ("x", "y", "w", "h"))
    left, bottom = x, y
    right = max(0, (insets.get("sourceW", 0) or 0) - x - w) if insets.get("sourceW") else x
    top = max(0, (insets.get("sourceH", 0) or 0) - y - h) if insets.get("sourceH") else y
    vals = [left, bottom, right, top]
    vals = [int(v) if isinstance(v, (int, float)) and float(v).is_integer() else v for v in vals]
    return "|".join(str(v) for v in vals)


def source_line(text: str, offset: int) -> int:
    return text.count("\n", 0, offset) + 1


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    root = Path(args.workspace).resolve()
    unity_game = root / "unity_game"
    project = unity_game / "game" / "kapai"
    client = root / "client" / "ProjectX"
    dumps_dir = unity_game / "Generated" / "CocosUi" / "Dumps"
    prefabs_dir = project / "Assets" / "ProjectX" / "GeneratedPrefabs" / "CocosUi"
    sprite_index_path = project / "Assets" / "ProjectX" / "CocosAssets" / "cocos_sprite_index.json"
    output_dir = unity_game / "Generated" / "CocosUi" / "AuthoritativeMapping"

    required = [dumps_dir, prefabs_dir, sprite_index_path, client / "src", client / "res"]
    missing_required = [str(p) for p in required if not p.exists()]
    if missing_required:
        raise SystemExit("Missing required paths: " + ", ".join(missing_required))

    sprite_index = read_json(sprite_index_path)
    guid_paths = build_guid_path_index(project / "Assets" / "ProjectX", project)
    path_guids = {path: guid for guid, path in guid_paths.items()}
    frame_lookup = {entry["key"]: entry for entry in sprite_index.get("sprites", [])}
    direct_lookup = {entry["texture"]: entry for entry in sprite_index.get("directTextures", [])}
    scale9_lookup: dict[tuple[str, str], list[dict[str, Any]]] = defaultdict(list)
    for entry in sprite_index.get("scale9Sprites", []):
        scale9_lookup[(entry.get("texture", ""), entry.get("borderKey", ""))].append(entry)

    asset_guid: dict[str, str] = {}
    for collection in (sprite_index.get("sprites", []), sprite_index.get("directTextures", []), sprite_index.get("scale9Sprites", [])):
        for entry in collection:
            path = entry.get("assetPath", "")
            if path and path not in asset_guid:
                asset_guid[path] = meta_guid(project / Path(path))

    manifest_prefabs: list[dict[str, Any]] = []
    all_nodes: list[dict[str, Any]] = []
    all_resource_refs: list[dict[str, Any]] = []
    csb_names: dict[str, set[str]] = {}
    errors: list[str] = []
    warnings: list[str] = []

    dump_files = sorted(dumps_dir.glob("*.json"), key=lambda p: p.name.lower())
    for dump_path in dump_files:
        dump = read_json(dump_path)
        csb = normalize_csb(dump.get("source", ""))
        prefab_rel = f"Assets/ProjectX/GeneratedPrefabs/CocosUi/{prefab_name(csb)}"
        prefab_path = project / Path(prefab_rel)
        if not csb:
            errors.append(f"Dump has no source: {dump_path.name}")
            continue
        if not prefab_path.is_file():
            errors.append(f"Missing Prefab for {csb}: {prefab_rel}")

        nodes = list(walk_nodes(dump["root"]))
        path_set = {node.get("path", "") for node in nodes}
        if len(path_set) != len(nodes):
            errors.append(f"Duplicate node paths in {csb}")
        csb_names[csb] = {node.get("name", "") for node in nodes}

        prefab_entry = {
            "csbPath": csb,
            "dumpPath": posix(str(dump_path.relative_to(root))),
            "dumpSha256": sha256(dump_path),
            "prefabPath": prefab_rel,
            "prefabGuid": meta_guid(prefab_path),
            "prefabSha256": sha256(prefab_path) if prefab_path.is_file() else "",
            "nodeCount": len(nodes),
            "resourceReferenceCount": 0,
        }
        serialized_node_assets = prefab_serialized_node_assets(prefab_path, guid_paths)

        for node in nodes:
            node_entry = {
                "csbPath": csb,
                "path": node.get("path", ""),
                "name": node.get("name", ""),
                "className": node.get("className", ""),
                "tag": node.get("tag", 0),
                "localZOrder": node.get("localZOrder", 0),
                "serializedUnityAssets": serialized_node_assets.get(node.get("path", ""), []),
            }
            all_nodes.append(node_entry)

            resources = node.get("resources") or {}
            slots = [
                ("renderer", resources.get("renderer"), resources.get("capInsets") if resources.get("scale9Enabled") else None),
                ("normal", resources.get("normal"), resources.get("normalCapInsets")),
                ("pressed", resources.get("pressed"), resources.get("pressedCapInsets")),
                ("disabled", resources.get("disabled"), resources.get("disabledCapInsets")),
            ]
            seen_slots: set[tuple[str, str, str]] = set()
            for slot, renderer, insets in slots:
                if not isinstance(renderer, dict):
                    continue
                texture = normalize_texture(renderer.get("texture") or (renderer.get("spriteFrame") or {}).get("texture", ""))
                if not texture:
                    continue
                key = rect_key(texture, renderer)
                assets: list[str] = []
                serialized_assets = serialized_node_assets.get(node.get("path", ""), [])
                serialized_images = sorted({a["assetPath"] for a in serialized_assets if a.get("assetPath") and a["assetPath"].lower().endswith((".png", ".jpg", ".jpeg"))})
                scale9 = bool(insets and any(float(insets.get(k, 0) or 0) != 0 for k in ("x", "y", "w", "h")))
                if serialized_images:
                    assets = serialized_images
                elif scale9:
                    # Exact Unity border selection is already serialized in the Prefab.  The
                    # source frame remains linked here and all texture scale9 variants are listed.
                    assets = sorted({e["assetPath"] for (tex, _), entries in scale9_lookup.items() if tex == texture for e in entries})
                if not assets and key in frame_lookup:
                    assets = [frame_lookup[key]["assetPath"]]
                if not assets and texture in direct_lookup:
                    assets = [direct_lookup[texture]["assetPath"]]
                if not assets:
                    assets = serialized_images
                signature = (slot, texture, key)
                if signature in seen_slots:
                    continue
                seen_slots.add(signature)
                ref = {
                    "csbPath": csb,
                    "nodePath": node.get("path", ""),
                    "slot": slot,
                    "sourceTexture": texture,
                    "sourceFrameKey": key,
                    "scale9Source": scale9,
                    "unityAssetPaths": assets,
                    "unityAssetGuids": [asset_guid.get(a) or path_guids.get(a, "") for a in assets],
                    "resolution": "exact" if len(assets) == 1 else ("variant-set" if assets else "source-only-unbound"),
                }
                all_resource_refs.append(ref)
                prefab_entry["resourceReferenceCount"] += 1

        manifest_prefabs.append(prefab_entry)

    csb_lookup_lower = {k.lower(): k for k in csb_names}
    csb_basename_lookup: dict[str, list[str]] = defaultdict(list)
    for csb in csb_names:
        csb_basename_lookup[Path(csb).name.lower()].append(csb)
    lua_refs: list[dict[str, Any]] = []
    lua_summary = Counter()
    for lua_path in sorted((client / "src").rglob("*.lua"), key=lambda p: posix(str(p)).lower()):
        text = lua_path.read_text(encoding="utf-8-sig", errors="replace")
        rel = posix(str(lua_path.relative_to(root)))
        file_csb: list[str] = []
        for match in CSB_LITERAL_RE.finditer(text):
            value = normalize_csb(match.group(3))
            resolved = csb_lookup_lower.get(value.lower(), "")
            resolution = "exact"
            if not resolved:
                aliases = csb_basename_lookup.get(Path(value).name.lower(), [])
                if len(aliases) == 1:
                    resolved = aliases[0]
                    resolution = "unique-basename-alias"
                else:
                    resolution = "missing-csb"
            file_csb.append(resolved or value)
            lua_refs.append({
                "sourceFile": rel,
                "line": source_line(text, match.start()),
                "kind": match.group(1),
                "literal": value,
                "resolvedCsbPath": resolved,
                "prefabPath": f"Assets/ProjectX/GeneratedPrefabs/CocosUi/{prefab_name(resolved)}" if resolved else "",
                "status": "mapped" if resolved else "missing-csb",
                "resolution": resolution,
            })
            lua_summary[f"literal{match.group(1)[0].upper()}{match.group(1)[1:]}"] += 1
            if not resolved:
                warnings.append(f"Lua literal CSB missing: {rel}:{source_line(text, match.start())} {value}")

        direct_names = set().union(*(csb_names.get(c, set()) for c in file_csb)) if file_csb else set()
        for match in CHILD_LITERAL_RE.finditer(text):
            name = match.group(2)
            status = "name-found-in-file-csb" if name in direct_names else ("no-file-csb-context" if not file_csb else "not-found-in-file-csb")
            lua_refs.append({
                "sourceFile": rel,
                "line": source_line(text, match.start()),
                "kind": "getChildByName",
                "literal": name,
                "candidateCsbPaths": sorted({c for c in file_csb if name in csb_names.get(c, set())}),
                "status": status,
            })
            lua_summary["literalGetChildByName"] += 1
        for regex, kind in ((DYNAMIC_CSB_RE, "dynamicCsb"), (DYNAMIC_CHILD_RE, "dynamicGetChildByName"), (CLONE_RE, "clone"), (ADD_CHILD_RE, "addChild")):
            count = len(regex.findall(text))
            if count:
                lua_summary[kind] += count
        image_count = len(IMAGE_LITERAL_RE.findall(text))
        if image_count:
            lua_summary["literalAssetPaths"] += image_count

    cpp_evidence_specs = [
        ("CSLoader", client / "frameworks" / "cocos2d-x" / "cocos" / "editor-support" / "cocostudio" / "ActionTimeline" / "CSLoader.cpp"),
        ("Node.getChildByName", client / "frameworks" / "cocos2d-x" / "cocos" / "2d" / "CCNode.cpp"),
        ("ScrollView.getChildByName", client / "frameworks" / "cocos2d-x" / "cocos" / "ui" / "UIScrollView.cpp"),
    ]
    cpp_evidence = []
    for semantic, path in cpp_evidence_specs:
        cpp_evidence.append({
            "semantic": semantic,
            "sourcePath": posix(str(path.relative_to(root))) if path.exists() else posix(str(path)),
            "exists": path.is_file(),
            "sha256": sha256(path) if path.is_file() else "",
        })
        if not path.is_file():
            warnings.append(f"C++ semantic evidence missing: {semantic} {path}")

    font_path = client / "res" / "STLITI.TTF"
    font_evidence = {
        "sourcePath": posix(str(font_path.relative_to(root))),
        "exists": font_path.is_file(),
        "bytes": font_path.stat().st_size if font_path.is_file() else 0,
        "sha256": sha256(font_path) if font_path.is_file() else "",
        "authorizationNote": "User identified this original client file as the legal source; commercial license documentation remains external evidence.",
    }
    if not font_path.is_file():
        errors.append("STLITI.TTF legal source is missing")

    prefab_sources = [p["csbPath"] for p in manifest_prefabs]
    duplicate_sources = sorted(k for k, v in Counter(prefab_sources).items() if v > 1)
    duplicate_prefab_names = sorted(k for k, v in Counter(p["prefabPath"] for p in manifest_prefabs).items() if v > 1)
    if duplicate_sources:
        errors.append(f"Duplicate CSB sources: {duplicate_sources}")
    if duplicate_prefab_names:
        errors.append(f"Prefab path collisions: {duplicate_prefab_names}")

    exact_resources = sum(1 for r in all_resource_refs if r["resolution"] == "exact")
    variant_resources = sum(1 for r in all_resource_refs if r["resolution"] == "variant-set")
    unresolved_resources = sum(1 for r in all_resource_refs if r["resolution"] == "source-only-unbound")
    summary = {
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "success": not errors,
        "scope": "Static authoritative mapping only; no Lua business execution and no steam_game access.",
        "counts": {
            "dumps": len(dump_files),
            "csbMapped": len(manifest_prefabs),
            "prefabsMapped": sum(1 for p in manifest_prefabs if p["prefabGuid"]),
            "nodesMapped": len(all_nodes),
            "resourceReferences": len(all_resource_refs),
            "resourceExact": exact_resources,
            "resourceVariantSets": variant_resources,
            "resourceSourceOnlyUnbound": unresolved_resources,
            "luaFiles": len(list((client / "src").rglob("*.lua"))),
            "luaReferences": len(lua_refs),
            **dict(sorted(lua_summary.items())),
            "cppSemanticEvidence": len(cpp_evidence),
        },
        "gates": {
            "csb232Of232": len(manifest_prefabs) == 232,
            "prefab232Of232": sum(1 for p in manifest_prefabs if p["prefabGuid"]) == 232,
            "nodes12177Of12177": len(all_nodes) == 12177,
            "uniqueCsbSources": not duplicate_sources,
            "uniquePrefabPaths": not duplicate_prefab_names,
            "resourceReferencesClassified": exact_resources + variant_resources + unresolved_resources == len(all_resource_refs),
            "stlitiSourceProven": font_evidence["exists"] and bool(font_evidence["sha256"]),
        },
        "limitations": [
            "Static analysis cannot prove variable-derived CSB/resource paths or runtime business state.",
            "getChildByName coverage is conservative when a Lua file loads multiple CSBs or receives nodes from callers.",
            "Scale9 resource entries retain the complete source-linked Unity variant set; the exact selected GUID remains serialized in each Prefab component.",
            "C++ evidence records engine semantics and hashes; C++ is not copied into Unity Assets.",
        ],
        "fontEvidence": font_evidence,
        "cppEvidence": cpp_evidence,
        "errors": errors,
        "warnings": warnings,
    }

    manifest = {
        "schemaVersion": 1,
        "summary": summary,
        "prefabs": manifest_prefabs,
        "nodes": all_nodes,
        "resources": all_resource_refs,
        "luaReferences": lua_refs,
    }
    manifest_path = output_dir / "cocos_ui_authoritative_mapping_manifest.json"
    report_path = output_dir / "cocos_ui_authoritative_mapping_report.json"
    write_json(manifest_path, manifest, compact=True)
    summary["evidence"] = {
        "manifestPath": posix(str(manifest_path.relative_to(root))),
        "manifestBytes": manifest_path.stat().st_size,
        "manifestSha256": sha256(manifest_path),
        "spriteIndexPath": posix(str(sprite_index_path.relative_to(root))),
        "spriteIndexSha256": sha256(sprite_index_path),
    }
    write_json(report_path, summary)
    print(json.dumps(summary, ensure_ascii=False, indent=2))
    if args.strict and (errors or not all(summary["gates"].values())):
        return 2
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
