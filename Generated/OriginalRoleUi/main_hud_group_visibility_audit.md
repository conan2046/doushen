# Main HUD group visibility audit

Source: `client/ProjectX/src/View/MainUI.lua` (read-only), SHA-256 `7D99420F6D99B61C1EBD3028137AA363308BD036F10E7D89E5AE6D77733BE175`.

| Node | Source control | Standalone disposition |
|---|---|---|
| ButtonGroup1 | Function table; rank icon and auto icon also have runtime state | Apply function conditions, then standalone scope filter; ranking and arena excluded |
| ButtonGroup2 | Recharge/activity/fund timers and server state | Entire group excluded by user |
| ButtonGroup3 | Function table; scene can override guild/cross-server | Apply function conditions; guild and cross-server excluded |
| ButtonGroup4 | Function table; wing/artifact conditions include owned-item state | Apply level/inventory conditions; flowers social entry excluded |
| ButtonGroup5 | Scene, faction membership, faction war and copy state | Hidden on normal standalone map; never evaluated as a function-table group |
| ButtonGroup6/btn_wanfa | Function table | Apply function 270 level condition |
| ButtonGroup6/btn_kunlunshan | Dynamic FastActDelegate clone driven by OpenedActData/time | Hidden without a standalone activity service; source template is not data |
| ButtonGroup7 | Paid/timed/SDK activity states | Entire group excluded by user |
| ButtonGroup8 | Function table plus scene overrides | Apply function conditions and standalone scope filter |
| ShortcutButtonGroup/Mail | New/delete-mail events | Hidden without a local mail state; not function-table driven |
| ShortcutButtonGroup/Team | Team application event | Permanently excluded from standalone |
| ShortcutButtonGroup/tishi | Faction invitation list | Hidden; faction state excluded |
| ShortcutButtonGroup/tisheng | Source branch disabled and initialized hidden | Hidden |
| BuffList/WoldLevel | Dynamic buffer list; world level, paid buffs and team member count | Hidden; team/world/paid states excluded, and template never shown as data |
| Panel_QuestAndTeam | Quest/team data | Entire panel excluded by user |
| xingongneng | Novice preview state | Entire node excluded by user |
| btn_item | No `MainUI.lua` runtime reference | Hide dormant imported template; never present it as a real item state |

Evaluation order is fixed: `standalone scope -> source controller type -> source conditions/state`. A state-driven icon is never enabled by a level-table row.
