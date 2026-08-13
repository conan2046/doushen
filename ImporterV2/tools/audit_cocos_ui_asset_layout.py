#!/usr/bin/env python3
import argparse
import hashlib
import json
import re
from pathlib import Path


GENERATED_ROOTS = ("Sprites", "SpritesScale9", "Textures", "TexturesScale9", "Images")
LEGACY_ROOTS = ("Sprites", "SpritesScale9", "Textures", "TexturesScale9")
INDEX_COLLECTIONS = ("sprites", "directTextures", "scale9Sprites")
ALLOWED_IMAGE_PREFIX = "Assets/ProjectX/CocosAssets/Images/"
SERIALIZED_SUFFIXES = {".prefab", ".unity", ".asset", ".mat", ".controller", ".anim", ".playable"}
GUID_RE = re.compile(r"guid:\s*([0-9a-f]{32})", re.IGNORECASE)


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def asset_full_path(project_root, asset_path):
    return (project_root / asset_path).resolve()


def read_guid(meta_path):
    if not meta_path.exists():
        return ""
    match = GUID_RE.search(meta_path.read_text(encoding="utf-8", errors="ignore"))
    return match.group(1).lower() if match else ""


def collect_used_guids(assets_root):
    used = set()
    for path in assets_root.rglob("*"):
        if not path.is_file() or path.suffix.lower() not in SERIALIZED_SUFFIXES:
            continue
        text = path.read_text(encoding="utf-8", errors="ignore")
        used.update(match.group(1).lower() for match in GUID_RE.finditer(text))
    return used


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def path_stats(path):
    files = [item for item in path.rglob("*") if item.is_file()] if path.exists() else []
    asset_files = [item for item in files if item.suffix.lower() != ".meta"]
    return {
        "path": path.as_posix(),
        "exists": path.exists(),
        "assetFiles": len(asset_files),
        "metaFiles": len(files) - len(asset_files),
        "assetBytes": sum(item.stat().st_size for item in asset_files),
        "totalBytes": sum(item.stat().st_size for item in files),
    }


def group_stats(root, indexed):
    rows = []
    for group in GENERATED_ROOTS:
        group_root = root / group
        files = [p for p in group_root.rglob("*") if p.is_file() and p.suffix != ".meta"] if group_root.exists() else []
        indexed_files = [p for p in files if p.resolve() in indexed]
        rows.append({
            "group": group,
            "files": len(files),
            "indexedFiles": len(indexed_files),
            "bytes": sum(p.stat().st_size for p in files),
            "maxDepthBelowGroup": max((len(p.relative_to(group_root).parts) - 1 for p in files), default=0),
        })
    return rows


