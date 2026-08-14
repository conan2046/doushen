#!/usr/bin/env python3
"""Import pinned xLua runtime and explicitly allowlisted original Lua modules."""

from __future__ import annotations

import argparse
import hashlib
import json
import shutil
import subprocess
import tarfile
from datetime import datetime, timezone
from pathlib import Path


XLUA_TAG = "v2.1.16"
XLUA_COMMIT = "e961a93675468fb402acbe34e42d4f559c89fc46"
PLUGIN_ARCHIVE = "luajit_v2.1.16.tgz"
PLUGIN_SHA256 = "214F8F98F29111D965B5A544EC5F6EF66199EF647E62702A418E140D1513ECF1"
SOURCE_URL = "https://github.com/Tencent/xLua.git"
PLUGIN_URL = "https://github.com/Tencent/xLua/releases/download/v2.1.16/luajit_v2.1.16.tgz"
ORIGINAL_LUA = (
    ("View.WelfareActivity.ReceiveTiliUI", Path("View/WelfareActivity/ReceiveTiliUI.lua")),
    ("View.FuBenMap.DailyFuBenUI", Path("View/FuBenMap/DailyFuBenUI.lua")),
    ("View.KaPaiPet.PetBagFragmentSubUI", Path("View/KaPaiPet/PetBagFragmentSubUI.lua")),
    ("View.Social.MasterUI", Path("View/Social/MasterUI.lua")),
    ("View.tmp.CultivateJiBanUI", Path("View/tmp/CultivateJiBanUI.lua")),
    ("View.Activity.LunDaoTaskDelegate", Path("View/Activity/LunDaoTaskDelegate.lua")),
    ("View.TouchUI", Path("View/TouchUI.lua")),
    ("View.Pet.PetUIDef", Path("View/Pet/PetUIDef.lua")),
    ("View.Pet.PetEquipSubUI", Path("View/Pet/PetEquipSubUI.lua")),
    ("View.Role.RoleMainUI", Path("View/Role/RoleMainUI.lua")),
    ("View.Role.RoleAttrUI", Path("View/Role/RoleAttrUI.lua")),
    ("View.Role.RoleBagUI", Path("View/Role/RoleBagUI.lua")),
    ("View.Role.RoleSynthesisUI", Path("View/Role/RoleSynthesisUI.lua")),
    ("View.Role.RoleResolve", Path("View/Role/RoleResolve.lua")),
    ("View.Role.PetEquipResolveUI", Path("View/Role/PetEquipResolveUI.lua")),
    ("View.Common.ItemInfoUI", Path("View/Common/ItemInfoUI.lua")),
    ("View.Common.InputNumUI", Path("View/Common/InputNumUI.lua")),
    ("View.Shop.ShopDef", Path("View/Shop/ShopDef.lua")),
    ("View.Global.ItemCellUI", Path("View/Global/ItemCellUI.lua")),
)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def copy_verified(source: Path, destination: Path, entries: list[dict], kind: str) -> None:
    source_hash = sha256(source)
    if destination.exists() and sha256(destination) != source_hash:
        raise RuntimeError(f"refusing to overwrite drifted destination: {destination}")
    destination.parent.mkdir(parents=True, exist_ok=True)
    if not destination.exists():
        shutil.copy2(source, destination)
    destination_hash = sha256(destination)
    if destination_hash != source_hash:
        raise RuntimeError(f"copy verification failed: {source} -> {destination}")
    entries.append({
        "kind": kind,
        "source": str(source),
        "destination": str(destination),
        "source_sha256": source_hash,
        "destination_sha256": destination_hash,
        "copy_verified": True,
        "bytes": destination.stat().st_size,
    })


def git_head(source_root: Path, git_exe: Path) -> str:
    result = subprocess.run(
        [str(git_exe), "-C", str(source_root), "rev-parse", "HEAD"],
        check=True,
        capture_output=True,
        text=True,
        encoding="utf-8",
    )
    return result.stdout.strip()


