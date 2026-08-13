#!/usr/bin/env python3
"""Validate normalized profile tables and bind every artifact SHA."""

from __future__ import annotations

import argparse
import hashlib
import json
import sys
from datetime import datetime, timezone
from pathlib import Path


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


def check_type(value, kind: str) -> bool:
    if kind == "integer":
        return isinstance(value, int) and not isinstance(value, bool)
    if kind == "string":
        return isinstance(value, str)
    if kind == "array":
        return isinstance(value, list)
    if kind == "object":
        return isinstance(value, dict)
    if kind == "boolean":
        return isinstance(value, bool)
    if kind == "sha256":
        return isinstance(value, str) and len(value) == 64 and all(c in "0123456789ABCDEF" for c in value)
    return False


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", type=Path, required=True)
    parser.add_argument("--profile", default="standalone-dev")
    parser.add_argument("--build-id", default="standalone-dev-m2")
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    unity_root = workspace / "unity_game"
    profile_path = unity_root / f"DataPipeline/Profiles/{args.profile}.json"
    registry_path = unity_root / "DataPipeline/Catalogs/standalone_catalog_registry.json"
    manifest_path = unity_root / "DataPipeline/SourceManifests/standalone_m2_frozen_sources.json"
    staging = unity_root / ".local/DataPipeline/staging" / args.profile
    output = unity_root / "Generated/DataPipeline" / args.build_id
    failures = []
    tables = []

    required_files = [profile_path, registry_path, manifest_path]
    for path in required_files:
        if not path.is_file():
            failures.append(f"missing required file: {path.relative_to(workspace).as_posix()}")
    if failures:
        profile = {"tables": []}
        registry = {"tables": []}
        manifest = {}
    else:
        profile = json.loads(profile_path.read_text(encoding="utf-8"))
        registry = json.loads(registry_path.read_text(encoding="utf-8"))
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        failures.extend(manifest.get("strict_failures", []))
    registered = {item.get("logical_id") for item in registry.get("tables", [])}

    for item in profile.get("tables", []):
        logical_id = item["logical_id"]
        schema_path = workspace / item["schema"]
        table_path = staging / item["staging_file"]
        if logical_id not in registered:
            failures.append(f"logical ID is not registered: {logical_id}")
        if not schema_path.is_file() or not table_path.is_file():
            failures.append(f"schema or staged table missing: {logical_id}")
            continue
        schema = json.loads(schema_path.read_text(encoding="utf-8"))
        table = json.loads(table_path.read_text(encoding="utf-8"))
        table_failures = []
        for field, kind in schema.get("required", {}).items():
            if field not in table:
                table_failures.append(f"missing field {field}")
            elif not check_type(table[field], kind):
                table_failures.append(f"invalid type {field}:{kind}")
        for field, expected in schema.get("constants", {}).items():
            if table.get(field) != expected:
                table_failures.append(f"constant mismatch {field}")
        for field in schema.get("non_empty", []):
            if not isinstance(table.get(field), str) or not table[field]:
                table_failures.append(f"empty field {field}")
        source_path_value = table.get("source_path")
        source_sha_value = table.get("source_sha256")
        if source_path_value:
            source_path = workspace / source_path_value
            if not source_path.is_file() or sha256(source_path) != source_sha_value:
                table_failures.append("source SHA mismatch")
        else:
            sources = table.get("sources") or []
            if not sources:
                table_failures.append("source evidence missing")
            for source in sources:
                source_path = workspace / source.get("path", "")
                if not source_path.is_file() or sha256(source_path) != source.get("sha256"):
                    table_failures.append("source SHA mismatch: " + source.get("path", "<missing>"))
        if logical_id == "standalone.pet_equipment.catalog":
            heroes = table.get("heroes") or []
            equipment = table.get("equipment") or []
            if len(heroes) != 1 or heroes[0].get("id") != 10 or 9 not in heroes[0].get("recommended_suits", []):
                table_failures.append("acceptance hero source invariant mismatch")
            ids = [row.get("id") for row in equipment]
            sample = next((row for row in equipment if row.get("id") == 1801), None)
            if len(equipment) != 60 or len(ids) != len(set(ids)) or not sample or sample.get("part") != 1 or sample.get("suit") != 9:
                table_failures.append("equipment catalog source invariant mismatch")
        failures.extend(f"{logical_id}: {failure}" for failure in table_failures)
        tables.append({
            "logical_id": logical_id,
            "staging_path": table_path.relative_to(workspace).as_posix(),
            "content_sha256": sha256(table_path),
            "schema_path": schema_path.relative_to(workspace).as_posix(),
            "schema_sha256": sha256(schema_path),
            "source_path": table.get("source_path") or "+".join(source.get("path", "") for source in table.get("sources", [])),
            "source_sha256": table.get("source_sha256") or hashlib.sha256("".join(source.get("sha256", "") for source in table.get("sources", [])).encode("ascii")).hexdigest().upper(),
            "failures": table_failures,
        })

    output.mkdir(parents=True, exist_ok=True)
    report_path = output / "validation_report.json"
    report = {
        "schema_version": "projectx-validation-report-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "build_id": args.build_id,
        "profile": args.profile,
        "profile_sha256": sha256(profile_path) if profile_path.is_file() else "",
        "registry_sha256": sha256(registry_path) if registry_path.is_file() else "",
        "source_manifest_sha256": sha256(manifest_path) if manifest_path.is_file() else "",
        "tables": tables,
        "strict_failures": sorted(set(failures)),
        "passed": not failures and len(tables) == len(profile.get("tables", [])) and len(tables) > 0,
    }
    write_text_lf(report_path, json.dumps(report, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 1 if args.strict and not report["passed"] else 0


if __name__ == "__main__":
    sys.exit(main())
