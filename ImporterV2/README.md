# Cocos UI Importer V2

Goal: migrate Cocos2d-x CSB UI from the canonical client source `../client/ProjectX/res` to Unity 2022 prefabs with high visual fidelity.

## Current Rule

Do not decode CSB layout by guessing fields first. CSB is FlatBuffers binary. The first reliable baseline must be a Cocos runtime node dump.

## Pipeline

```text
client/ProjectX/res
  -> offline asset scan
  -> atlas frame index
  -> Cocos runtime node dump
  -> normalized UI IR
  -> Unity prefab generation
  -> screenshot compare
```

## Generated Files

- `Generated/CocosUi/asset_index.json`: PNG and plist atlas index.
- `Generated/CocosUi/csb_scan.json`: CSB string/resource scan.
- `Generated/CocosUi/asset_scan_report.md`: compact report.

## Full Batch

The production path processes all 232 CSBs in `client/ProjectX/res/csd`.

```powershell
& unity_game/run_scan_assets.ps1
& unity_game/run_cocos_ui_dump.ps1 -All -Seconds 180
python unity_game/ImporterV2/tools/build_ui_ir.py
python unity_game/ImporterV2/tools/prepare_unity_ui_assets.py --res-root client/ProjectX/res
```

Then run these Unity menu items:

- `ProjectX/Cocos UI Importer V2/Build First Batch Prefabs` (historical name; now builds every dump in the folder).
- `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`.

The dump runner writes to a staging directory and only replaces the accepted dump set when every requested CSB succeeds.

## Historical First Batch Whitelist

The first single-player UI migration batch is defined in:

- `ImporterV2/config/first_batch_ui_whitelist.json`

It covers the main HUD plus the first 16 checked modules:

- Main UI, task tracking, rank, arena, hang-up, realm, Dou Shen path, welfare.
- Artifact, mount, title, bag, settings, forge, recruit/draw, hero, skill.

Use `unity_game/run_cocos_ui_dump.ps1 -Whitelist <path>` only when a targeted regression subset is required.

## Map Resources

```powershell
python unity_game/ImporterV2/tools/migrate_cocos_maps.py
```

This copies every existing legacy JPG and `.map` byte-for-byte from `client/ProjectX/res`, writes `Assets/ProjectX/Migration/Data/Maps/map_catalog.json`, and validates the `map_size.dat` 1024-pixel slice contract plus the C++ block/shelter layout. In Unity run:

- `ProjectX/Cocos Map/Import And Verify All`
- `ProjectX/Cocos Map/Build Map11 Migration Preview`

## High-Risk Fidelity Items

- Position, anchor and parent-space conversion.
- Widget percent layout and screen adaptation.
- Plist rotated/trimmed frame handling.
- Scale9 capInsets.
- Label font, outline and shadow.
- Button normal/pressed/disabled state.
- ScrollView/ListView clipping and content size.
- Color/opacity cascade.
- Local z-order and sibling order.
- Timeline animation.
