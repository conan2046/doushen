from __future__ import annotations

import argparse
import hashlib
import json
import math
import re
import shutil
import struct
from collections import defaultdict
from datetime import datetime
from pathlib import Path

from PIL import Image


IMAGE_RE = re.compile(r"^map(?P<map_id>\d+)_(?P<index>\d+)\.jpg$", re.IGNORECASE)
BLOCK_RE = re.compile(r"^map(?P<map_id>\d+)\.map$", re.IGNORECASE)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def parse_map_sizes(path: Path) -> dict[int, tuple[int, int]]:
    data = path.read_bytes()
    if len(data) < 2:
        raise ValueError(f"map_size.dat is truncated: {path}")
    count = struct.unpack_from("<H", data, 0)[0]
    required = 2 + count * 6
    if len(data) != required:
        raise ValueError(f"map_size.dat length mismatch: count={count} expected={required} actual={len(data)}")
    return {
        map_id: (width, height)
        for map_id, width, height in (
            struct.unpack_from("<HHH", data, 2 + index * 6) for index in range(count)
        )
    }


def parse_block(path: Path) -> dict:
    data = path.read_bytes()
    if len(data) < 5:
        raise ValueError("block file is shorter than the four-byte header plus first block byte")
    grid_width, grid_height = struct.unpack_from("<HH", data, 0)
    cells = grid_width * grid_height
    block_bytes = math.ceil(cells / 8)
    minimum = 4 + block_bytes
    if grid_width <= 0 or grid_height <= 0 or len(data) < minimum:
        raise ValueError(
            f"invalid grid or truncated block bits: {grid_width}x{grid_height}, need={minimum}, actual={len(data)}"
        )

    bits = data[4 : 4 + block_bytes]
    blocked = sum(1 for bit in range(cells) if bits[bit >> 3] & (1 << (bit & 7)))
    # Cocos GameMapLayer uses floor(cells / 8) + 5 as the shelter data offset.
    shelter_offset = cells // 8 + 5
    shelter_bytes = max(0, len(data) - shelter_offset)
    shelter_pairs = shelter_bytes // 2
    invalid_shelters = 0
    for index in range(shelter_pairs):
        x = data[shelter_offset + index * 2]
        y = data[shelter_offset + index * 2 + 1]
        if x >= grid_width or y >= grid_height:
            invalid_shelters += 1
    return {
        "gridWidth": grid_width,
        "gridHeight": grid_height,
        "cellCount": cells,
        "walkableCount": cells - blocked,
        "blockedCount": blocked,
        "blockByteCount": block_bytes,
        "shelterPairCount": shelter_pairs,
        "shelterTrailingByteCount": shelter_bytes % 2,
        "invalidShelterPairCount": invalid_shelters,
        "byteLength": len(data),
    }


def copy_verified(source: Path, destination: Path) -> tuple[str, int]:
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(source, destination)
    source_hash = sha256(source)
    destination_hash = sha256(destination)
    if source_hash != destination_hash:
        raise ValueError(f"copy hash mismatch: {source} -> {destination}")
    return source_hash, source.stat().st_size


def unity_asset_path(project_root: Path, path: Path) -> str:
    return path.relative_to(project_root).as_posix()