def remove_empty_directories(group_root):
    removed = 0
    for directory in sorted((p for p in group_root.rglob("*") if p.is_dir()), key=lambda p: len(p.parts), reverse=True):
        if any(directory.iterdir()):
            continue
        directory.rmdir()
        meta = Path(str(directory) + ".meta")
        if meta.exists():
            meta.unlink()
        removed += 1
    return removed


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--project-root", default="unity_game/game/kapai")
    ap.add_argument("--index", default="Assets/ProjectX/CocosAssets/cocos_sprite_index.json")
    ap.add_argument("--out", default="unity_game/Generated/CocosUi/SpriteFrameRepair/cocos_ui_asset_directory_audit.json")
    ap.add_argument("--repair-report", default="unity_game/Generated/CocosUi/SpriteFrameRepair/cocos_ui_sprite_frame_repair_build_report.json")
    ap.add_argument("--delete-unreferenced", action="store_true")
    ap.add_argument("--strict", action="store_true", help="Exit non-zero when any governance gate fails")
    args = ap.parse_args()

    cwd = Path.cwd().resolve()
    project_root = (cwd / args.project_root).resolve()
    assets_root = project_root / "Assets"
    cocos_root = project_root / "Assets/ProjectX/CocosAssets"
    index_path = project_root / args.index
    out_path = (cwd / args.out).resolve()
    if not str(cocos_root).startswith(str(project_root)):
        raise RuntimeError("CocosAssets root escaped the Unity project")

    index = read_json(index_path)
    indexed_paths = set()
    index_records = []
    for collection in INDEX_COLLECTIONS:
        for item in index.get(collection, []):
            asset_path = item.get("assetPath")
            if asset_path:
                index_records.append({"collection": collection, "assetPath": asset_path})
                indexed_paths.add(asset_full_path(project_root, asset_path))

    indexed_asset_paths = [record["assetPath"].replace("\\", "/") for record in index_records]
    path_violations = sorted(path for path in indexed_asset_paths if not path.startswith(ALLOWED_IMAGE_PREFIX))
    duplicate_index_paths = sorted({path for path in indexed_asset_paths if indexed_asset_paths.count(path) > 1})
    legacy_roots_present = sorted(
        root for root in LEGACY_ROOTS
        if (cocos_root / root).exists() or Path(str(cocos_root / root) + ".meta").exists()
    )

    used_guids = collect_used_guids(assets_root)
    stale = []
    referenced_stale = []
    for group in GENERATED_ROOTS:
        group_root = cocos_root / group
        if not group_root.exists():
            continue
        for path in group_root.rglob("*"):
            if not path.is_file() or path.suffix == ".meta" or path.resolve() in indexed_paths:
                continue
            guid = read_guid(Path(str(path) + ".meta"))
            record = {
                "path": path.relative_to(project_root).as_posix(),
                "bytes": path.stat().st_size,
                "guid": guid,
            }
            if guid and guid in used_guids:
                referenced_stale.append(record)
            else:
                stale.append(record)

    before = group_stats(cocos_root, indexed_paths)
    deleted_files = 0
    deleted_bytes = 0
    removed_directories = 0
    if args.delete_unreferenced and not referenced_stale:
        for record in stale:
            path = project_root / record["path"]
            resolved = path.resolve()
            if not str(resolved).startswith(str(cocos_root)):
                raise RuntimeError("Refusing to delete outside CocosAssets: " + str(resolved))
            resolved.unlink()
            meta = Path(str(resolved) + ".meta")
            if meta.exists():
                meta.unlink()
            deleted_files += 1
            deleted_bytes += record["bytes"]
        for group in GENERATED_ROOTS:
            group_root = cocos_root / group
            if not group_root.exists():
                continue
            removed_directories += remove_empty_directories(group_root)
            if group != "Images" and not any(group_root.iterdir()):
                group_root.rmdir()
                group_meta = Path(str(group_root) + ".meta")
                if group_meta.exists():
                    group_meta.unlink()
                removed_directories += 1

    missing_indexed = [
        path.relative_to(project_root).as_posix()
        for path in sorted(indexed_paths)
        if not path.exists()
    ]
    missing_meta = []
    indexed_guids = {}
    for path in sorted(indexed_paths):
        if not path.exists():
            continue
        meta = Path(str(path) + ".meta")
        guid = read_guid(meta)
        if not guid:
            missing_meta.append(path.relative_to(project_root).as_posix())
        else:
            indexed_guids.setdefault(guid, []).append(path.relative_to(project_root).as_posix())
    duplicate_guids = [paths for paths in indexed_guids.values() if len(paths) > 1]

    content_hashes = {}
    for path in sorted(indexed_paths):
        if path.exists():
            content_hashes.setdefault(sha256(path), []).append(path.relative_to(project_root).as_posix())
    duplicate_content_groups = [paths for paths in content_hashes.values() if len(paths) > 1]
    source_identical_referenced_groups = [
        paths for paths in duplicate_content_groups
        if not any("/Scale9/" in path for path in paths)
    ]
    scale9_variant_groups = [
        paths for paths in duplicate_content_groups
        if any("/Scale9/" in path for path in paths)
    ]

    images_stats = next(item for item in group_stats(cocos_root, indexed_paths) if item["group"] == "Images")
    index_count_mismatches = []
    expected_counts = {
        "sprites": index.get("spriteCount", -1),
        "directTextures": index.get("directTextureCount", -1),
        "scale9Sprites": index.get("scale9SpriteCount", -1),
    }
    for collection, expected in expected_counts.items():
        actual = len(index.get(collection, []))
        if expected != actual:
            index_count_mismatches.append({"collection": collection, "expected": expected, "actual": actual})

    repair_path = (cwd / args.repair_report).resolve()
    repair = read_json(repair_path) if repair_path.exists() else {}
    repair_gate = {
        "path": str(repair_path),
        "exists": repair_path.exists(),
        "success": bool(repair.get("success")),
        "prefabs": repair.get("prefabCount", 0),
        "dumps": repair.get("dumpCount", 0),
        "framedReferences": repair.get("framedReferences", 0),
        "resolvedFramedReferences": repair.get("resolvedFramedReferences", 0),
        "errors": len(repair.get("errors", [])),
        "sha256": sha256(repair_path) if repair_path.exists() else "",
    }
    repair_gate["passed"] = (
        repair_gate["success"] and repair_gate["prefabs"] == 232 and repair_gate["dumps"] == 232
        and repair_gate["framedReferences"] > 0
        and repair_gate["resolvedFramedReferences"] == repair_gate["framedReferences"]
        and repair_gate["errors"] == 0
    )

    governance_errors = []
    if legacy_roots_present: governance_errors.append("Legacy generated roots resurrected")
    if path_violations: governance_errors.append("Index contains paths outside Images")
    if duplicate_index_paths: governance_errors.append("Index contains duplicate asset paths")
    if missing_meta: governance_errors.append("Indexed assets are missing Unity GUID metadata")
    if duplicate_guids: governance_errors.append("Indexed assets share duplicate Unity GUIDs")
    if images_stats["maxDepthBelowGroup"] > 3: governance_errors.append("Images directory exceeds maximum depth 3")
    if index_count_mismatches: governance_errors.append("Index summary counts do not match collections")
    if not repair_gate["passed"]: governance_errors.append("SpriteFrame repair report is missing or failed")
    after = group_stats(cocos_root, indexed_paths)
    report = {
        "success": not referenced_stale and not missing_indexed and not governance_errors,
        "projectRoot": str(project_root),
        "indexPath": index_path.relative_to(project_root).as_posix(),
        "deleteRequested": args.delete_unreferenced,
        "indexedAssetCount": len(indexed_paths),
        "staleUnreferencedCount": len(stale),
        "staleUnreferencedBytes": sum(item["bytes"] for item in stale),
        "referencedStaleCount": len(referenced_stale),
        "referencedStale": referenced_stale,
        "deletedFiles": deleted_files,
        "deletedBytes": deleted_bytes,
        "removedDirectories": removed_directories,
        "missingIndexedCount": len(missing_indexed),
        "missingIndexed": missing_indexed,
        "governance": {
            "allowedImagePrefix": ALLOWED_IMAGE_PREFIX,
            "legacyRootsPresent": legacy_roots_present,
            "indexPathViolations": path_violations,
            "duplicateIndexPaths": duplicate_index_paths,
            "missingMeta": missing_meta,
            "duplicateGuids": duplicate_guids,
            "imagesMaxDepth": images_stats["maxDepthBelowGroup"],
            "maximumAllowedDepth": 3,
            "indexCountMismatches": index_count_mismatches,
            "duplicateContentGroups": len(duplicate_content_groups),
            "intentionalScale9VariantGroups": len(scale9_variant_groups),
            "sourceIdenticalReferencedGroups": source_identical_referenced_groups,
            "spriteFrameRepair": repair_gate,
            "errors": governance_errors,
        },
        "before": before,
        "after": after,
        "retainedNonDisposableAcceptanceData": [
            "Assets/ProjectX/GeneratedPrefabs/FeatureSamples",
            "Assets/ProjectX/Migration/Evidence",
        ],
        "assetClassification": {
            "formalAcceptanceRetain": [
                path_stats(project_root / "Assets/ProjectX/GeneratedPrefabs/FeatureSamples"),
                path_stats(project_root / "Assets/ProjectX/Migration/Evidence"),
            ],
            "regenerableButReferencedRetain": [
                path_stats(cocos_root / "Images"),
            ],
            "safeDeletionCandidates": stale,
            "unsafeReferencedStale": referenced_stale,
        },
        "notes": [
            "FeatureSamples and Migration/Evidence are formal acceptance artifacts, not disposable test data.",
            "Only generated image files absent from the current index and from every serialized Unity GUID reference are deletable.",
            "Scale9 content duplicates are intentional per-Border Unity importer variants; source-identical indexed frames retain distinct source identities.",
        ],
    }
    out_path.parent.mkdir(parents=True, exist_ok=True)
    out_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({
        "success": report["success"],
        "indexed": report["indexedAssetCount"],
        "stale": report["staleUnreferencedCount"],
        "referencedStale": report["referencedStaleCount"],
        "deleted": report["deletedFiles"],
        "deletedBytes": report["deletedBytes"],
        "missingIndexed": report["missingIndexedCount"],
        "governanceErrors": len(governance_errors),
        "report": str(out_path),
    }, ensure_ascii=False))
    if args.strict and not report["success"]:
        raise SystemExit(2)


if __name__ == "__main__":
    main()
