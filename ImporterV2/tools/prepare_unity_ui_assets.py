#!/usr/bin/env python3
import argparse
import hashlib
import json
import shutil
from pathlib import Path

from PIL import Image


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def write_json(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")


def norm_path(value):
    if not value:
        return ""
    return str(value).replace("\\", "/")


def rel_to_root(path, root):
    path = Path(path)
    try:
        return path.resolve().relative_to(root.resolve()).as_posix()
    except Exception:
        value = norm_path(path)
        # Runtime dumps are produced by the native simulator, so an asset below
        # client/ProjectX/res can be reported through its simulator mirror.  The
        # atlas index, however, always uses paths relative to the canonical res
        # root.  Normalize both spellings to the same key before matching rects.
        lower_value = value.lower()
        for marker in (
            "/client/projectx/simulator/win32/res/",
            "/client/projectx/res/",
            "/steam_game/game/res/",
        ):
            marker_index = lower_value.find(marker)
            if marker_index >= 0:
                return value[marker_index + len(marker):]
        return value


def safe_asset_name(value):
    value = norm_path(value)
    for ch in '<>:"|?*':
        value = value.replace(ch, "_")
    return value


def compact_asset_name(value):
    value = norm_path(value)
    path = Path(value)
    suffix = path.suffix or ".png"
    stem = safe_asset_name(path.stem).replace("/", "_")
    digest = hashlib.sha1(value.encode("utf-8")).hexdigest()[:12]
    return f"{stem}__{digest}{suffix}"


def atlas_group(frame_record):
    atlas = norm_path(frame_record.get("atlas"))
    return safe_asset_name(Path(atlas).stem) if atlas else "RuntimeFrames"


def round_rect(rect):
    if not rect:
        return None
    return (
        int(round(rect.get("x", 0))),
        int(round(rect.get("y", 0))),
        int(round(rect.get("w", 0))),
        int(round(rect.get("h", 0))),
    )


def rect_key(texture_rel, rect, rotated):
    if not texture_rel or not rect:
        return ""
    x, y, w, h = round_rect(rect)
    return f"{texture_rel}|{x}|{y}|{w}|{h}|{1 if rotated else 0}"


def border_key(border):
    return f"{border[0]}|{border[1]}|{border[2]}|{border[3]}"


def safe_border_suffix(border):
    return f"__b{border[0]}_{border[1]}_{border[2]}_{border[3]}"


def to_unity_border(renderer, cap_insets):
    if not renderer or not cap_insets:
        return None
    if cap_insets.get("w", 0) <= 0 or cap_insets.get("h", 0) <= 0:
        return None

    sprite_frame = renderer.get("spriteFrame") or {}
    original_size = sprite_frame.get("originalSize") or {}
    content_size = renderer.get("contentSize") or {}
    source_w = float(original_size.get("w") or content_size.get("w") or 0)
    source_h = float(original_size.get("h") or content_size.get("h") or 0)
    source_w = max(source_w, float(cap_insets.get("x", 0) + cap_insets.get("w", 0)))
    source_h = max(source_h, float(cap_insets.get("y", 0) + cap_insets.get("h", 0)))

    left = max(0, int(round(cap_insets.get("x", 0))))
    bottom = max(0, int(round(cap_insets.get("y", 0))))
    right = max(0, int(round(source_w - cap_insets.get("x", 0) - cap_insets.get("w", 0))))
    top = max(0, int(round(source_h - cap_insets.get("y", 0) - cap_insets.get("h", 0))))
    if left == 0 and bottom == 0 and right == 0 and top == 0:
        return None
    return (left, bottom, right, top)


def collect_renderers(node, out):
    resources = node.get("resources") or {}
    for key in ("renderer", "normal", "pressed", "disabled"):
        item = resources.get(key)
        if isinstance(item, dict):
            out.append(item)
    for child in node.get("children") or []:
        collect_renderers(child, out)


def build_frame_lookup(asset_index):
    frames_by_key = {}
    frames_by_texture = {}
    for atlas in asset_index.get("atlases", []):
        texture = norm_path(atlas.get("texture"))
        if not texture:
            continue
        frames_by_texture.setdefault(texture, [])
        for frame_name, entry in sorted((atlas.get("frames") or {}).items()):
            frame = entry.get("frame")
            rotated = bool(entry.get("rotated", False))
            key = rect_key(texture, frame, rotated)
            record = {
                "key": key,
                "frameName": frame_name,
                "atlas": norm_path(entry.get("atlas")),
                "texture": texture,
                "frame": frame,
                "offset": entry.get("offset"),
                "sourceSize": entry.get("sourceSize"),
                "rotated": rotated,
            }
            frames_by_key[key] = record
            frames_by_texture[texture].append(record)
    return frames_by_key, frames_by_texture


def find_used_resources(dump_dir, res_root, frames_by_key, frames_by_texture):
    used_frame_keys = set()
    used_direct_textures = set()
    unresolved = []
    texture_sizes = {}
    for dump_path in sorted(dump_dir.glob("ui_dump_*.json")):
        if dump_path.name == "ui_dump_summary.lua.txt":
            continue
        dump = read_json(dump_path)
        renderers = []
        collect_renderers(dump.get("root") or {}, renderers)
        for renderer in renderers:
            texture = renderer.get("texture")
            texture_rel = rel_to_root(texture, res_root) if texture else ""
            sprite_frame = renderer.get("spriteFrame") or {}
            frame_rect = sprite_frame.get("rect")
            rotated = bool(sprite_frame.get("rotated", False))
            key = rect_key(texture_rel, frame_rect, rotated)
            if frame_rect:
                _, _, frame_w, frame_h = round_rect(frame_rect)
                if frame_w <= 0 or frame_h <= 0:
                    key = ""
            if key and key in frames_by_key:
                used_frame_keys.add(key)
            elif key and frame_rect:
                # Cocos may expose a SpriteFrame over a plain PNG without a
                # plist (notably the default LoadingBar texture). If the rect
                # is smaller than the actual texture, it is still a real crop
                # and must not be copied as a whole-sheet/direct Sprite.
                texture_path = res_root / texture_rel
                if texture_path.exists():
                    if texture_rel not in texture_sizes:
                        with Image.open(texture_path) as texture_image:
                            texture_sizes[texture_rel] = texture_image.size
                    texture_w, texture_h = texture_sizes[texture_rel]
                    x, y, w, h = round_rect(frame_rect)
                    packed_w, packed_h = (h, w) if rotated else (w, h)
                    is_full_texture = x == 0 and y == 0 and packed_w == texture_w and packed_h == texture_h
                    if not is_full_texture:
                        sprite_frame = renderer.get("spriteFrame") or {}
                        original_size = sprite_frame.get("originalSize") or {}
                        offset = sprite_frame.get("offset") or {}
                        suffix = Path(texture_rel).suffix or ".png"
                        frame_name = (
                            "RuntimeFrames/" + Path(texture_rel).stem +
                            f"__x{x}_y{y}_w{w}_h{h}_r{1 if rotated else 0}{suffix}"
                        )
                        record = {
                            "key": key,
                            "frameName": frame_name,
                            "atlas": "",
                            "texture": texture_rel,
                            "frame": frame_rect,
                            "offset": {"x": offset.get("x", 0), "y": offset.get("y", 0)},
                            "sourceSize": {
                                "x": original_size.get("w", w),
                                "y": original_size.get("h", h),
                            },
                            "rotated": rotated,
                        }
                        frames_by_key[key] = record
                        frames_by_texture.setdefault(texture_rel, []).append(record)
                        used_frame_keys.add(key)
                    else:
                        used_direct_textures.add(texture_rel)
                else:
                    unresolved.append({
                        "dump": dump_path.name,
                        "texture": texture_rel,
                        "rect": frame_rect,
                        "rotated": rotated,
                    })
            elif texture_rel:
                used_direct_textures.add(texture_rel)
                if frame_rect and texture_rel in frames_by_texture:
                    unresolved.append({
                        "dump": dump_path.name,
                        "texture": texture_rel,
                        "rect": frame_rect,
                        "rotated": rotated,
                    })
    return used_frame_keys, used_direct_textures, unresolved


def collect_scale9_usages(dump_dir, res_root, frames_by_key, stretch_policies):
    usages = {}
    policy_by_node = {
        (rule.get("source", ""), rule.get("nodePath", "")): rule
        for rule in stretch_policies.get("rules", [])
        if rule.get("mode") == "sliced"
    }

    def add_usage(renderer, cap_insets):
        texture = renderer.get("texture") if isinstance(renderer, dict) else ""
        texture_rel = rel_to_root(texture, res_root) if texture else ""
        sprite_frame = renderer.get("spriteFrame") or {}
        frame_rect = sprite_frame.get("rect")
        rotated = bool(sprite_frame.get("rotated", False))
        key = rect_key(texture_rel, frame_rect, rotated)
        border = to_unity_border(renderer, cap_insets)
        if not border:
            return
        if key and key in frames_by_key:
            usages.setdefault(("sprite", key), set()).add(border)
        elif texture_rel:
            usages.setdefault(("direct", texture_rel), set()).add(border)

    def walk(node, source):
        resources = node.get("resources") or {}
        if resources.get("scale9Enabled"):
            for renderer_key, cap_key in (
                ("renderer", "capInsets"),
                ("normal", "normalCapInsets"),
                ("pressed", "pressedCapInsets"),
                ("disabled", "disabledCapInsets"),
            ):
                renderer = resources.get(renderer_key)
                cap_insets = resources.get(cap_key)
                if isinstance(renderer, dict) and isinstance(cap_insets, dict):
                    add_usage(renderer, cap_insets)
        policy = policy_by_node.get((source, node.get("path", "")))
        if policy:
            renderer = resources.get("renderer")
            cap_insets = policy.get("capInsets")
            if isinstance(renderer, dict) and isinstance(cap_insets, dict):
                add_usage(renderer, cap_insets)
        for child in node.get("children") or []:
            walk(child, source)

    for dump_path in sorted(dump_dir.glob("ui_dump_*.json")):
        if dump_path.name == "ui_dump_summary.lua.txt":
            continue
        dump = read_json(dump_path)
        walk(dump.get("root") or {}, dump.get("source", ""))
    return usages


def extract_frame(res_root, frame_record, out_path):
    atlas_path = res_root / frame_record["texture"]
    img = Image.open(atlas_path).convert("RGBA")
    x, y, w, h = round_rect(frame_record["frame"])
    rotated = bool(frame_record.get("rotated"))
    packed_w, packed_h = (h, w) if rotated else (w, h)
    crop = img.crop((x, y, x + packed_w, y + packed_h))
    if rotated:
        crop = crop.rotate(90, expand=True)

    source_size = frame_record.get("sourceSize") or {}
    source_w = int(round(source_size.get("x", crop.width)))
    source_h = int(round(source_size.get("y", crop.height)))
    source_w = max(source_w, crop.width, 1)
    source_h = max(source_h, crop.height, 1)

    offset = frame_record.get("offset") or {}
    offset_x = int(round(offset.get("x", 0)))
    offset_y = int(round(offset.get("y", 0)))
    dest_x = int(round((source_w - crop.width) / 2 + offset_x))
    dest_y = int(round((source_h - crop.height) / 2 - offset_y))
    canvas = Image.new("RGBA", (source_w, source_h), (0, 0, 0, 0))
    canvas.alpha_composite(crop, (dest_x, dest_y))
    out_path.parent.mkdir(parents=True, exist_ok=True)
    canvas.save(out_path)


def copy_texture(res_root, texture_rel, out_path):
    src = res_root / texture_rel
    if not src.exists():
        return False
    out_path.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(src, out_path)
    return True


def copy_variant(src_path, out_path):
    out_path.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(src_path, out_path)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--res-root", default="client/ProjectX/res")
    ap.add_argument("--asset-index", default="unity_game/Generated/CocosUi/asset_index.json")
    ap.add_argument("--dump-dir", default="unity_game/Generated/CocosUi/Dumps")
    ap.add_argument("--unity-assets", default="unity_game/game/kapai/Assets/ProjectX/CocosAssets")
    ap.add_argument("--out-index", default="unity_game/game/kapai/Assets/ProjectX/CocosAssets/cocos_sprite_index.json")
    ap.add_argument("--stretch-policies", default="unity_game/ImporterV2/config/cocos_ui_stretch_policies.json")
    args = ap.parse_args()

    cwd = Path.cwd()
    res_root = (cwd / args.res_root).resolve()
    asset_index = read_json((cwd / args.asset_index).resolve())
    dump_dir = (cwd / args.dump_dir).resolve()
    unity_assets = (cwd / args.unity_assets).resolve()
    out_index = (cwd / args.out_index).resolve()
    stretch_policies = read_json((cwd / args.stretch_policies).resolve())
    unity_project = (cwd / "unity_game/game/kapai").resolve()

    frames_by_key, frames_by_texture = build_frame_lookup(asset_index)
    used_frame_keys, used_direct_textures, unresolved = find_used_resources(dump_dir, res_root, frames_by_key, frames_by_texture)
    scale9_usages = collect_scale9_usages(dump_dir, res_root, frames_by_key, stretch_policies)

    sprites = []
    sprite_outputs = {}
    used_atlas_textures = set()
    for key in sorted(used_frame_keys):
        frame_record = frames_by_key[key]
        used_atlas_textures.add(frame_record["texture"])
        sprite_rel = (
            "Images/AtlasFrames/" + atlas_group(frame_record) + "/" +
            compact_asset_name(frame_record["frameName"])
        )
        out_path = unity_assets / sprite_rel
        extract_frame(res_root, frame_record, out_path)
        asset_path = out_path.resolve().relative_to(unity_project).as_posix()
        sprite_outputs[key] = out_path
        sprites.append({
            **frame_record,
            "assetPath": asset_path,
        })

    direct_textures = []
    direct_outputs = {}
    for texture_rel in sorted(used_direct_textures - used_atlas_textures):
        out_path = unity_assets / "Images" / "Direct" / compact_asset_name(texture_rel)
        if copy_texture(res_root, texture_rel, out_path):
            direct_outputs[texture_rel] = out_path
            direct_textures.append({
                "texture": texture_rel,
                "assetPath": out_path.resolve().relative_to(unity_project).as_posix(),
            })

    scale9_sprites = []
    for usage_key, borders in sorted(scale9_usages.items()):
        kind, value = usage_key
        if kind == "sprite":
            source_path = sprite_outputs.get(value)
            frame_record = frames_by_key.get(value)
            if not source_path or not frame_record:
                continue
            base_name = compact_asset_name(frame_record["frameName"])
            stem = str(Path(base_name).with_suffix(""))
            suffix = Path(base_name).suffix or ".png"
            for border in sorted(borders):
                out_path = unity_assets / "Images" / "Scale9" / "AtlasFrames" / atlas_group(frame_record) / f"{stem}{safe_border_suffix(border)}{suffix}"
                copy_variant(source_path, out_path)
                scale9_sprites.append({
                    "key": value,
                    "borderKey": border_key(border),
                    "border": {"x": border[0], "y": border[1], "z": border[2], "w": border[3]},
                    "assetPath": out_path.resolve().relative_to(unity_project).as_posix(),
                })
        else:
            source_path = direct_outputs.get(value)
            if not source_path:
                src = res_root / value
                if src.exists():
                    source_path = src
                else:
                    continue
            compact_texture = compact_asset_name(value)
            stem = str(Path(compact_texture).with_suffix(""))
            suffix = Path(compact_texture).suffix or ".png"
            for border in sorted(borders):
                out_path = unity_assets / "Images" / "Scale9" / "Direct" / f"{stem}{safe_border_suffix(border)}{suffix}"
                copy_variant(source_path, out_path)
                scale9_sprites.append({
                    "texture": value,
                    "borderKey": border_key(border),
                    "border": {"x": border[0], "y": border[1], "z": border[2], "w": border[3]},
                    "assetPath": out_path.resolve().relative_to(unity_project).as_posix(),
                })

    doc = {
        "resRoot": str(res_root),
        "spriteCount": len(sprites),
        "directTextureCount": len(direct_textures),
        "scale9SpriteCount": len(scale9_sprites),
        "unresolvedCount": len(unresolved),
        "sprites": sprites,
        "directTextures": direct_textures,
        "scale9Sprites": scale9_sprites,
        "unresolved": unresolved[:200],
    }
    write_json(out_index, doc)
    print("sprites", len(sprites))
    print("directTextures", len(direct_textures))
    print("scale9Sprites", len(scale9_sprites))
    print("unresolved", len(unresolved))
    print("wrote", out_index)


if __name__ == "__main__":
    main()
