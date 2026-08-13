#!/usr/bin/env python3
"""Publish a validated profile with catalog-last atomic activation."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import shutil
import sys
from datetime import datetime, timezone
from pathlib import Path


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def atomic_write(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_suffix(path.suffix + ".tmp")
    with temporary.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(content)
    os.replace(temporary, path)


def write_text_lf(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(content)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", type=Path, required=True)
    parser.add_argument("--profile", default="standalone-dev")
    parser.add_argument("--build-id", default="standalone-dev-m2")
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    unity_root = workspace / "unity_game"
    validation_path = unity_root / f"Generated/DataPipeline/{args.build_id}/validation_report.json"
    publish_root = unity_root / f"game/kapai/Assets/StreamingAssets/ProjectX/Data/{args.profile}"
    report_path = unity_root / f"Generated/DataPipeline/{args.build_id}/publish_report.json"
    failures = []
    if not validation_path.is_file():
        failures.append("validation report missing")
        validation = {"tables": [], "passed": False}
    else:
        validation = json.loads(validation_path.read_text(encoding="utf-8"))
        if not validation.get("passed") or validation.get("strict_failures"):
            failures.append("validation gate did not pass")
        if validation.get("profile") != args.profile or validation.get("build_id") != args.build_id:
            failures.append("validation profile/build mismatch")

    entries = []
    prepared = []
    for table in validation.get("tables", []):
        source = workspace / table["staging_path"]
        if not source.is_file() or sha256(source) != table["content_sha256"]:
            failures.append(f"staged content drifted: {table['logical_id']}")
            continue
        filename = f"{table['logical_id']}.{table['content_sha256'][:16]}.json"
        destination = publish_root / "tables" / filename
        prepared.append((source, destination))
        entries.append({
            "logical_id": table["logical_id"],
            "file": f"tables/{filename}",
            "content_sha256": table["content_sha256"],
            "schema_sha256": table["schema_sha256"],
            "source_sha256": table["source_sha256"],
        })

    if not entries:
        failures.append("no validated tables to publish")
    pruned = []
    if not failures:
        for source, destination in prepared:
            destination.parent.mkdir(parents=True, exist_ok=True)
            if not destination.is_file() or sha256(destination) != sha256(source):
                temporary = destination.with_suffix(destination.suffix + ".tmp")
                shutil.copyfile(source, temporary)
                os.replace(temporary, destination)
        catalog = {
            "schema_version": "projectx-runtime-catalog-v1",
            "profile": args.profile,
            "build_id": args.build_id,
            "validation_report_sha256": sha256(validation_path),
            "tables": entries,
        }
        atomic_write(publish_root / "catalog.json", json.dumps(catalog, ensure_ascii=False, indent=2) + "\n")
        referenced = {entry["file"] for entry in entries}
        table_root = publish_root / "tables"
        for stale in table_root.glob("*.json"):
            relative = stale.relative_to(publish_root).as_posix()
            if relative in referenced:
                continue
            stale.unlink()
            stale.with_suffix(stale.suffix + ".meta").unlink(missing_ok=True)
            pruned.append(relative)

    report = {
        "schema_version": "projectx-publish-report-v1",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "profile": args.profile,
        "build_id": args.build_id,
        "catalog_path": (publish_root / "catalog.json").relative_to(workspace).as_posix(),
        "catalog_sha256": sha256(publish_root / "catalog.json") if (publish_root / "catalog.json").is_file() and not failures else "",
        "tables": entries,
        "strict_failures": sorted(set(failures)),
        "passed": not failures,
        "activation": "content-addressed files then atomic catalog replace",
        "pruned_stale_tables": sorted(pruned),
    }
    report_path.parent.mkdir(parents=True, exist_ok=True)
    write_text_lf(report_path, json.dumps(report, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 1 if args.strict and failures else 0


if __name__ == "__main__":
    sys.exit(main())
