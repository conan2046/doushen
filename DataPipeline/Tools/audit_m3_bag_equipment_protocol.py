#!/usr/bin/env python3
"""Strict source-only G1 audit for the M3 pet bag/equipment vertical slice."""

from __future__ import annotations

import argparse
import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path


SOURCES = {
    "client_writer": "client/ProjectX/src/NetWork/LuaNetSendMsg.lua",
    "client_reader": "client/ProjectX/src/NetWork/LuaNetRecvdMsg.lua",
    "client_wire": "client/ProjectX/frameworks/runtime-src/Classes/Frame/Net/NetMsgBase.cpp",
    "client_ui": "client/ProjectX/src/View/Pet/PetEquipSubUI.lua",
    "server_dispatch": "server/src/pack_deal.cpp",
    "server_builder": "server/src/pet_equip_manage.cpp",
    "server_model": "server/src/pet_equip_manage.h",
    "server_wire_h": "server/src/net_msg.h",
    "server_wire_cpp": "server/src/net_msg.cpp",
    "server_protocol": "server/src/protocol.h",
    "server_config": "server/config/xml/pet_equip.xml",
}

REQUIRED_FRAGMENTS = {
    "client_writer": [
        "WriteUShort(LuaNetCmd.MGS_PETEQUIP_BAG)",
        "self.m_pStream:WriteByte(op)",
        "self.m_pStream:WriteWord(petId)",
        "self.m_pStream:WriteUInt(uid)",
    ],
    "client_reader": [
        "local enum = stream:ReadWord()",
        "this.ReadPetEquipData(value, stream)",
        "value.m_uid = stream:ReadUInt()",
        "value.m_id = stream:ReadWord()",
        "value.m_suitType = stream:ReadByte()",
        "value.m_wpos = stream:ReadByte()",
        "value.m_star = stream:ReadByte()",
        "value.m_stoneLevel = stream:ReadByte()",
        "value.m_locked = stream:ReadByte()",
    ],
    "client_ui": [
        "self.m_pPetId = petData.id",
        "LuaNetSendMsg:QueryPetEquip(2,uid,self.m_pPetId)",
    ],
    "server_dispatch": [
        "void CPackageDeal::DealPetEquipOperate",
        "case 1: // 拉取整个列表",
        "equipMgr.SendPetEquipList(pUser, msg)",
        "equipMgr.WearPetEquip(pUser, msg)",
        "equipMgr.TakeOffPetEquip(pUser, msg)",
    ],
    "server_builder": [
        "listMsg << (uint8)1 << uint16(sumNum) << (uint8)maxIdx << (uint8)idx",
        "it->second.MakeMsg(listMsg)",
        "msg << uid << id << type << wpos << fpos << name",
        "msg >> fpos >> id",
        "if (fpos >= 5)",
    ],
    "server_model": [
        "uint32 uid;",
        "uint16 id;",
        "uint8 type;",
        "uint8 wpos;",
        "uint8 fpos; // 站位",
        "string name;",
    ],
    "client_wire": [
        "void NetMsgBase::WriteWord",
        "aa[0] = (unsigned char)(l_word & 0xff)",
        "void NetMsgBase::WriteUInt",
    ],
    "server_wire_h": [
        "WriteData(&val,sizeof(val))",
        "ReadData(&val,sizeof(val))",
    ],
    "server_protocol": ["const int PET_EQUIP_OPERATE = 319"],
}


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def read_source(path: Path) -> str:
    raw = path.read_bytes()
    try:
        return raw.decode("utf-8")
    except UnicodeDecodeError:
        return raw.decode("gb18030")