def safe_extract(archive: Path, output: Path) -> None:
    output.mkdir(parents=True, exist_ok=True)
    resolved = output.resolve()
    with tarfile.open(archive, "r:gz") as bundle:
        for member in bundle.getmembers():
            target = (output / member.name).resolve()
            if target != resolved and resolved not in target.parents:
                raise RuntimeError(f"unsafe archive path: {member.name}")
        bundle.extractall(output)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--workspace", required=True, type=Path)
    parser.add_argument("--xlua-source", required=True, type=Path)
    parser.add_argument("--plugin-archive", required=True, type=Path)
    parser.add_argument(
        "--git",
        type=Path,
        default=Path(r"C:\Program Files\Git\cmd\git.exe"),
    )
    args = parser.parse_args()

    workspace = args.workspace.resolve()
    source_root = args.xlua_source.resolve()
    plugin_archive = args.plugin_archive.resolve()
    unity_root = workspace / "unity_game/game/kapai"
    assets_root = unity_root / "Assets"
    client_lua_root = workspace / "client/ProjectX/src"
    manifest_root = workspace / "unity_game/Generated/LuaCompatibility/Import"
    staging = workspace / "unity_game/.local/xlua/plugin-extracted-v2.1.16"

    if git_head(source_root, args.git) != XLUA_COMMIT:
        raise RuntimeError("xLua source commit mismatch")
    if sha256(plugin_archive) != PLUGIN_SHA256:
        raise RuntimeError("xLua native plugin archive SHA-256 mismatch")
    for _, relative in ORIGINAL_LUA:
        if not (client_lua_root / relative).is_file():
            raise RuntimeError(f"allowlisted original Lua missing: {client_lua_root / relative}")

    entries: list[dict] = []
    xlua_assets = source_root / "Assets/XLua"
    include_roots = [xlua_assets / "Src", xlua_assets / "Resources"]
    include_files = [
        xlua_assets / "Src.meta",
        xlua_assets / "Resources.meta",
        xlua_assets / "CHANGELOG.txt",
        xlua_assets / "CHANGELOG.txt.meta",
        source_root / "LICENSE.TXT",
    ]
    for include_root in include_roots:
        for source in sorted(path for path in include_root.rglob("*") if path.is_file()):
            relative = source.relative_to(xlua_assets)
            copy_verified(source, assets_root / "XLua" / relative, entries, "xlua-source")
    for source in include_files:
        name = "LICENSE.TXT" if source.name == "LICENSE.TXT" else source.name
        copy_verified(source, assets_root / "XLua" / name, entries, "xlua-license-or-metadata")

    safe_extract(plugin_archive, staging)
    for source in sorted(path for path in (staging / "Plugins").rglob("*") if path.is_file()):
        relative = source.relative_to(staging / "Plugins")
        copy_verified(source, assets_root / "Plugins" / relative, entries, "xlua-native-plugin")

    original_allowlist = []
    for module, relative in ORIGINAL_LUA:
        source = client_lua_root / relative
        destination = (
            assets_root / "ProjectX/Lua/Resources/ProjectXLua"
            / relative.parent / f"{relative.name}.txt"
        )
        copy_verified(source, destination, entries, "original-lua-allowlist")
        original_allowlist.append({
            "module": module,
            "source": str(relative.as_posix()),
            "source_sha256": sha256(source),
            "destination": str(destination.relative_to(unity_root).as_posix()),
        })

    manifest_root.mkdir(parents=True, exist_ok=True)
    manifest = {
        "schema": "projectx-xlua-import-manifest-v2",
        "generated_at": datetime.now(timezone.utc).astimezone().isoformat(timespec="seconds"),
        "xlua": {
            "repository": SOURCE_URL,
            "tag": XLUA_TAG,
            "commit": XLUA_COMMIT,
            "runtime": "LuaJIT 2.1 compatible xLua plugin bundle",
            "plugin_url": PLUGIN_URL,
            "plugin_archive": PLUGIN_ARCHIVE,
            "plugin_archive_sha256": PLUGIN_SHA256,
            "license": "MIT; bundled third-party notices retained in Assets/XLua/LICENSE.TXT",
        },
        "original_lua_allowlist": original_allowlist,
        "files": entries,
    }
    manifest_path = manifest_root / "projectx_xlua_import_manifest.json"
    manifest_path.write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({
        "manifest": str(manifest_path),
        "manifest_sha256": sha256(manifest_path),
        "files": len(entries),
        "xlua_source_files": sum(item["kind"] == "xlua-source" for item in entries),
        "native_plugins": sum(item["kind"] == "xlua-native-plugin" for item in entries),
        "original_lua_files": sum(item["kind"] == "original-lua-allowlist" for item in entries),
    }, ensure_ascii=False, indent=2))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