def main() -> int:
    parser = argparse.ArgumentParser(description="Migrate all existing Cocos map images and block files into Unity.")
    parser.add_argument("--source-res", default="client/ProjectX/res")
    parser.add_argument("--unity-project", default="unity_game/game/kapai")
    parser.add_argument("--output", default="unity_game/Generated/CocosMap")
    args = parser.parse_args()

    cwd = Path.cwd()
    source_res = (cwd / args.source_res).resolve()
    unity_project = (cwd / args.unity_project).resolve()
    output = (cwd / args.output).resolve()
    destination_root = unity_project / "Assets/ProjectX/Migration/Data/Maps"
    image_source = source_res / "map/map_image"
    block_source = source_res / "map/map_block"
    map_size_source = source_res / "ConfigData/map_size.dat"
    output.mkdir(parents=True, exist_ok=True)

    errors: list[str] = []
    warnings: list[str] = []
    sizes = parse_map_sizes(map_size_source)
    image_groups: dict[int, list[tuple[int, Path]]] = defaultdict(list)
    for path in sorted(image_source.glob("*.jpg")):
        match = IMAGE_RE.match(path.name)
        if not match:
            warnings.append(f"Unrecognized map image name: {path.name}")
            continue
        image_groups[int(match.group("map_id"))].append((int(match.group("index")), path))

    maps: list[dict] = []
    total_image_bytes = 0
    for map_id in sorted(image_groups):
        configured_size = sizes.get(map_id)
        expected_count = 0
        if configured_size:
            expected_count = math.ceil(configured_size[0] / 1024) * math.ceil(configured_size[1] / 1024)
        entries: list[dict] = []
        indices = {index for index, _ in image_groups[map_id]}
        missing_indices = [index for index in range(1, expected_count + 1) if index not in indices]
        extra_indices = sorted(index for index in indices if expected_count and index > expected_count)
        if missing_indices:
            errors.append(f"map{map_id} is missing runtime slices: {missing_indices}")
        if extra_indices:
            warnings.append(f"map{map_id} contains unused slices beyond runtime count {expected_count}: {extra_indices}")

        for index, source in sorted(image_groups[map_id]):
            with Image.open(source) as image:
                width, height = image.size
                image.verify()
            expected_width = 0
            expected_height = 0
            runtime_dimension_match = True
            if configured_size and index <= expected_count:
                columns = math.ceil(configured_size[0] / 1024)
                column = (index - 1) % columns
                row = (index - 1) // columns
                expected_width = min(1024, configured_size[0] - column * 1024)
                expected_height = min(1024, configured_size[1] - row * 1024)
                runtime_dimension_match = width == expected_width and height == expected_height
                if not runtime_dimension_match:
                    errors.append(
                        f"{source.name} dimensions {width}x{height} do not match runtime slice "
                        f"{expected_width}x{expected_height}"
                    )
            destination = destination_root / "Images" / f"Map{map_id}" / source.name
            file_hash, byte_length = copy_verified(source, destination)
            total_image_bytes += byte_length
            entries.append(
                {
                    "index": index,
                    "sourcePath": source.relative_to(cwd).as_posix(),
                    "assetPath": unity_asset_path(unity_project, destination),
                    "width": width,
                    "height": height,
                    "expectedWidth": expected_width,
                    "expectedHeight": expected_height,
                    "runtimeDimensionMatch": runtime_dimension_match,
                    "byteLength": byte_length,
                    "sha256": file_hash,
                    "runtimeUsed": expected_count == 0 or index <= expected_count,
                }
            )

        maps.append(
            {
                "mapId": map_id,
                "configuredWidth": configured_size[0] if configured_size else 0,
                "configuredHeight": configured_size[1] if configured_size else 0,
                "expectedRuntimeSliceCount": expected_count,
                "sourceSliceCount": len(entries),
                "missingRuntimeIndices": missing_indices,
                "extraUnusedIndices": extra_indices,
                "images": entries,
            }
        )

    configured_without_images = sorted(map_id for map_id in sizes if map_id not in image_groups)
    for map_id in configured_without_images:
        warnings.append(f"Configured map{map_id} has no source image files; migration cannot synthesize missing legacy art.")

    blocks: list[dict] = []
    total_block_bytes = 0
    for source in sorted(block_source.glob("*.map")):
        match = BLOCK_RE.match(source.name)
        if not match:
            warnings.append(f"Unrecognized block file name: {source.name}")
            continue
        map_id = int(match.group("map_id"))
        try:
            block = parse_block(source)
        except ValueError as exc:
            errors.append(f"{source.name}: {exc}")
            continue
        destination = destination_root / "Blocks" / f"map{map_id}.bytes"
        file_hash, byte_length = copy_verified(source, destination)
        total_block_bytes += byte_length
        configured_size = sizes.get(map_id)
        expected_grid_width = configured_size[0] // 32 if configured_size else 0
        expected_grid_height = configured_size[1] // 32 if configured_size else 0
        if configured_size and (
            block["gridWidth"] != expected_grid_width or block["gridHeight"] != expected_grid_height
        ):
            errors.append(
                f"map{map_id} block grid {block['gridWidth']}x{block['gridHeight']} does not match "
                f"configured pixels {configured_size[0]}x{configured_size[1]} / 32"
            )
        if block["shelterTrailingByteCount"]:
            warnings.append(f"map{map_id} has an odd shelter-data trailing byte")
        if block["invalidShelterPairCount"]:
            warnings.append(f"map{map_id} has {block['invalidShelterPairCount']} out-of-range shelter pairs")
        block.update(
            {
                "mapId": map_id,
                "sourcePath": source.relative_to(cwd).as_posix(),
                "assetPath": unity_asset_path(unity_project, destination),
                "sha256": file_hash,
            }
        )
        blocks.append(block)

    config_destination = destination_root / "Config/map_size.bytes"
    map_size_hash, map_size_bytes = copy_verified(map_size_source, config_destination)
    catalog = {
        "generatedAt": datetime.now().isoformat(timespec="seconds"),
        "sourceResRoot": source_res.as_posix(),
        "unityProjectRoot": unity_project.as_posix(),
        "configuredMapCount": len(sizes),
        "imageMapCount": len(maps),
        "imageFileCount": sum(len(item["images"]) for item in maps),
        "blockFileCount": len(blocks),
        "configuredMapsWithoutImages": configured_without_images,
        "imageBytes": total_image_bytes,
        "blockBytes": total_block_bytes,
        "mapSizeConfig": {
            "sourcePath": map_size_source.relative_to(cwd).as_posix(),
            "assetPath": unity_asset_path(unity_project, config_destination),
            "byteLength": map_size_bytes,
            "sha256": map_size_hash,
        },
        "maps": maps,
        "blocks": blocks,
        "errors": errors,
        "warnings": warnings,
    }

    catalog_path = destination_root / "map_catalog.json"
    report_path = output / "map_migration_report.json"
    payload = json.dumps(catalog, ensure_ascii=False, indent=2) + "\n"
    catalog_path.write_text(payload, encoding="utf-8")
    report_path.write_text(payload, encoding="utf-8")
    print(
        f"maps={len(maps)} images={catalog['imageFileCount']} blocks={len(blocks)} "
        f"configuredWithoutImages={configured_without_images} errors={len(errors)} warnings={len(warnings)}"
    )
    print(f"catalog={catalog_path}")
    print(f"report={report_path}")
    return 1 if errors else 0


if __name__ == "__main__":
    raise SystemExit(main())