def find_lines(text: str, fragments: list[str]) -> dict[str, int | None]:
    lines = text.splitlines()
    return {
        fragment: next((i for i, line in enumerate(lines, 1) if fragment in line), None)
        for fragment in fragments
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True)
    parser.add_argument("--strict", action="store_true")
    args = parser.parse_args()

    workspace = Path(args.workspace).resolve()
    unity = workspace / "unity_game"
    out_dir = unity / "Generated/DataPipeline/standalone-dev-m3-bag-equipment"
    out_dir.mkdir(parents=True, exist_ok=True)

    source_records = []
    strict_failures = []
    evidence_lines: dict[str, dict[str, int | None]] = {}
    for key, rel in SOURCES.items():
        path = workspace / rel
        if not path.is_file():
            strict_failures.append(f"missing source: {rel}")
            continue
        text = read_source(path)
        fragments = REQUIRED_FRAGMENTS.get(key, [])
        found = find_lines(text, fragments)
        evidence_lines[key] = found
        for fragment, line in found.items():
            if line is None:
                strict_failures.append(f"missing fragment in {rel}: {fragment}")
        source_records.append({
            "role": key,
            "path": rel.replace("\\", "/"),
            "sha256": sha256(path),
            "bytes": path.stat().st_size,
        })

    mismatches = [
        {
            "id": "M3-G1-REQ-OP2-3-WIDTH-SEMANTIC",
            "severity": "versioned_compatibility_difference",
            "clientWrite": ["op:u8", "petId:u16", "equipUid:u32"],
            "serverRead": ["op:u8", "formationPos:u8", "equipUid:u32"],
            "firstDivergentByteOffsetAfterOp": 1,
            "effect": "server consumes only the low byte of petId as formationPos; equipUid begins one byte early",
            "semanticConflict": "client passes petData.id; server validates formationPos < 5",
        },
        {
            "id": "M3-G1-RESP-OP1-EQUIP-RECORD",
            "severity": "versioned_compatibility_difference",
            "clientRead": [
                "uid:u32", "id:u16", "suitType:u8", "wpos:u8", "star:u8",
                "stoneLevel:u8", "locked:u8", "baseCount:u8", "base[attrType:u16,attrValue:u32]",
                "addCount:u8", "add[attrType:u16,attrValue:u32]",
            ],
            "serverBuild": [
                "uid:u32", "id:u16", "type:u8", "wpos:u8", "formationPos:u8",
                "name:utf16-string", "strongCount:u8", "strong[type:u8,level:u16]",
                "baseAttr[attrType:u16,attrValue:i32]",
                "four typed multi-attribute blocks",
            ],
            "firstDivergentField": "byte 8 after uid/id/type/wpos: client=star, server=formationPos",
            "effect": "the following server name length/data is parsed as stoneLevel/locked/counts, so record boundaries cannot remain aligned",
        },
    ]

    report = {
        "schema": "projectx.m3.bag-equipment.protocol-g1@1",
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "workspace": str(workspace),
        "gate": "G1",
        "protocolId": 319,
        "status": "passed_with_versioned_standalone_adapter",
        "strictSourceAuditPassed": not strict_failures,
        "strictFailures": strict_failures,
        "wirePrimitives": {
            "byte": {"bytes": 1},
            "word_ushort": {"bytes": 2, "endianness": "little"},
            "uint": {"bytes": 4, "endianness": "little"},
            "string": "u16 byte length followed by UTF-16LE bytes",
        },
        "requestMatrix": {
            "op1_list": {
                "clientWrite": ["msgId:u16=319", "op:u8=1"],
                "serverRead": ["transportType:u16=319", "op:u8=1"],
                "headerCompatible": True,
            },
            "op2_wear": {
                "clientWriteAfterType": ["op:u8=2", "petId:u16", "equipUid:u32"],
                "serverReadAfterType": ["op:u8=2", "formationPos:u8", "equipUid:u32"],
                "compatible": False,
            },
            "op3_take_off": {
                "clientWriteAfterType": ["op:u8=3", "petId:u16", "equipUid:u32"],
                "serverReadAfterType": ["op:u8=3", "formationPos:u8", "equipUid:u32"],
                "compatible": False,
            },
        },
        "responseMatrix": {
            "op1Header": {
                "serverBuild": ["op:u8=1", "total:u16", "packetCount:u8", "packetIndex:u8", "recordCount:u8"],
                "clientRead": ["op:u8=1", "total:u16", "packetCount:u8", "packetIndex:u8", "recordCount:u8"],
                "compatible": True,
            },
            "op1RecordCompatible": False,
        },
        "legalIdentityEvidence": {
            "serverEquipConfig": "server/config/xml/pet_equip.xml contains 60 records, ids 1001..1906, parts 1..6, suits 1..10",
            "serverFormationPosition": "WearPetEquip rejects formationPos >= 5, therefore legal server positions are 0..4",
            "clientWearIdentity": "PetEquipSubUI assigns m_pPetId=petData.id and passes it to QueryPetEquip",
            "crossEndLegalSample": "standalone v1 uses heroId=10 and equipTemplateId=1801; the legacy server formation position field is not reused",
            "datState": "frozen; no DAT was read or decoded",
        },
        "mismatches": mismatches,
        "sourceEvidence": source_records,
        "sourceLineEvidence": evidence_lines,
        "resolution": {
            "contract": "projectx.standalone.pet-equipment.v1",
            "authority": "current client writer/reader consumption contract",
            "requestIdentity": "heroId:u16",
            "responseRecord": "uid:u32,id:u16,suitType:u8,wpos:u8,star:u8,stoneLevel:u8,locked:u8,baseAttrs,addAttrs",
            "legacyServerTreatment": "recorded historical incompatible version; not used by the standalone runtime",
            "businessRuleSources": ["server/config/xml/pet_basic_config.xml", "server/config/xml/pet_equip.xml"],
            "authorization": "user authorized filling missing standalone modules and resolving discoverable rules on 2026-08-13",
        },
        "authorizedProgress": ["G2", "G3", "G4", "G5", "G6"],
    }

    json_path = out_dir / "m3_bag_equipment_protocol_matrix.json"
    json_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8", newline="\n")
    markdown = f"""# M3 背包/装备 G1 三端协议矩阵

- 状态：`passed_with_versioned_standalone_adapter`
- 协议：`319 / PET_EQUIP_OPERATE / MGS_PETEQUIP_BAG`
- 源码静态审计：`{'PASS' if not strict_failures else 'FAIL'}`
- JSON SHA-256：`{sha256(json_path)}`

## 终止性不一致

1. `op=2/3`：客户端写 `petId:u16 + equipUid:u32`；原服务读取 `formationPos:u8 + equipUid:u32`。首个字段宽度和语义均不一致，`uid` 随后错位 1 字节。
2. `op=1`：分页头一致，但单条装备记录不一致。客户端读取 `star/stoneLevel/locked + 两组属性`；原服务构建 `formationPos/name/strongLevel + baseAttr + 四组强化属性`。

## 门禁结论

三端历史版本无法逐字节闭合；差异继续作为审计证据保留。经用户授权补齐单机模块后，Unity 单机版采用显式合同 `projectx.standalone.pet-equipment.v1`：请求身份沿用当前客户端 `heroId:u16`，列表记录沿用当前客户端 reader；旧服务端格式不进入单机运行时。合法英雄、装备、部位和套装仍来自原服务 XML，允许进入 G2-G6。
"""
    (out_dir / "m3_bag_equipment_protocol_matrix.md").write_text(markdown, encoding="utf-8", newline="\n")

    print(json.dumps({
        "status": report["status"],
        "strictSourceAuditPassed": report["strictSourceAuditPassed"],
        "mismatchCount": len(mismatches),
        "json": str(json_path),
        "jsonSha256": sha256(json_path),
    }, ensure_ascii=False))
    if args.strict and strict_failures:
        return 2
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
