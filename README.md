# Unity Game Workspace

This folder is reserved for Unity migration work. Create the Unity 2022 project under `game`.

## Core Runtime Principle

- The standalone Unity version uses **xLua to execute reusable original Lua**.
- C# provides the Cocos compatibility API, Unity engine bridge, and standalone local services.
- Cocos Lua APIs such as `cc`, `ccui`, `CSLoader`, node lookup, clone, addChild, actions, scheduling, and events are mapped to Unity-owned implementations as needed.
- Do not embed the complete Cocos engine into Unity, and do not rewrite reusable Lua wholesale into C# merely for migration convenience.
- Protocol/server dependencies are replaced behind explicit local-service interfaces; unsupported behavior remains frozen until its source semantics and standalone rules are proven.
- Original Cocos source remains read-only. Lua packaging into Unity must use a separately authorized, auditable import pipeline rather than ad-hoc copies into `Assets`.

## Source Of Truth

- Original Cocos frontend source and behavior evidence: `../client/ProjectX` (read-only)
- Existing standalone data may be used only through explicitly authorized import/service boundaries; it is not the frontend migration source of truth.
- Generated migration data: `Generated/CocosUi`
- Unity project root: `game`

## Importer V2 Direction

1. Scan Cocos resources and plist atlases offline.
2. Dump exact Cocos runtime node trees from the current Cocos2d-x client.
3. Generate Unity prefabs from the runtime dump plus atlas metadata.
4. Attach Cocos path/tag/actionTag binding data to each generated prefab.
5. Compare screenshots before bulk migration.

Do not use the old Git Unity `Resources` folder as the asset source.

## Standalone Data Preparation

- Repeatable static inventory: `ImporterV2/tools/build_standalone_dependency_inventory.py`
- Feature/protocol/config reports: `Generated/StandalonePreparation`
- Unity-owned authoring, schema, profile, validation and publish layout: `DataPipeline/README.md`
- `steam_game` is an evolving read-only snapshot for comparison, never a direct Unity runtime dependency.
- Legacy XML/JSON/DAT generators are evidence inputs only; do not execute or copy their outputs into Unity outside the gated data pipeline.

## Standalone Acceptance Bot

- Registry and contract: `AcceptanceBot/README.md` and `game/kapai/Assets/StreamingAssets/ProjectX/AcceptanceBot/registry.json`.
- Static gate: `python AcceptanceBot/Tools/audit_standalone_acceptance_bot.py --workspace D:\xuancai\Project-kapai --strict`.
- Build-only Unity entry: `ProjectX/Standalone Acceptance Bot/Build M3 Player Bot`.
- Two-process Player acceptance: `python AcceptanceBot/Tools/run_standalone_acceptance_bot.py --workspace D:\xuancai\Project-kapai --strict`.
- The Bot uses a fixed local build path and a non-Development Player. It requires no network access and should not trigger a Windows Firewall permission prompt.
- Scenarios must use real semantic actions, fixture snapshot/restore, exact SHA assertions and residual-zero checks. Placeholder IDs/positions, empty responses and fabricated business data are forbidden.
