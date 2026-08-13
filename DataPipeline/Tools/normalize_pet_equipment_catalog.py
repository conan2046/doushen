#!/usr/bin/env python3
"""Normalize the minimal standalone pet-equipment catalog from original XML."""

from __future__ import annotations

import argparse
import hashlib
import json
import xml.etree.ElementTree as ET
from pathlib import Path


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True, type=Path)
    parser.add_argument("--profile", default="standalone-dev")
    args = parser.parse_args()
    workspace = args.workspace.resolve()
    hero_path = workspace / "server/config/xml/pet_basic_config.xml"
    equip_path = workspace / "server/config/xml/pet_equip.xml"
    heroes = []
    for node in ET.parse(hero_path).getroot():
        a = node.attrib
        if a.get("id") == "10":
            heroes.append({
                "id": 10, "name": a["name"], "quality": int(a["quality"]),
                "initial_star": int(a["initstar"]),
                "recommended_suits": [int(v) for v in a["suit_tuijian"].split(";") if v],
            })
    equipment = []
    for node in ET.parse(equip_path).getroot():
        a = node.attrib
        equipment.append({
            "id": int(a["id"]), "name": a["name"], "part": int(a["part"]),
            "suit": int(a["suit"]), "quality": int(a["quality"]), "icon": a["pic"],
        })
    if len(heroes) != 1 or len(equipment) != 60:
        raise RuntimeError(f"source record count drift: heroes={len(heroes)} equipment={len(equipment)}")
    value = {
        "schema_version": 1,
        "logical_id": "standalone.pet_equipment.catalog",
        "protocol_contract": "projectx.standalone.pet-equipment.v1",
        "acceptance_hero_id": 10,
        "acceptance_equipment_template_id": 1801,
        "heroes": heroes,
        "equipment": equipment,
        "sources": [
            {"path": "server/config/xml/pet_basic_config.xml", "sha256": sha256(hero_path)},
            {"path": "server/config/xml/pet_equip.xml", "sha256": sha256(equip_path)},
        ],
        "dat_state": "frozen_no_equivalent_decoder",
    }
    output = workspace / "unity_game/.local/DataPipeline/staging" / args.profile / "standalone.pet_equipment.catalog.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(value, ensure_ascii=False, indent=2) + "\n", encoding="utf-8", newline="\n")
    print(json.dumps({"output": str(output), "sha256": sha256(output), "heroes": 1, "equipment": 60}, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
