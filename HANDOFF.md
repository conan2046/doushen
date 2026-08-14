# Unity 迁移交接

更新时间：2026-08-13

## 工作区边界

- Unity 项目：`unity_game/game/kapai`
- Cocos 原版前端表现资源源：`client/ProjectX/res`；本轮 CSB、地图图片和地图阻挡均以此为唯一真值。
- `steam_game/game` 仅保留既有单机数据接入，不作为全量前端资源迁移依据；Unity 侧不修改该目录。
- Unity 生成数据与验收证据：`unity_game/Generated/CocosUi`、`unity_game/Generated/CocosAni`、`unity_game/Generated/CocosMap`

## 项目基础架构原则（已确认）

- Unity 单机版采用 **xLua 运行可复用的原 Lua，C# 模拟 Cocos API 并承载 Unity 引擎桥接与单机本地服务**。
- 不把完整 Cocos 引擎嵌入 Unity；不因迁移方便把可复用 Lua 整体改写为 C#。只有 C++ 导出对象、引擎能力或无法兼容且确有必要的模块，才依据真实源码语义实现 C# 等价层。
- `cc`、`ccui`、`CSLoader`、节点查询、clone/addChild、Action、Scheduler、消息/事件等按实际 Lua 调用面逐项建立 Unity-owned 兼容接口；Unity helper 必须对 Lua 原节点视图隐藏。
- 原 Lua/配置/公式/流程逻辑优先复用；协议与服务器依赖通过明确的本地 Service 边界替换，存档由 Unity 单机层管理并向 Lua 暴露稳定接口。不得用临时假数据掩盖未完成的业务单机化。
- `client/ProjectX` 始终只读。将 Lua 打包进 Unity 必须另开阶段，使用可审计的导入清单、来源 SHA 和独立验收，不允许临时散拷到 `Assets`。
- 本原则是后续单机架构方向，不自动解除当前任务的读取/执行边界；引入 xLua、复制或执行 Lua、接入本地业务数据和存档均须在对应新阶段明确授权并从新门禁开始。

## 已完成

- Unity `2022.3.62f3c1` 与 MCP HTTP Bridge 已验证。
- 全量 `232/232` 个 CSB 已由原 Cocos 运行时成功加载并生成 Unity Prefab：节点 `12177/12177`、资源 `1980/1980`、Sprite `5162/5162`、按钮 Normal/Pressed/Disabled=`1214/1214、506/506、293/293`、九宫格 `2731/2731`、结构失败 `0`。
- 全量 CSB 三分辨率截图 `696/696`，验收错误 `0`；安全表现修复后警告由 `102` 降至 `58`，剩余全部为 Scale9 Border 压缩，等待节点级原生 Cocos 对照后再决定，不猜改 Border。
- 地图图片 `157/157`、阻挡文件 `42/42` 已从 `client/ProjectX/res` 按 SHA-256 字节一致迁移；运行切片 `154/154` 尺寸匹配，Map8额外 `07..09` 为原Cocos运行时不加载的遗留文件但仍完整保留。
- Unity 地图导入验证：图片 `157/157`、阻挡 `42/42`、失败 `0`；汇总可走格 `76158`、阻挡格 `73019`、遮挡点 `5216`。
- 源配置存在 Map26（`5120×2560`），但整个仓库没有 `map26_*.jpg`，未生成替代美术；该缺口记录在地图报告中。
- 新 Map11 迁移预览场景使用新目录的12切片拼接 `4000×2240`，Play Mode验证阻挡 `125×70`、可走 `4624`，Console项目错误/警告 `0`。
- 360 开启并配置项目白名单后可以编译；本机实测 `360rp.exe` 仍会锁定 Bee DLL。串行重试仍失败时，先等待锁释放，将旧 `Assembly-CSharp-Editor*.dll/pdb` 编译缓存改名保留，再触发 Unity 重建；本轮已在 360 开启状态下通过，Console=`0`。
- 神将样例已接入真实单机存档 `steam_game/game/player_data.json`。
- 神将静态配置来自 `steam_game/game/res/JsonData/hero.json`。
- 已复制 `hero/Monster/NPC/Ride/shenqi/Skill/UI/Wings` 到 `Assets/StreamingAssets/ProjectX/CocosAnimations`：ANI `4639`、PNG `1576`，合计 `177.92 MB`。
- 已按原 C++ `ImodAnim.cpp` 还原 ANI：小端模块表、帧偏移/翻转、动作序列/持续值、30 FPS 与旧格式 duration=1 兼容。
- 全量解析 `4639/4639` ANI 成功：模块 `159770`、帧 `159770`、动作 `20048`、错误 `0`。
- 神将展示已由静态 Bust 改为 `Monster/btm{pic}_zd` 动画；女娲使用 `Monster/btm401_zd`。
- 左右按钮可循环切换三名上阵神将，并同步动画、姓名、等级、星级、战力、攻击、生命、物防、法防及配置描述。
- 神将验收：3 个分辨率主截图 + 2 个英雄切换截图 + 1 个动画第二帧截图，3 次交互检查，`0 error / 0 warning / 0 issue`。
- Play Mode 实测：ANI loaded=`true`，帧数据 `35`，自动播放从动作帧 `0` 推进到 `4`。
- Unity Console 最终检查：错误/警告 `0`。
- 已实现 `CocosModelAniPlayer` 五层组合：主角、武器特效、坐骑、翅膀、神器按原源码动作/朝向推进。
- 已解析 `mount_client.dat`：坐骑配置 `20` 条；样例使用职业 `Z`、画卷坐骑 `1`、翅膀 `1`、神器 `1`。
- 已还原朝向 ZOrder：向下 `Ride→Wing→Body→Artifact`；向左 `Ride→Body→Wing→Artifact`。
- 已撤销人工翅膀偏移与 Layout Profile 运行时控制：原 `ModelAni` 将 Body/Wing 加入同一 `ImodAnim`，共享 `(0,0)` 原点。
- 原组合编辑器已降级为只读源数据预览器；`AniModule` 是 PNG 图集裁剪帧，已从 Hierarchy 隐藏。
- 组合验收：五层 `5/5` 加载、3 张截图、Frame0/Frame4 哈希不同、报告 `0 error / 0 warning`；Unity Console error=`0`。
- 原调位 Inspector 与 Layout Profile 已废弃并清理；位置不允许覆盖 ANI/ModelAni 源数据。
- 只读预览入口：`ProjectX/Cocos ANI/Open Composite Source Preview`。
- 已按 `ImodAnim.cpp` 修正时钟：每个 ANI 使用文件最后一个 duration 字节，`1→5` 兼容后乘 `1/30` 秒，不再错误使用逐帧 duration。
- Body 与 Wing 使用同一时钟（存在 Wing 时采用最后追加的 Wing ANI 时长）；Ride、神器使用各自独立时钟。
- `ModelAni` 源码一致性门禁：资源路径、待机/跑动、八方向动作、水平翻转、Body/Weapon/Wing 原点、方向 ZOrder、五层时钟全部通过，矩阵 `16/16`、错误 `0`。

## 关键产物

- 功能 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/HeroCharacterScreen.prefab`
- 数据契约：`Assets/ProjectX/Migration/Runtime/SinglePlayerSaveData.cs`
- 神将控制器：`Assets/ProjectX/Migration/Runtime/HeroRosterController.cs`
- 神将界面：`Assets/ProjectX/Migration/Runtime/HeroCharacterScreen.cs`
- ANI 数据解析：`Assets/ProjectX/Migration/Runtime/CocosAniData.cs`
- ANI 播放器：`Assets/ProjectX/Migration/Runtime/CocosAniPlayer.cs`
- ANI 全量校验：`Assets/ProjectX/Migration/Editor/CocosAniMigrationVerifier.cs`
- 坐骑配置解析：`Assets/ProjectX/Migration/Runtime/CocosMountData.cs`
- 五层组合播放器：`Assets/ProjectX/Migration/Runtime/CocosModelAniPlayer.cs`
- 五层样例构建：`Assets/ProjectX/Migration/Editor/CocosCompositeAnimationBuilder.cs`
- 五层只读源数据预览：`Assets/ProjectX/Migration/Editor/CocosModelAniPlayerEditor.cs`
- ModelAni 源码验证器：`Assets/ProjectX/Migration/Editor/CocosModelAniSourceVerifier.cs`
- Cocos→Unity 源码规则表：`CocosModelAni_SOURCE_RULES.md`
- 五层样例 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/HeroRideWingArtifactSample.prefab`
- 五层验收报告：`Generated/CocosAni/Composite/composite_model_acceptance_report.json`
- ModelAni 源码一致性报告：`Generated/CocosAni/Composite/modelani_source_equivalence_report.json`
- 构建与验收：`Assets/ProjectX/Migration/Editor/CocosUiFeatureSampleBuilder.cs`
- 验收报告：`Generated/CocosUi/Acceptance/FeatureSamples/hero_character_screen_acceptance_report.json`
- ANI 报告：`Generated/CocosAni/ani_migration_report.json`
- 360 编译日志：`Generated/CocosUi/unity_whitelist_compile_gate.log`
- CSB全量结构报告：`Generated/CocosUi/unity_prefab_verify_report.json`
- CSB全量截图验收：`Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`
- 地图迁移目录：`Assets/ProjectX/Migration/Data/Maps`
- 地图资源目录与目录清单：`Assets/ProjectX/Migration/Data/Maps/map_catalog.json`
- 地图离线迁移报告：`Generated/CocosMap/map_migration_report.json`
- Unity地图导入报告：`Generated/CocosMap/unity_map_verify_report.json`
- Map11预览场景：`Assets/ProjectX/Migration/Scenes/CocosMap11MigrationPreview.unity`
- Map11 Play Mode证据：`Assets/ProjectX/Migration/Evidence/CocosMap/Map11_FullMigration_PlayMode.png`

## 下一步

1. 将 `CocosModelAniPlayer` 接入真实主角界面/地图角色节点，并由角色装备数据选择武器特效、坐骑、翅膀、神器 ID。
2. 为 `Skill/UI` 增加一次性播放、完成回调与多模块特效验收。
3. 将神将列表 Prefab 接入当前功能样例，显示三名真实英雄卡片并联动选中态。
4. 接入角色实际移动状态，验证待机/跑动切换及运行时八方向连续转向。

## 恢复入口

1. 打开 `unity_game/game/kapai`。
2. 启动 MCP：`ProjectX/MCP/Start HTTP For Current Session`。
3. 重建样例：`ProjectX/Cocos UI Importer V2/Build Hero Character Screen Sample`。
4. 全量校验 ANI：`ProjectX/Cocos ANI/Validate Copied ANI Resources`。
5. 重建五层样例：`ProjectX/Cocos ANI/Build Composite Model Sample`。
6. 运行源码门禁：`ProjectX/Cocos ANI/Verify ModelAni Source Equivalence`。
7. 查看两个验收报告及 `FeatureSamples/Screenshots`、`Generated/CocosAni/Composite/Screenshots`。

## 2026-08-11 主角地图节点接入

- 新增真实主角数据解析：只读 `steam_game/game/player_data.json` 与 `gm_data.json`。
- 当前实数解析结果：职业 `1`、武器槽 `5` 的装备 `5001`、WeaponEffectId `1`、坐骑 `3`、翅膀 `3`、神器 `1`。
- 原协议把武器 ID 与 `LightEffect` 分开；单机存档没有独立 `LightEffect`，解析器优先读取 `weaponEffectId/LightEffect`，缺失时使用已装备武器槽的 `type`，并在报告记录来源。
- 新增地图角色控制器 `CocosMainCharacterController`：提供待机/跑动切换、运行时八方向转向及连续演示入口。
- 新增 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MainCharacterMapRole.prefab`。
- 新增菜单：`ProjectX/Cocos ANI/Build Main Character Map Role`。
- 自动门禁：待机/跑动 × 八方向 `16/16`；Body/Weapon/Wing 同步时钟通过；Ride/Artifact 独立时钟通过；截图 `3/3`；报告 `0 error / 0 warning`。
- `mount_client.dat` 的 20 条真实坐骑配置全部 `isSameState != 0`，均验证跑动时选择 `zd`；数据集中没有 `isSameState == 0` 的坐骑，`pb` 分支按原 C++ `IsUseStandAni/GetRidePbAffix` 纯语义门禁验证，未伪造配置。
- 报告：`Generated/CocosAni/MainCharacter/main_character_integration_report.json`。
- 截图：`Generated/CocosAni/MainCharacter/Screenshots`。
- 重新运行原 `ModelAni` 源码一致性门禁：`16/16`、错误 `0`。
- Runtime/Editor DLL 时间戳均晚于本轮最新 C# 源码；最终 Unity Console `0 error / 0 warning`。

## 2026-08-11 地图移动表现层

- C++ 真值：`HeroNode.cpp` 的 `ARY_HMS_DIR`、`ChangeMoveAnimate()`，以及 `Astar.cpp::CalcMoveDirection()`。
- 新增 `CocosMapCharacterMotor`：按 C++ 32 像素格取整、`-1/0/1` 钳制和同格原始位移回退计算八方向。
- 状态机等价：静止→移动调用跑动；移动中转向只更新 Face；移动→静止恢复待机并保留最后朝向。
- 移动速度使用源码基础值 `220`，斜向向量归一化，保持等速。
- 新增 `CocosMapCameraFollow`；只跟随 Unity Transform，不读取或写入单机协议。
- 旧 InputManager 的 WASD/方向键可直接控制；无键盘输入时，样例 `CocosMapMovementDemoDriver` 自动循环八方向用于验收，键盘输入优先。
- 新场景：`Assets/ProjectX/Migration/Scenes/CocosMainCharacterMapSample.unity`。
- 新 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MainCharacterMapMover.prefab`。
- 新菜单：`ProjectX/Cocos ANI/Build Main Character Map Movement Scene`。
- 存档/装备自动验收先复制只读快照到 `Generated/CocosAni/MapMovement/Fixtures`，不写 `steam_game`。
- 门禁：源码方向 `8/8`、运行方向 `8/8`、状态切换 `3/3`、斜向等速、摄像机跟随、编辑态截图 `3/3`，报告 `0 error / 0 warning`。
- 真实 Play Mode 已验证连续移动与转向；证据：`Assets/ProjectX/Migration/Evidence/MapMovement/MapMovement_PlayMode_Final-1.png`，运行期 Console `0 error / 0 warning`。
- 报告：`Generated/CocosAni/MapMovement/map_movement_acceptance_report.json`。

## 2026-08-11 正式主地图接入

- 新正式入口场景：`Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity`，已设为 Build Settings 场景 `0`；原 `SampleScene` 保留为场景 `1`。
- 地图使用只读源 `steam_game/game/res/map/map_image/map1_01..06.jpg` 和 `map_block/map1.map`，导入副本全部位于 `Assets/ProjectX/Migration/Data/MainWorld`，运行时不访问 `steam_game`。
- 按 `MapNode.cpp` 逆序 `06→01` 还原 6 张切片，地图尺寸 `3000×1613`，切片布局门禁 `6/6`。
- 按 `GameMapLayer.cpp::LoadMapData()` 解析阻挡位：网格 `93×50`、可走 `2819`、阻挡 `1831`；移动采用 X/Y 分轴碰撞，边界外不可走。
- 单机 C++ `LocalServer.cpp::BuildEnterGame()` 返回场景 `1`、坐标 `(100,100)`；该点位于阻挡边缘。Unity Profile 保留请求坐标，并解析最近可走中心 `(112,144)` 作为有效出生点，两者均写入报告。
- 新增 Unity 自有运行时 Profile：`Assets/ProjectX/Migration/Data/MainWorld/main_character_profile.json`；编辑器兼容导入单机存档并记录 SHA256，运行时只读 Unity 资产。
- 新增运行时接口：`CocosCharacterProfileProvider`、`CocosMainWorldController`、`CocosMapCollisionGrid`；换武器特效/坐骑/翅膀/神器会重建五层，但不会重置地图位置。
- 新 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MainCharacterWorldPlayer.prefab`，五层加载 `5/5`。
- 新菜单：`ProjectX/Cocos ANI/Build Formal Main World`。
- 自动门禁：地图切片 `6/6`、Prefab 五层、场景保存重开、Build 场景入口、阻挡拒绝、可走移动、相机边界、动态换装 `2/2`，报告 `0 error / 0 warning`。
- 真实 Play Mode：Profile loaded、中心区域移动、动态换装 `1/1/1/1`、位置保持、五层 `5/5`；证据 `Assets/ProjectX/Migration/Evidence/MainWorld/MainWorld_PlayMode_RuntimeFinal.png`，Console `0 error / 0 warning`。
- 最终回归：ModelAni 源码矩阵 `16/16`、真实主角矩阵 `16/16`、地图移动 `8/8 + 8/8 + 3/3`，全部 `0 error / 0 warning`。
- 报告：`Generated/CocosAni/MainWorld/main_world_acceptance_report.json`；编辑态截图：`Generated/CocosAni/MainWorld/Screenshots`。

## 下一步（正式主地图之后）

1. 接入地图 NPC 与怪物节点：真实配置、出生位置、朝向、待机/移动动画和 Y 深度排序。
2. 接入传送点和地图切换。
3. 接入 NPC 对话、任务目标与怪物交互。

## 2026-08-11 场景 ANI 特效与点击寻路

- 原场景特效资源来自只读 `steam_game/game/res/map/mapEffect`：ANI `43`、PNG `43`；Unity 副本位于 `Assets/StreamingAssets/ProjectX/CocosAnimations/map/mapEffect`。
- `effect_scene.dat` 按原 `GameDataMgr.cpp` 二进制结构解析；Unity 自有副本：`Assets/ProjectX/Migration/Data/MainWorld/effect_scene.bytes`，SHA256=`2bfc4e1abebf0285a2e4be58220706ef47ed94082de4314e20fdb8aa3386b00e`。
- 地图 1 共 `10` 条特效记录、`13` 个摆放点，全部使用 `CocosAniPlayer` 循环播放，加载门禁 `13/13`。
- 新增 `CocosSceneEffectData`、`CocosSceneEffectLayer`，坐标按原 `MapEffectNode.cpp` 执行 Cocos Y→Unity 可视 Y 转换。
- 新增 `CocosMapClickToMove`：Game 视图鼠标左键点击地图后，按 32 像素格执行 8 方向 A*；直走代价 `10`、斜走 `14`，禁止斜向穿墙角。
- 点击阻挡格自动修正为最近可行走格；路径期间暂停键盘驱动，到达后恢复 WASD/方向键；键盘输入可取消当前点击路径。
- 点击目标使用原 `UI/npcxuanzhong.ani` 标记；场景已保存到 `Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity`。
- 新菜单：`ProjectX/Cocos ANI/Integrate Main World Effects And Click Move`。
- 自动门禁：A* 长路径、禁止穿墙角、阻挡点修正、到点停止全部通过；报告错误 `0`。
- 报告：`Generated/CocosAni/MainWorldInteraction/main_world_interaction_acceptance_report.json`；截图：`Generated/CocosAni/MainWorldInteraction/Screenshots`。
- 真实 Play Mode 已启动；最终项目 Console `0 error / 0 warning`。MCP GameView 截图曾触发其包内 `ScreenshotUtility` 递归 PlayerLoop 错误，清空后未复现，项目栈无错误。
- 点击目标标记层级已修正为 `SceneEffects → ClickMoveTargetMarker → MainCharacterWorldPlayer`；运行时每次显示前也会再次保证标记位于角色节点下方。验收字段 `targetMarkerBelowPlayer=true`。
- 角色抵达有效目标点后，`ClickMoveTargetMarker` 会在到点当帧自动隐藏；验收字段 `targetMarkerHiddenAfterArrival=true`。

## 2026-08-11 地图 NPC 与怪物节点

- 地图 1 的原服务端配置已核对：接入真实 NPC `5` 个；真实怪物分布为 `0`，未伪造怪物或出生点。
- Unity 自有运行时配置：`Assets/ProjectX/Migration/Data/MainWorld/map1_entities.json`；保留 NPC 实例表、模板表、怪物分布表和怪物基础表的 SHA256。
- 新增 `CocosMapEntityProfile`、`CocosMapEntityLayer`、`CocosMapEntityView`、`CocosMapDepthLayer/CocosMapDepthItem`。
- NPC 使用原 `NPC/NPC{pictureId}` ANI、原朝向/翻转规则、姓名颜色与 `NPC/NPCEffectAni`；出生坐标保持协议/服务端精确值，不吸附到可走格。
- 主角与 NPC 共用 `MainWorldMap` 下的 Y 深度排序；点击目标标记保持在所有角色节点下方。
- Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MapNpcEntity.prefab`。
- 构建入口：`ProjectX/Cocos ANI/Integrate Main World Map Entities`。
- 自动门禁：NPC `5/5`、怪物 `0`、精确出生 `5/5`、待机动画 `5/5`、NPC 特效 `5/5`、源码哈希/Prefab/场景重开/共享深度层全部通过，错误 `0`。
- 真实 Play Mode：相机由 `(8.48,4.50)` 跟随至 `(22.00,8.61)`；主角跨越南极仙翁 Y 坐标前后，Sibling 顺序 `12/13` 与 `13/12` 正确翻转；项目错误/警告 `0/0`。
- 自动报告：`Generated/CocosAni/MapEntities/map_entities_acceptance_report.json`。
- Play Mode 报告：`Generated/CocosAni/MapEntities/playmode_acceptance_report.json`。
- Play Mode 证据：`Assets/ProjectX/Migration/Evidence/MapEntities`，共 `4` 张本轮截图并记录 SHA256。

## 下一步（地图实体之后）

1. 接入传送点与地图切换。
2. 接入 NPC 对话与任务目标。
3. 接入后续地图的真实怪物分布、移动与交互；继续坚持无真实分布不伪造。

## 2026-08-11 Skill/UI ANI 播放能力收口

- 仅修改 `unity_game`；本轮未读取、启动或修改 `steam_game`，未接协议、存档、地图切换或业务数据。
- `CocosAniPlayer` 已补齐单次播放、循环播放、停止保持、重播、指定帧回调、完成回调、动作切换和外部统一时钟。
- `CocosLayeredAniEffect` 支持最多 `5` 层；验收双层使用统一时钟推进，完成 `9` 个同步 Tick 后共同停止并触发完成回调。
- 真实 Skill 样本 `3/3`：`skill_1001_sf1_pop`、`skill_1001_sf1_top`、`skill_1001_sf2_pop`。
- 真实 UI 样本 `3/3`：`loop_blue`、`shengjichutu`、`shaizi`。
- Skill/UI 数据均只有一个 Action；动作切换门禁使用真实双动作 `hero/B_0_zd` 验证 Action `0→1`，未伪造多动作数据。
- Play Mode 门禁：加载 `6/6`、完成回调 `6/6`、指定帧回调 `6/6`、单次末帧停止 `6/6`、循环推进、停止保持、重播完成、动作切换、双层同步完成全部通过。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosAniPlaybackAcceptance.unity`；含 Main Camera、Directional Light，Canvas 绑定相机。
- 独立 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosAniPlaybackAcceptance.prefab`。
- 构建入口：`ProjectX/Cocos ANI/Build Skill UI Playback Acceptance`。
- 构建报告：`Generated/CocosAni/Playback/cocos_ani_playback_build_report.json`，错误/警告 `0/0`。
- Play Mode 报告：`Generated/CocosAni/Playback/cocos_ani_playback_acceptance_report.json`，错误/警告 `0/0`。
- 最终证据：`Assets/ProjectX/Migration/Evidence/CocosAniPlayback/SkillUI_Ani_PlayMode_Final-1.png`。
- 最终 Unity Console：项目错误/警告 `0/0`。

## 下一步（纯前端表现，不影响单机化）

1. 建立已迁移 CSB 中动态 ANI 节点的静态绑定清单。
2. 将通用 Skill/UI 播放组件接入对应 Unity Prefab，只绑定资源路径、层级、位置和播放方式。
3. 继续禁止接入协议、服务端、存档和地图切换；动态业务触发暂用 Unity 独立演示按钮或自动时序验收。

## 2026-08-11 CSB 动态 ANI 静态绑定

- 本轮只读取 `client/ProjectX` 源码与既有 Unity 资源，只修改 `unity_game`；未读取、启动或修改 `steam_game`。
- CSB 文件自身不包含 `.ani` 路径；绑定证据来自“Lua 界面代码 → CSB 目标节点 → ANI 资源”三段链路，清单保留源码行号与 SHA-256。
- 新增 `CocosUiAniBindingSet`：在已迁移 Prefab 上保存资源路径、目标节点、局部坐标、缩放、Action、ZOrder、单次/循环和静态/运行时定位方式。
- 动态位置不写入业务假数据：世界地图位置、迷你地图角色/NPC位置、主界面经验起点均保留为 `RuntimePosition/RuntimeChild` 参数，由未来纯前端调用方传入。
- 已接入真实 Prefab `4/4`：`csd_WorldMapLayer`、`csd_CurMapLayer`、`csd_GameLayer`、`csd_UImainLayer`。
- 已接入真实绑定 `7/7`：世界地图 `UI/role`；当前地图 `UI/role` 与三种任务状态；大富翁 `UI/shaizi`；主界面 `UI/green_experience`。
- 编辑态门禁：Prefab `4/4`、目标节点 `7/7`、ANI+PNG解析 `7/7`、Prefab保存 `4/4`，错误/警告 `0/0`。
- Play Mode 门禁：绑定集 `4/4`、播放器创建/加载 `7/7`、循环播放 `5/5`、单次完成回调 `2/2`，错误/警告 `0/0`。
- 构建入口：`ProjectX/Cocos ANI/Build CSB Dynamic ANI Bindings`。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiAniBindingsAcceptance.unity`。
- 绑定清单：`Generated/CocosAni/CsbBindings/csb_ani_binding_manifest.json`。
- 构建报告：`Generated/CocosAni/CsbBindings/csb_ani_binding_build_report.json`。
- Play Mode 报告：`Generated/CocosAni/CsbBindings/csb_ani_binding_playmode_report.json`。
- 最终 1920×1080 证据：`Assets/ProjectX/Migration/Evidence/CsbAniBindings/CsbAniBindings_PlayMode_1920x1080.png`，SHA-256=`c7126202cc31ebbe681f132625b587522743576c02259b08979ae54f74fd7732`。
- 最终 Unity Console：项目错误/警告 `0/0`。

## 下一步（CSB ANI 绑定之后）

1. 盘点 `client/ProjectX/res2/fx` 与 `item/equipLight` 等尚未进入 Unity 的纯表现 ANI 资源族。
2. 仅迁移被真实界面代码引用且 ANI/PNG 成对存在的资源，继续生成源码绑定清单与独立演示。
3. 不接协议、服务端、存档、地图切换或业务状态；业务触发继续留作后续单机模块完成后再接。

## 2026-08-11 界面直接引用 FX ANI 资源迁移

- 本轮只读取 `client/ProjectX` 源文件、只修改 `unity_game`；未读取 `steam_game` 文件、未启动或修改其进程，未接协议、服务端、存档、地图切换或业务状态。
- 扫描 Lua 中启用的 `ImodAnim:createWithFileSync` / `Utils:createAnimEffect` 直接引用：`58` 处、`17` 个唯一资源。
- 严格按 ANI/PNG 同名成对门禁迁移 `16/16`：`res2/fx` 共 `15` 组，`item/equipLight` 共 `1` 组；源/目标 SHA-256 全部一致，解析 `16/16`。
- 源缺陷排除 `1` 组：代码引用 `res2/fx/jieshourenwu`，目录只有 `jieshourenwu.png` 与拼写不同的 `jishourenwu.ani`；未擅自改名或替代。
- 资源保留原相对路径，落到 `Assets/StreamingAssets/ProjectX/CocosAnimations/res2/fx` 与 `.../item`。
- 新构建入口：`ProjectX/Cocos ANI/Migrate Referenced Res2 Item FX`；独立场景：`Assets/ProjectX/Migration/Scenes/CocosReferencedFxGallery.unity`。
- 构建报告：`Generated/CocosAni/ReferencedFx/referenced_fx_build_report.json`；清单：`Generated/CocosAni/ReferencedFx/referenced_fx_manifest.json`；错误/警告 `0/0`。
- Play Mode 门禁：加载 `16/16`、自动帧推进 `16/16`、循环保持 `15/15`、`wancheng` 单次完成回调 `1/1` 且停在末帧；错误/警告 `0/0`。
- Play Mode 报告：`Generated/CocosAni/ReferencedFx/referenced_fx_playmode_report.json`。
- 最终 1920×1080 证据：`Assets/ProjectX/Migration/Evidence/ReferencedFx/ReferencedFx_PlayMode_1920x1080.png`，SHA-256=`835856baeb650863916ab6fe71cb83f88d355b87e37203aecc7a8a56f281a0d6`。

## 下一步（纯表现资源迁移之后）

1. 继续盘点已迁移界面所需的静态图片、字体和粒子替代资源缺口，仍以真实源码引用为准。
2. 将本轮已验证 ANI 按静态配置接入对应 Unity Prefab；只处理层级、坐标、缩放与播放方式。
3. 保持协议、服务端、存档、地图切换和业务触发冻结，等待 `steam_game` 单机模块完成后再接。

## 2026-08-11 CSB 静态资源复核与源字体迁移

- 本轮只读取 `client/ProjectX` 源文件、只修改 `unity_game`；未读取 `steam_game` 文件、未启动或修改其进程，未接协议、服务端、存档、地图切换或业务状态。
- 静态图片无需重复迁移：既有 `232/232` CSB Prefab 存在，Sprite 基线 `5162/5162` 匹配；此前全量验收的独立静态资源仍为 `1980/1980` 有效。
- 从原 CSB 二进制重新扫描字体字符串，不复用旧预览字段：共 `232` 个 CSB；`197` 个只有一个明确且存在的字体来源，`32` 个无显式字体引用，`3` 个存在多字体歧义。
- 迁移原字体 `2/2`：`STXINWEI.TTF`、`MicrosoftArial.ttf`；源/目标 SHA-256 完全一致，未使用图片生成或替代字体。
- 安全绑定 `197/197` Prefab、`3328/3328` 个 `Text`；保存重开后复核缺失 `0`、错绑 `0`。
- 源缺陷保持排除：`csd/Plist/kapaiguaiwuLayer.csb`、`csd/ScoreRankLayer.csb`、`csd/WorldMapLayerNew.csb` 同时引用 `MicrosoftArial.ttf` 与源目录不存在的 `STLITI.TTF`；没有按 CSB 粗暴覆盖，也没有伪造替代字体。
- 字体绑定已接入 `CocosUiPrefabBuilder`，后续重新生成 Prefab 时会读取 `Assets/ProjectX/CocosAssets/Fonts/cocos_ui_font_bindings.json` 恢复明确字体。
- 原四个动态 ANI Prefab 的 `CocosUiAniBindingSet` 均保持 `1/1`；字体保存未破坏动态 ANI 静态绑定。
- 构建入口：`ProjectX/Cocos UI Importer V2/Migrate Source Fonts`；独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiFontMigrationAcceptance.unity`。
- 构建报告：`Generated/CocosUi/Fonts/cocos_ui_font_build_report.json`；字体清单：`Generated/CocosUi/Fonts/cocos_ui_font_manifest.json`；Prefab 保全报告：`Generated/CocosUi/Fonts/cocos_ui_font_prefab_preservation_report.json`。
- Play Mode：字体加载 `2/2`、可见样本 `2/2`、必需字形 `46/46`；错误/警告 `0/0`。
- 1920×1080 Contact Sheet：`Assets/ProjectX/Migration/Evidence/CocosUiFonts/CocosUiFonts_ContactSheet_1920x1080.png`，SHA-256=`e625e9f161ab29bc006c5c4aaa210997dedbf4ea00b997a19384344988df370e`。
- 修改前 Prefab 已备份至 `unity_game/.local/backups/cocos-ui-fonts/20260811T111243Z`；回滚映射：`Generated/CocosUi/Fonts/cocos_ui_font_rollback.json`。

## 下一步（静态资源与字体之后）

1. 复核 32 个无显式字体 CSB 的真实 Cocos 运行时默认字体表现；只在能取得节点级证据后补绑定。
2. 对 3 个多字体 CSB 获取节点级字体来源，并补齐合法的 `STLITI.TTF` 来源后再迁移；当前不得猜测。
3. 继续保持协议、服务端、存档、地图切换和业务触发冻结。

## 2026-08-11 CSB 安全视觉警告收敛

- 本轮只修改 `unity_game`；未读取、启动或修改 `steam_game`，未接 Lua、协议、服务器、存档、地图切换或业务触发。
- 新增 `CocosUiSafeVisualWarningResolver`，只为源 CSB 未给尺寸的运行时文本补 `ContentSizeFitter`；扫描 Prefab `232/232`，修改 `12` 个、文本节点 `35` 个，字体保留 `35/35`，错误 `0`。
- 修复已同时写入 `CocosUiPrefabBuilder`，以后重新生成 Prefab 时不会退回零尺寸文本。
- 接受器将真实运行时图片占位、Cocos 默认按钮/进度条占位和两处源 CSB 明确 3 倍拉伸的 `bg3.jpg` 分类为信息；没有改图片、层级、坐标或业务绑定。
- 三分辨率全量回归：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、截图 `696/696`、错误 `0`、警告 `58`、信息 `1263`。
- 警告由 `102→58`：`VISIBLE_GRAPHIC_ZERO_SIZE 36→0`、`SPRITE_UPSCALED 7→0`、`SCALE9_BORDER_COMPRESSED 59→58`；减少的 1 条为同一运行时 `ImageFile` 占位，不是美术修复。
- 剩余 `58` 条全部是源布局 Scale9 Border 压缩。现有脱离业务数据的全 Prefab 截图层级拥挤，不足以证明是否应改为 Simple 或重设 Border，因此保持原迁移参数，等待原生 Cocos 同节点同数据对照。
- 修复入口：`ProjectX/Cocos UI Importer V2/Resolve Safe Visual Warnings`；验收入口只能使用 `Run Automated Acceptance`，不得用 `Build And Run` 覆盖已有 ANI/字体绑定。
- 构建报告：`Generated/CocosUi/VisualWarnings/cocos_ui_visual_warning_build_report.json`；节点清单：`cocos_ui_visual_warning_manifest.json`；回滚映射：`cocos_ui_visual_warning_rollback.json`。
- 修改前 Prefab 已备份至 `unity_game/.local/backups/cocos-ui-visual-warnings/20260811-193736`。

## 下一步（安全视觉警告之后）

1. 获取剩余 58 个 Scale9 节点的原生 Cocos 同节点、同数据、同分辨率截图，再逐项决定保留、修 Border 或改渲染模式。
2. 当前不要接 Lua；Lua/业务触发等待 `steam_game` 单机接口稳定后再接。
3. 继续保持协议、服务端、存档、地图切换和业务触发冻结。

## 2026-08-11 原生 Cocos Scale9 节点证据采集

- 已通过真实 `ProjectX.exe` 加载原始 CSB，并自动遍历剩余 17 个界面、58 个 Scale9 警告节点。
- 原生证据覆盖 `17/17` CSB、目标节点找到 `58/58`、原生 `scale9_enabled=true` 为 `58/58`、缺失 `0`；17 张 `1334x750` 原生 PNG 全部成功落盘。
- Unity 警告与原生证据按 `source + nodePath` 匹配 `58/58`，警告目标尺寸与原生内容尺寸一致 `58/58`；既有 Unity Scale9 导入门禁仍为 `2731/2731`。
- 因此 58 条属于原 CSB 同尺寸下的源布局压缩，不是迁移丢失；不得改 Simple 或猜测 Border，后续只需把有证据的警告重分类为信息。
- 节点级证据记录了路径、内容尺寸、世界坐标、缩放、可见性、Scale9 状态与 CapInsets，文件为 `Generated/CocosUi/NativeScale9Evidence/NativeScale9_NodeEvidence.jsonl`。
- 真实业务补充截图：80 级主界面、排行榜；可见但无数据的界面按“单机化未完成”处理，不判迁移失败、不注入假数据。
- 用户指定排除：地图巡逻/地图运行问题；80 级主界面仍隐藏的主动废弃功能。
- 完整报告：`Generated/CocosUi/NativeScale9Evidence/NativeScale9_EvidenceReport.md`；自动采集日志：`NativeScale9_AutoCapture.log`。
- 临时诊断 Lua、请求及状态文件已删除，模拟器恢复 `1280x720`；`gm_data.json` 的测试等级 80 保留。
- 本轮未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档或地图切换。

## 下一步（原生 Scale9 证据之后）

1. 将已确认的 58 条从 `SCALE9_BORDER_COMPRESSED` 待修警告重分类为 `SOURCE_AUTHORED_SCALE9_COMPRESSION` 信息，不修改图片、Border、渲染模式或节点尺寸。
2. 重跑三分辨率 232 Prefab 全量回归，目标错误 `0`、待修警告 `0`；无业务数据节点继续只做静态布局验收。
3. 继续冻结 Lua、协议、服务器、存档、地图切换和业务触发，等待 `steam_game` 单机接口稳定。

## 2026-08-11 原生 Scale9 警告最终收口

- 新增 `CocosUiNativeScale9Evidence`：只读取原生 `NativeScale9_NodeEvidence.jsonl`，并要求 `source + nodePath + 目标尺寸 + found + scale9_enabled` 全部匹配才允许重分类；证据缺失或尺寸变化仍保留警告。
- `CocosUiAcceptanceRunner` 将命中证据的 58 条改记为 `SOURCE_AUTHORED_SCALE9_COMPRESSION` 信息；未改图片、Border、渲染模式、节点尺寸、Prefab 或业务数据。
- 使用唯一 Unity MCP 实例 `kapai@b57f5180c2c81c7f` 执行 `Run Automated Acceptance`，没有调用会重建 Prefab 的 `Build And Run`。
- 三分辨率全量回归通过：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、截图 `696/696`、错误 `0`、待修警告 `0`、信息 `1321`。
- 信息分类：`SOURCE_AUTHORED_SCALE9_COMPRESSION=58`；残留 `SCALE9_BORDER_COMPRESSED=0`。
- 最终报告：`Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，SHA-256=`8C175FE0D6E2C480012EE966AF90B0A74B43856971885D5EC1E54136B50AB71F`。
- Unity Console 无项目编译/验收错误；仅记录验收同步渲染期间 MCP WebSocket 重连提示。
- 本轮未读取、启动或修改 `steam_game`，未接 Lua、协议、服务器、存档、地图切换或业务触发。

## 下一步（CSB 静态视觉门禁收口之后）

1. CSB 静态界面、地图图片、地图阻挡与原生 Scale9 证据阶段已收口；不要继续对这 58 条做美术参数修改。
2. 可继续处理仍属纯前端表现的角色动画覆盖、界面 ANI 静态绑定或缺失字体证据；继续避开业务数据、协议和单机接口。
3. 新功能建议另开任务并从对应 G0 开始，避免本任务继续堆积。

## 2026-08-11 角色动画覆盖盘点与纯前端迁移

- 本轮只读取 `client/ProjectX` 和既有 `unity_game` 资源，只修改 `unity_game`；未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换或业务状态。
- 新增可重复盘点入口：`unity_game/run_character_animation_inventory.ps1`；扫描 `hero/Monster/NPC/Ride/Wings/shenqi/Skill/UI/map/mapEffect/res2/fx/item`。
- 盘点总量：ANI `4712`；源侧可解析 ANI+纹理映射 `4470`；Unity 已迁移可加载 `4457`；未迁移/不可加载 `255`。
- 核心覆盖：`hero 273/273`、`Monster 512/512`、`NPC 46/46`、`Wings 2640/2640`、`shenqi 18/18`；`Ride 620/860` 可按原共享图集规则加载。
- `Ride/Wings` 使用原 `CocosModelAniPlayer` 共享纹理命名规则盘点，不把非同名 PNG 误判为缺失。
- 源缺陷 `244`：`MISSING_PNG=242`（其中 `Ride=240`、`Skill/skill_5_h_l=1`、`res2/fx/jishourenwu=1`）、`BROKEN_LITERAL_REFERENCE=1`、`SPELLING_MISMATCH=1`。真实缺陷为 Lua/PNG `jieshourenwu` 与 ANI `jishourenwu` 拼写不一致；未改名、未复制替代资源。
- Lua 真实字面引用 `63` 条；另记录 5 条动态族引用链（ModelAni、BattleUnit、地图任务标记、Skill 运行路径）。报告明确区分“已迁移运行时”“已迁移静态绑定”“仅播放器能力、业务冻结”。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosCharacterAnimationCoverageAcceptance.unity`；独立 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosCharacterAnimationCoverageAcceptance.prefab`。
- 真实验收样本 `5/5`：`hero/B_0_zd`、`Monster/btm401_zd`（神将）、`Monster/btm1_zd`（怪物）、`NPC/NPC100`、`UI/shengjichutu`（一次性/回调）。
- Play Mode 门禁：资源加载 `5/5`、帧序 `5/5`、方向 Action、水平翻转、坐标/缩放 `5/5`、循环 `5/5`、单次末帧停止与完成回调全部通过；错误/警告 `0/0`。
- 最终截图：`Assets/ProjectX/Migration/Evidence/CharacterAnimationCoverage/CharacterAnimationCoverage_PlayMode_1920x1080.png`，SHA256=`2c432f2c8650ce10e3b8eb73095bae571a757a071c596eddb4fc31c5074ee46c`。
- 盘点报告：`Generated/CocosAni/CharacterCoverage/character_animation_inventory_report.json`；已迁移/未迁移清单：`migrated_animations.json`、`unmigrated_animations.json`；Lua 引用：`lua_animation_references.json`。
- 构建报告：`Generated/CocosAni/CharacterCoverage/character_animation_build_report.json`；运行报告：`character_animation_runtime_report.json`，错误/警告 `0/0`。
- 本轮 Unity 仅执行 `Build Character Animation Coverage Acceptance`，未执行会覆盖 ANI/字体绑定的 UI `Build And Run`。

## 下一步（角色动画覆盖之后）

1. 仅在真实界面/地图出现新增纯表现引用时，从 `unmigrated_animations.json` 中选择 ANI/PNG 完整项继续迁移；不得为源缺陷造替代图集。
2. `Skill` 动态业务触发、战斗状态、协议数据与存档选择继续冻结，等待单机化接口完成后另开任务。
3. 若要修复 `jieshourenwu/jishourenwu`，需先由源项目确认正确拼写并同时修 Lua、ANI/PNG；当前 Unity 不兜底。

## 2026-08-11 原生 Cocos 字体节点证据与安全补绑定

- 本轮未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换或业务状态；原生客户端只通过官方 computer-use 从 `client/ProjectX/simulator/win32` 启动。
- 修正了旧字体清单的一个统计误区：32 个 `no-explicit-font` 条目的 `textNodes=0` 是旧构建器未赋值的默认值，不是节点证据。原生重新加载 32 个无显式字体 CSB 加 3 个混合字体 CSB，共 `35/35`。
- 原生节点证据：文本 `430/430`；运行时字体名为空的 Cocos 系统默认文本 `370`；可绑定现有真实源字体 `44`（`STXINWEI.TTF=6`、`MicrosoftArial.ttf=38`）；源目录缺失 `STLITI.TTF` 的文本 `16`。
- `client/ProjectX/src/UnityMigration/CocosUiDump.lua` 与模拟器快照仅新增通用 `fontName/fontSize` 导出字段，供后续节点证据复用；临时方法探针未保留。
- Unity 节点匹配 `430/430`；合法源字体绑定 `44/44`；Cocos 系统默认节点保留 `370/370`；`STLITI.TTF` 缺失节点 `16` 条继续排除，未使用替代字体或伪造字体文件。
- 新增节点级耐久索引 `Assets/ProjectX/CocosAssets/Fonts/cocos_ui_font_native_node_bindings.json`，共 `44` 条；`CocosUiPrefabBuilder` 现按 `CSB + nodePath` 优先恢复字体，索引解析门禁 `44/44`，以后重建 Prefab 不会丢失本轮绑定。
- 首次有效写入修改 Prefab `4` 个，备份位于 `unity_game/.local/backups/cocos-ui-native-font-evidence/20260811T140418Z`；最终重复构建为幂等执行，新增修改 `0`。
- 构建入口：`ProjectX/Cocos UI Importer V2/Resolve Native Font Evidence Gaps`；独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiFontNativeEvidenceAcceptance.unity`。
- 构建报告：`Generated/CocosUi/Fonts/NativeEvidence/cocos_ui_native_font_evidence_build_report.json`；节点索引：`cocos_ui_native_font_node_bindings.json`；原生 35 份节点转储归档：`NativeDumps/`。
- Play Mode：可见样本 `2/2`、字体资产 `2/2`、错误/警告 `0/0`；运行报告：`cocos_ui_native_font_evidence_runtime_report.json`。
- 1920×1080 新证据：`Assets/ProjectX/Migration/Evidence/CocosUiFontsNativeEvidence/CocosUiFontsNativeEvidence_PlayMode_1920x1080.png`，SHA-256=`BA119182091409016BA7A45968669425212603C640C82E23BF471C01A21BAFF9`。
- 最终仅使用 `Run Automated Acceptance` 重跑三分辨率全量回归：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、截图 `696/696`、错误 `0`、待修警告 `0`、信息 `1321`；报告 SHA-256=`67324E92E367266915F0B3F8AA23211AF1091BDA2B5502834AAA3F2AC4ED8173`。
- Unity 最终 Console 项目错误/警告 `0/0`；同步渲染期间 MCP WebSocket 重连提示未进入验收报告。临时 Cocos 请求与模拟器证据文件已删除，正式证据已归档。

## 下一步（字体节点证据之后）

1. `STLITI.TTF` 的 16 个节点继续作为源缺陷冻结；只有源项目提供合法字体文件并确认授权后才迁移，不得用系统字体或相似字体替代。
2. 后续若出现新的真实 UI/地图纯表现缺口，继续按源码引用和节点级原生证据处理；不要重做已收口的 58 条 Scale9。
3. 继续冻结 Lua 业务、协议、服务器、存档、地图切换和业务触发，等待单机接口稳定。

## 2026-08-11 音频真实引用覆盖与纯前端运行验收

- 本轮只读取 `client/ProjectX/src` 与 `client/ProjectX/res/res2/Sound`，只修改 `unity_game`；未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换或业务状态。
- 新增可重复盘点入口：`unity_game/run_audio_inventory.ps1`。源音频 `335`，Lua/配置直接字面引用资源 `120`，引用记录 `495`，未被直接引用资源 `215`。
- 严格按真实直接引用迁移 `120/120` 个 MP3 到 `Assets/StreamingAssets/ProjectX/CocosAudio/res2/Sound`，源/目标 SHA-256 匹配 `120/120`；未因动态地址族存在而擅自全量复制其余 `215` 个资源。
- 真实源规则来自 `client/ProjectX/src/Logic/LSoundLogic.lua`：`res2/Sound/<key>.mp3`；效果音为非循环，BGM 为循环，并支持暂停、恢复、音量与完成回调。`BattlePreloadLogic.AudioResArr` 动态数据族继续冻结。
- 分类覆盖：`battle=41`、`UI_Sound=27`、`Npc_cv=19`、`BGM=12`、`Monster_cv=8`、`Guide_cv=7`、`Role_cv=6`。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosAudioAcceptance.unity`；独立 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosAudioAcceptance.prefab`。
- 构建门禁：源 `335`、引用 `120`、迁移 `120`、SHA 匹配 `120`、场景条目 `120`，错误/警告 `0/0`。报告：`Generated/CocosAudio/Acceptance/cocos_audio_build_report.json`，SHA-256=`D9C9143C601FF4B529CAF4D9ED89392367F567C6C4AFC4A604BE997B85C0B90A`。
- Play Mode：加载 `120/120`、有效元数据 `120/120`；`BGM/denglu.mp3` 循环/暂停/恢复/音量通过，`UI_Sound/Btn_Click.mp3` 单次播放/完成回调通过；错误/警告 `0/0`。运行报告：`Generated/CocosAudio/Acceptance/cocos_audio_runtime_report.json`，SHA-256=`F43386FC2E402E98A8BD2FF49B714244D631D0B7EC63B54D08C7EF6C40933756`。
- 1920×1080 新证据：`Assets/ProjectX/Migration/Evidence/CocosAudio/CocosAudio_PlayMode_1920x1080.png`，SHA-256=`9B31DBD48AFEDBA22A94C794ABD59AD5AAF9401914ADC755B078872A19EAD0CC`。
- 清单：`Generated/CocosAudio/Inventory/audio_inventory.json`、`audio_references.json`、`audio_unreferenced.json`、`audio_inventory_report.json`；盘点报告 SHA-256=`71F260350754E7EBD22371BD67068735BABAB3529EE5F0C6FB566F9422D79540`。

## 下一步（音频门禁之后）

1. 进入真实引用粒子 PLIST 盘点与迁移；只做纯表现加载、坐标、缩放、循环/单次与完成行为，不接业务触发。
2. 音频剩余 `215` 个未直接引用资源和动态战斗音频族继续冻结，只有取得真实静态引用或独立业务接口后再扩展。
3. 继续冻结 Lua 业务、协议、服务器、存档、地图切换和业务状态。

## 2026-08-11 字体/ANI/粒子/音频统一表现验收

- 新增统一入口 `ProjectX/Cocos Presentation/Build Unified Acceptance`，在一次新 Play Mode 中主动重验字体、ANI、粒子和音频；未用旧截图充当本门禁证据。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosUnifiedPresentationAcceptance.unity`；Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUnifiedPresentationAcceptance.prefab`。
- 字体：`STXINWEI.TTF`、`MicrosoftArial.ttf` 加载 `2/2`，要求字形覆盖 `2/2`；画面同时显示两种真实源字体。
- ANI：`item/equipLight`、`res2/fx/loading` 加载 `2/2`、自动帧推进 `2/2`。
- 音频与粒子没有只读旧报告：同一 Play 内重新执行音频 `120/120` 与粒子 `7/7` 子门禁，并要求运行报告时间晚于统一门禁开始时间；两者均 fresh pass。
- 构建报告：`Generated/CocosPresentation/UnifiedAcceptance/cocos_presentation_unified_build_report.json`，SHA-256=`FCC86A06498F33526FE713EB44419567376051EED7970100066016E30F7F334E`。
- 统一运行报告：`Generated/CocosPresentation/UnifiedAcceptance/cocos_presentation_unified_runtime_report.json`，SHA-256=`F3460A65F649F0C978A24712C4A686472C9B94453BF80E6BBA0D16734FBE0517`；错误/警告 `0/0`。
- 本轮新音频运行报告 SHA-256=`79319D3BD5A7B1702C555ABE17DDA21A3BF8B294A1F428CB509B587D2425F3DD`；新粒子运行报告 SHA-256=`814DDE7C7DCD1B0D07BFE20BA432356A8C02C902D95666140135E78C4CA4DE23`。
- 1920×1080 新证据：`Assets/ProjectX/Migration/Evidence/CocosPresentation/CocosPresentation_Unified_PlayMode_1920x1080.png`，SHA-256=`D48C8F69105A0C66AF70EF3032B717A078712B8C0D13F7DE4B6E6798C429BF6C`。
- Unity 最终 Console 项目错误/警告 `0/0`；未调用 UI `Build And Run`。

## 下一步（统一表现验收之后）

1. 扩大角色/NPC/怪物动画抽样，按目录与动作结构分层选择新样本，验证多方向、翻转、帧序、循环与单次回调。
2. 保持 Skill 战斗触发、协议数据、业务状态冻结；只使用已迁移真实 ANI/PNG。
3. 继续不读取、启动或修改 `steam_game`。

## 2026-08-11 粒子真实引用 PLIST 迁移与运行验收

- 本轮只读取 `client/ProjectX` 与既有 `unity_game` 证据，只修改 `unity_game`；未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换或业务状态。
- 先读取 Cocos C++ `frameworks/cocos2d-x/cocos/2d/CCParticleSystem.cpp` 的 `initWithFile/initWithDictionary`，按源语义实现：`textureFileName` 相对 PLIST 查找，失败后解码 `textureImageData`（Base64+GZip）。
- 新增可重复盘点入口：`unity_game/run_particle_inventory.ps1`。源粒子 PLIST `11`；真实 Lua/CSB 引用 `7`；完整并迁移 `7/7`；未引用冻结 `4`；源缺陷 `0`。
- 真实引用链：`MoneyTreeUI` 的 `CopyRes/jinbi.plist`、`CopyRes/yuanbao.plist`；`LSocialData` 动态 ID 族实际存在的 `effect/par2986~2988.plist`；`DrawCardsLayer.csb` 的 `res/UI/ui_common/huo.plist`；`fanpai/Fenjie/Fenjie2/Platinum` CSB 的 `Default/defaultParticle.plist`。
- 纹理覆盖：外部 PNG `3/3`，内嵌纹理 `4/4`；PLIST 源/目标 SHA-256 `7/7`，外部 PNG SHA-256 `3/3`。初始“外部 PNG 不存在”没有误报为缺陷，因为 C++ 明确支持内嵌纹理回退。
- 独立运行实现：`Assets/ProjectX/Migration/Runtime/CocosParticleAcceptanceDemo.cs`；支持 Cocos 重力模式与半径模式、颜色/尺寸/寿命/速度/发射率、外部与内嵌纹理。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosParticleAcceptance.unity`；独立 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosParticleAcceptance.prefab`。
- 构建门禁：源 `11`、引用/迁移/SHA `7/7/7`、外部/内嵌 `3/4`、重力/半径 `6/1`、循环/单次 `2/5`，错误/警告 `0/0`。报告 SHA-256=`D04A8832B32215346C81791328BE6B20F68A8F9846FB548D464094F385FBBAFA`。
- Play Mode：加载/配置 `7/7`、坐标/缩放/旋转 `7/7`、循环 `2/2`、单次 `5/5`、完成回调 `5/5`；错误/警告 `0/0`。运行报告 SHA-256=`A19C1D6F24BBCB42C8848144C84AD45E773A4B15E75FBDC4E354F2B27E5872FF`。
- 1920×1080 新证据：`Assets/ProjectX/Migration/Evidence/CocosParticles/CocosParticles_PlayMode_1920x1080.png`，SHA-256=`025E42687DF7753D8C963C5C043D220F5D07BD8304312B7AF809AF56E90508D7`。
- 盘点报告：`Generated/CocosParticles/Inventory/particle_inventory_report.json`，SHA-256=`F51A2F40D1074E7374CD05FD068F90235F3A6E81EC2B1DC19431F7FF81B61928`；清单包含真实引用、迁移、未引用与源缺陷文件。

## 下一步（粒子门禁之后）

1. 复核已迁移 UI 的纯交互表现：按钮态、页签、滚动/裁剪、纯本地显隐与时间轴；不接 Lua 业务和业务数据。
2. 粒子剩余 `4` 个无真实引用资源继续冻结；只有新增真实引用链后才迁移。
3. 继续冻结协议、服务器、存档、地图切换和业务状态。

## 2026-08-11 UI 纯交互表现全量复核

- 本轮只检查和新增 `unity_game` 纯前端验收资产；未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换、业务状态或假业务数据。
- 扫描 232 个正式 CSB Prefab：源 `ccui.Button=1240`，Unity `Button=1240`；普通/按下/禁用 Sprite `1214/506/293`，与既有源资源验证报告完全一致。
- 源 `ccui.CheckBox=87`，Unity `Toggle=87`；源 `ListView=218`、`ScrollView=14`，现有 `RectMask2D=232`，裁剪组件完整。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiInteractionAcceptance.unity`；Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiInteractionAcceptance.prefab`。
- Play Mode 纯表现门禁：源按钮按下 SpriteSwap、禁用 SpriteSwap、Toggle 本地状态与回调、本地 Panel 显隐、RectMask2D 与内容位移全部通过；错误/警告 `0/0`。
- 构建报告：`Generated/CocosUi/Interactions/cocos_ui_interaction_build_report.json`，SHA-256=`62D77D3A64B5BCAB89BE031DEA55A859EEEE1D8541B5910EAF061799FAB91DFB`；运行报告 SHA-256=`9641407232C08997285B3EEFFFA5C08FAD05C38153AA6722A8B84C543CBE7236`。
- 1920×1080 新证据：`Assets/ProjectX/Migration/Evidence/CocosUiInteractions/CocosUiInteractions_PlayMode_1920x1080.png`，SHA-256=`87BD9286D46FC21FD505BD49DF065166583F1FCF0789BDDB037B20C8A22480D2`。
- 明确缺口 `235`：`ListView 218 + ScrollView 14 + PageView 3` 当前没有 `ScrollRect` 或分页控制器。现有源转储缺少方向、inner-container 尺寸与当前页参数，已逐节点写入构建报告 `deferredPaths`；没有用启发式方向或重排子节点制造假交互。

## 下一步（UI 纯交互复核之后）

1. 建立字体/ANI/粒子/音频统一验收入口与聚合报告，复用各模块报告数据但必须由本任务新执行各模块门禁生成新时间戳和证据。
2. 235 个滚动/分页容器需取得原生节点参数后另做行为迁移；当前不阻塞已完成的静态裁剪和按钮态验收。
3. 继续冻结 Lua 业务、协议、服务器、存档、地图切换和业务状态。

## 2026-08-11 扩展角色/NPC/怪物动画覆盖验收

- 本轮只读取 `client/ProjectX` 源动画并修改 `unity_game`；未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换或业务状态。
- 新增独立场景 `Assets/ProjectX/Migration/Scenes/CocosExpandedCharacterCoverageAcceptance.unity` 与 Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosExpandedCharacterCoverageAcceptance.prefab`。
- 新增 15 个真实 ANI/PNG 样本：`hero=5`、`Monster=5`、`NPC=5`；样本清单完整记录于构建/运行报告，不使用伪造业务数据。
- Play Mode：配置/加载/帧序/翻转/坐标缩放/循环均 `15/15`；多方向 `3/3`；单次播放完成回调与末帧停止 `3/3`；错误/警告 `0/0`。
- 构建报告：`Generated/CocosAni/ExpandedCharacterCoverage/expanded_character_build_report.json`，SHA-256=`701400996CAB6EDB37DE3A733F7832074B1CAF4B3E2BCF111D2D48C89AA77783`。
- 运行报告：`Generated/CocosAni/ExpandedCharacterCoverage/expanded_character_runtime_report.json`，SHA-256=`9B99AB17EC5C5B78F59EFA652768501F1B8AB8A08A35FF9511BE5ED34F3D652D`。
- 1920x1080 新证据：`Assets/ProjectX/Migration/Evidence/ExpandedCharacterCoverage/ExpandedCharacterCoverage_PlayMode_1920x1080.png`，SHA-256=`631818B153E476017688C946A765CBF8ACFC3BDEB536A413B470C753CFD42905`。

## 2026-08-11 ANI 源缺陷深度审计

- 新增可重复入口 `unity_game/run_animation_defect_deep_audit.ps1`，只读既有 ANI 盘点与 `client/ProjectX` 源文件，输出 JSON/CSV/Markdown；未生成 Unity 兼容别名或替代资源。
- 原始缺陷记录 `244` 全部完成分类，未分类 `0`，归并为 `242` 个唯一问题簇。
- `240` 条 `Ride/*` 记录是非 `_d_` 的旧坐骑武器 ANI。Cocos `ModelAni..cpp:1416-1424` 当前路径必定插入 `_d_`；规范 `_d_` ANI/PNG 在源与 Unity 均 `240/240` 完整，因此属于无当前运行影响的源孤儿，继续冻结。
- `Skill/skill_5_h_l.ani` 为 `1` 条无 PNG、无字面引用资源；技能资源路径存在动态选择，只标记为业务冻结风险，不猜测纹理。
- `res2/fx/jieshourenwu` 相关 `3` 条记录归并为唯一 `1` 条活跃断链：Lua/PNG 拼写为 `jieshou...`，ANI 为 `jishou...`；须源侧原子修复后再迁移，Unity 不兜底。
- 深度报告：`Generated/CocosAni/SourceDefects/animation_source_defect_deep_audit.json`，SHA-256=`C1B5B427961B2B22525D7F67284BF1AF234497396EA6BBAE32EF5B979071592E`。
- 明细 CSV：`animation_source_defect_deep_audit.csv`，SHA-256=`E5B8326A4319239A31205EE2653BA9ED39C2D302D6941221B41C5D7132CFE776`；结论 Markdown SHA-256=`77947F43032770B8923B4BCD86467FD6491FAB06F46FD0DA327786B730E48A85`。

## 2026-08-11 纯前端资源阶段最终全量回归

- 仅通过 Unity MCP 执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`；没有调用会覆盖现有 ANI/字体绑定的 `Build And Run`。
- 本轮重新生成三分辨率证据：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、正式截图 `696/696`、问题截图 `0`、错误 `0`、待修警告 `0`、信息 `1321`。
- 最终报告：`Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，生成时间 `2026-08-11 23:24:06 +08:00`，SHA-256=`44F70E65ECFB1C362ABCE26DC86EBC84B1321A63AC7383929F0D4AE4AED113DB`。
- MCP 在同步渲染 696 张截图期间发生 WebSocket 重连并写入工具自身警告；验收报告仍为错误/待修警告 `0/0`。回归结束后清空工具传输提示并复核 Unity Console 项目错误/警告 `0/0`。
- 本阶段音频、粒子、UI 纯交互、统一表现、扩展角色动画、源缺陷审计与最终 UI 全量回归均已完成；全程未读取、启动或修改 `steam_game`。

## 下一步（当前纯前端阶段收口之后）

1. 可继续做不依赖单机数据的原生滚动/分页参数取证，补齐当前冻结的 `235` 个 ListView/ScrollView/PageView 行为容器。
2. 可继续处理 `STLITI.TTF` 合法源文件与 16 个节点绑定，但必须先由源项目提供字体及授权；不得使用相似字体替代。
3. 业务触发、技能动态选择、协议、服务器、存档、地图切换继续冻结；建议新开任务从独立 G0 开始。

## 2026-08-12 原生滚动/分页参数取证与安全行为迁移

- 本轮只读取 `client/ProjectX` 的 CSB、Lua 与 Cocos2d-x C++ 源码；原生客户端只通过官方 Computer Use 启动。未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档、地图切换、业务状态或假业务数据。
- 为保持 `client` 只读，在 `unity_game/.local/native_scroll_evidence_20260811` 建立原生运行时副本；`client/ProjectX/src/UnityMigration/CocosUiDump.lua` 保持原 SHA-256=`677911D96AA6440C399C50C40797A1C48567E6E9916F8466FDB6B040140F98E3`。临时项目根 `src`/`res` 联接与 `ui_dump_request.lua` 已清理。
- 相关 CSB `117`：原生 `CSLoader` 成功 `113`、失败 `4`。成功节点参数完整 `229/235`，冻结 `6` 个原生加载失败节点；没有猜方向、inner-container、边界或当前页。
- 已证明容器：`ListView 213`、`ScrollView 13`、`PageView 3`；方向：竖向 `99`、横向 `129`、双向 `1`。原生字段包含 viewport/inner-container 尺寸、inner 当前位置、最小/最大边界、bounce、inertia、clip、scrollbar、ListView layout/margin/gravity/itemCount，以及 PageView currentPageIndex/阈值。
- C++ 语义来源已哈希固化：`UIScrollView.h/.cpp` 与 `UIPageView.cpp`；方向枚举为 `NONE=0/VERTICAL=1/HORIZONTAL=2/BOTH=3`，边界使用原 `_contentSize - _innerContainer->getContentSize()` 公式。
- Lua 引用索引：CSB 字面引用节点 `211/229`、`getChildByName` 节点引用 `223/229`、同文件完整 CSB→节点链 `114/229`；未命中项只保留“原生 CSB 节点参数链”，不伪造 Lua 业务链。
- 节点级原生清单：`Generated/CocosUi/ScrollPaging/cocos_scroll_paging_native_evidence.json`，SHA-256=`BAC2A7B990A79D572ABD25B383EA7C99F5F1F6C80188746EBE715F9D779637A3`；原始新转储位于 `Generated/CocosUi/ScrollPaging/NativeRaw`。
- Unity 已绑定 `229/229`：`ScrollRect 229`、`CocosUiScrollProxy 229`、`CocosUiPageController 3`、`RectMask2D 235`；原节点元数据 `12177/12177` 保留。使用虚拟 Content 驱动直接子节点位移，不重排、不改原节点层级，并已接入 `CocosUiPrefabBuilder` 以便未来重建恢复。
- 构建入口：`ProjectX/Cocos UI Scroll Paging/Build Source-Proven Migration`；构建报告 `Generated/CocosUi/ScrollPaging/cocos_scroll_paging_build_report.json`，SHA-256=`9925A3A70746E91A83A1C455D0653935E2FF32E9BC520E55F42DEE70C2804F84`。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiScrollPagingAcceptance.unity`；Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiScrollPagingAcceptance.prefab`。
- Play Mode：竖/横拖动、裁剪、原生边界、页切换、本地滚动/分页回调全部通过；回调 `scroll=3/page=1`，错误/警告 `0/0`。运行报告 SHA-256=`C77D3B5B354048FE72054A20C68716F323152D3275566903E3A9C6CD716956F3`。
- 三分辨率新截图 `3/3`：`1280x720` SHA-256=`81399865A43B75F952B2BED90D25828FB550B5BD0DBF0F9C6A7EFCEC0C6380B0`、`1920x1080` SHA-256=`A48C1456FAC3B038D484C29A5BA44671F6C040FB287FE4E2BF01E128D3AF83DB`、`2560x1440` SHA-256=`E39C031C96A5D93E5A8D564105FBEB1522C5E85FAA73CC6958E6835F37B611FB`；截图目录 `Assets/ProjectX/Migration/Evidence/CocosUiScrollPaging`，捕获报告 SHA-256=`EF70E612D3EBFD703F978E8A0677653068AAC457B09623125AB58CA4F0B5B557`。
- 最终全量 UI 回归只执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、正式截图 `696/696`、问题截图 `0`、错误/待修警告 `0/0`、信息 `1321`。
- 最终报告：`Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，生成时间 `2026-08-12 00:00:17 +08:00`，SHA-256=`2A06C1EDE37DD5042B0D86454C1E8F1EC0BD6020078BC651CC7A2EEEC8FE347D`。
- 项目树无 `.git`，因此本轮没有可用 Git 状态；未提交、未推送，并按明确文件白名单保留全部无关内容。

## 下一步（滚动/分页迁移之后）

1. 6 个冻结节点只有在 4 个 CSB 能被原生 `CSLoader` 成功加载并产生本任务级新证据后才能迁移；当前不得用同名节点或 Unity 参数兜底。
2. 当前只迁移纯前端滚动/分页行为；动态列表数据、PageView 动态加页、Lua 回调、协议与业务状态继续冻结。
3. 若继续下一项纯前端迁移，必须从新 G0 开始，不复用本轮截图、运行报告或 SHA 作为新证据。

## 2026-08-12 229 个真实滚动/分页节点运行矩阵

- 本轮只修改 `unity_game` 纯前端验收与绑定资产；未读取、启动或修改 `steam_game`，未启动原生 Cocos，未接 Lua 业务、协议、服务器、存档、地图切换、业务状态或假业务数据。
- 新建独立场景 `Assets/ProjectX/Migration/Scenes/CocosUiScrollPagingNodeMatrixAcceptance.unity` 与 Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiScrollPagingNodeMatrixAcceptance.prefab`；构建入口为 `ProjectX/Cocos UI Scroll Paging/Build 229 Node Runtime Matrix`。
- 真实节点矩阵使用 `113` 个正式 Prefab，逐项实例化并验证 `229/229` 个源参数已证明节点；构成 `ListView 213`、`ScrollView 13`、`PageView 3`，方向 `竖 99 / 横 129 / 双向 1`。
- 修正源裁剪参数绑定：保留全部 `235` 个 `RectMask2D` 组件，但 `enabled` 严格按原生 `clippingEnabled` 设置；已证明节点为 `152` 开启、`77` 关闭，不再把源关闭裁剪的容器强制启用。
- 静态构建门禁：序列化/应用/源配置验证 `229/229/229`，触摸 `170` 开启、`59` 关闭，冻结节点仍为 `6`；错误/警告 `0/0`。构建报告 `Generated/CocosUi/ScrollPagingNodeMatrix/cocos_scroll_paging_node_matrix_build_report.json`，SHA-256=`689400C30329BA8431C491B092435C85870C857471712BDFF0297D30C17FE722`。
- Play Mode 真实节点门禁：节点 `229/229`，可触摸节点拖动 `170/170`，边界/Bounce/Inertia/裁剪/本地回调全部逐节点通过；元数据层级、兄弟顺序、坐标恢复均 `229/229`；失败节点与失败截图 `0`。
- 3 个真实 PageView 的原生页数为 `0/1/1`，当前页与越界保持 `3/3`；没有可由源证明的多页切换样本，因此动态加页和真实多页切换继续冻结，没有制造页面。
- 运行报告 `Generated/CocosUi/ScrollPagingNodeMatrix/cocos_scroll_paging_node_matrix_runtime_report.json`，SHA-256=`19A02F0011A44F8D0AA3809099156014DC5D7ABB013859077ED9395A67D883C0`。
- 三分辨率新证据位于 `Generated/CocosUi/ScrollPagingNodeMatrix/Screenshots`：`1280x720` SHA-256=`4E2A3061CF73B42235B60E6F2976997C658440358BB0B96C4E10BE2C9D0737D0`、`1920x1080` SHA-256=`48A0ACBE4177024C7262C72D58CDE20B14CA8C5C7A5354D22C8942E96417CCFA`、`2560x1440` SHA-256=`308185B9D5436FD4F4FAD476C3C55C38C1A8A3A260283DEE3E2AFBA4D4D9540B`。
- 最终全量 UI 回归只执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。MCP 在同步渲染期间超时，但同一次后台任务完成并刷新报告：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、截图 `696/696`、问题截图 `0`、错误/待修警告 `0/0`、信息 `1321`。
- 最终报告 `Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，生成时间 `2026-08-12 07:26:36 +08:00`，SHA-256=`E8C707A5F5FB1AEA169606EC98F117861D4048E962547920F06183333253FBCF`；最终 Unity Console 项目错误/警告 `0/0`。
- 新增运行代码 `Assets/ProjectX/Migration/Runtime/CocosUiScrollPagingNodeMatrixAcceptance.cs`，新增编辑器构建器 `Assets/ProjectX/Migration/Editor/CocosUiScrollPagingNodeMatrixBuilder.cs`；修改 `CocosUiScrollPagingBindingIndex.cs` 仅用于按源裁剪开关绑定。项目树无 `.git`，未提交、未推送，保留无关内容。

## 下一步（229 节点运行矩阵之后）

1. 6 个冻结节点继续等待 4 个源 CSB 能被原生 `CSLoader` 成功加载并产生新任务证据；当前不得用同名节点、Unity 参数或猜测值补齐。
2. PageView 动态加页与多页切换继续等待真实源页面和引用链；不得为验收制造页面。
3. 若继续纯前端迁移，必须开启新任务并从新 G0 生成报告、截图和 SHA；协议、服务器、存档、地图切换和业务状态继续冻结。

## 2026-08-12 嵌套 CSB 路径修复与剩余 6 节点迁移

- 本轮未对 `steam_game` 执行文件读取、启动、交互或修改；原生 Cocos 只通过官方 Computer Use 启动 `unity_game/.local/native_scroll_evidence_20260811` 证据副本。未接 Lua 业务、协议、服务器、存档、地图切换、业务状态或假业务数据。
- 旧失败并非 4 个 CSB 损坏。根因是旧请求从已扁平化 Prefab 名反推 CSB 路径，错误删除了目录分隔符，例如把真实 `csd/Plist/kapaiguaiwuLayer.csb` 写成不存在的 `csd/Plist_kapaiguaiwuLayer.csb`；`CSLoader` 返回 `nil` 后才在转储脚本第 47 行产生二次空对象错误。其余 3 个文件同样遗漏 `zhuangbeiyangcheng/` 子目录。
- 修正后的原生请求使用 4 个真实嵌套路径；官方 Computer Use 运行结果 `ok=4 / fail=0`，原生 stdout/stderr 均为空。新原始证据位于 `Generated/CocosUi/ScrollPagingRecovery/NativeRaw`。
- 新增节点级参数 `6/6`：`ListView 5`、`ScrollView 1`；方向 `竖 2 / 横 4`；触摸 `6` 开启；Bounce `6` 关闭；Inertia `6` 开启；裁剪 `5` 开启、`1` 关闭。原生 viewport、inner-container 尺寸/初始位、min/max 边界、scrollbar、layout/margin/itemCount 均写入新证据。
- Lua 引用结果如实保留：恢复节点的 CSB 字面引用 `0/6`、同名 `getChildByName` 引用 `5/6`、同文件完整 CSB→节点链 `0/6`；没有把顶层同名旧 CSB 或宽泛节点名引用伪造成完整业务链。
- 新原生证据报告：`Generated/CocosUi/ScrollPagingRecovery/cocos_scroll_paging_recovery_native_evidence.json`，SHA-256=`6FA1D06F25586E1E0E6AA236B6973D2DEB65D1E261336064DE681D37B19865AE`。
- Unity 已将 6 个恢复节点加入持久绑定清单：总容器由 `229/235 + 冻结6` 更新为 `235/235 + 冻结0`；全量为 `ListView 218`、`ScrollView 14`、`PageView 3`，方向 `竖101 / 横133 / 双向1`，`ScrollRect 235`、`PageController 3`、`RectMask2D 235`、元数据 `12177/12177`。
- 持久清单：`Assets/ProjectX/CocosAssets/Ui/cocos_ui_scroll_paging_native_manifest.json`，SHA-256=`88509B3361E16DD8411F2FE46FC0F913C9B6D64B2659659DB7089030AEB76FF1`。旧 Source-Proven 与全节点矩阵构建器已改为合并恢复证据并识别 `235+0`，未来重建不会回退到 `229+6`。
- 构建入口：`ProjectX/Cocos UI Scroll Paging/Recover 6 Nested-Path Nodes`；构建报告 `Generated/CocosUi/ScrollPagingRecovery/cocos_scroll_paging_recovery_build_report.json`，SHA-256=`214B7D10E0A13B746B88E1D1BC4BFBB4BF0E034026E4E48D11CE0FA6F0ACFB39`，错误/警告 `0/0`。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiScrollPagingRecoveryAcceptance.unity`；Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiScrollPagingRecoveryAcceptance.prefab`。
- Play Mode：真实节点 `6/6`、拖动 `6/6`、边界/Bounce/Inertia/裁剪/本地回调全部通过；元数据层级、兄弟顺序、坐标恢复 `6/6`，失败节点/失败截图 `0`。运行报告 SHA-256=`84DEA8C987651C5D499940DFD7161700967906DFB312F8DDDDCB976B92004731`。
- 三分辨率新证据位于 `Generated/CocosUi/ScrollPagingRecovery/Screenshots`：`1280x720` SHA-256=`C28AB1F8E9877695F4DEE93D50FC579AB9311F34A1E37F853587E13EFE92AF35`、`1920x1080` SHA-256=`4A3C0C74D436982703A9BF438CF2AB4282A30ECF603C9EF7C7A1B00517D720D6`、`2560x1440` SHA-256=`F878F23F031B72F07CCA2A8561E55BE19A692B17DD095154581FB2CF6EEF7BED`。
- 最终代码状态只使用 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance` 做全量 UI 回归，未调用 `Build And Run`：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、截图 `696/696`、问题截图 `0`、错误/待修警告 `0/0`、信息 `1321`。
- 最终报告 `Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，生成时间 `2026-08-12 07:47:41 +08:00`，SHA-256=`21660820C2EDB3554B569F300B9C5BEA23E4673AB7F998257112C172374904CE`；最终 Unity Console 项目错误/警告 `0/0`。
- 新增 `CocosUiScrollPagingRecoveryBuilder.cs`，并将共用矩阵运行器改为动态节点数/输出目录；项目树无 `.git`，未提交、未推送，保留无关内容。

## 下一步（滚动/分页 235/235 收口之后）

1. 滚动/分页容器迁移缺口已清零；如需统一新任务证据，可运行已更新的全量 `235` 节点矩阵，但不得复用本轮或旧 `229` 截图作为新证明。
2. 3 个 PageView 的真实原生页数仍为 `0/1/1`，动态加页和多页切换继续等待真实源页面及引用链，不制造页面。
3. `STLITI.TTF` 的 16 个字体节点仍等待合法源文件和授权；Lua 业务、协议、服务器、存档、地图切换与业务状态继续冻结。

## 2026-08-12 Cocos UI 图集子图绑定与资源目录治理

- 用户现场问题已复现：`csd_xingongnengLayer/Layer/xingongneng/zhanli/Value/UpImage` 原本错误绑定整张 `ui_commonPlist.png`（`1024×1024`），真实 Cocos `spriteFrame` 为 rect=`(261,704,43,66)`、rotated=`true`、originalSize=`44×66`，对应 `res/UI/ui_common/ui_jineng_shengji.png`。
- 根因是原生 dump 使用 `client/ProjectX/simulator/win32/res` 绝对路径，而 atlas 索引使用 `client/ProjectX/res` 相对路径；旧资源索引因此 `sprites=0`，随后错误回退到整张纹理。Python 与 Unity C# 两侧现统一识别 canonical/source simulator 路径，带有效 rect 的 atlas 帧禁止回退整图。
- 无 plist 的普通 PNG 局部帧也已处理：例如 `Default/LoadingBarFile.png` 实图宽 `200`，原生节点只取 `52×14` 或 `160×14`；只有 rect 与 PNG 全尺寸完全一致时才允许直接纹理。
- 当前资源索引：atlas/局部 Sprite `574`、直接纹理 `76`、Scale9 记录 `359`、未解析 `0`；唯一索引资产 `1009`，索引 SHA-256=`1EA5709E283422C333F532E6F23822EC0585D103A5B4BFFC84FCDF3C065B5B9B`。
- 新安全修复只重绑已有 Prefab 的 Image/Button Sprite，不重建节点，不覆盖 ANI、字体、滚动、分页或交互组件。构建门禁：Prefab `232/232`、图形节点重绑 `6495`、源帧引用 `8474/8474`、唯一使用 Sprite `939`、错误 `0`；报告 `Generated/CocosUi/SpriteFrameRepair/cocos_ui_sprite_frame_repair_build_report.json`，SHA-256=`79E522A8E4B2AA958CF84D8924ACBD85604C1937CBDFAEA4A3F8320DE762EBD8`。
- 资源目录已压平为 `Sprites/<atlas>/文件`、`SpritesScale9/<atlas>/文件`、`Textures/Direct/文件`、`TexturesScale9/Direct/文件`；文件名使用原 basename + 12 位稳定哈希避免同名冲突。四类目录最大子目录深度均为 `1`，绝对路径残留目录 `D_` 为 `0`。
- 全 Assets GUID 审计后，旧结构/错误生成副本 `1321` 个均为索引外且零引用，已删除 `130443166` 字节并清理空目录 `153` 个；索引资产缺失 `0`、残留旧引用 `0`。审计报告 `Generated/CocosUi/SpriteFrameRepair/cocos_ui_asset_directory_audit.json`，SHA-256=`17FC2957CA2F0CDEBDA55E27BD18CC5B42CD8555AA5601791377FDB1C7112DE9`。
- `Assets/ProjectX/GeneratedPrefabs/FeatureSamples` 与 `Assets/ProjectX/Migration/Evidence` 是正式验收产物，不按临时测试数据删除；本轮实际删除仅限可再生成、零引用的旧导入资源和一个无效 `0×438` 临时裁剪图。
- 最终只执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率正式截图 `696/696`、错误/待修警告 `0/0`、信息 `1427`；最终 Unity Console 项目错误/警告 `0/0`。
- 最终报告 `Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，生成时间 `2026-08-12 08:18:02 +08:00`，SHA-256=`7BCBBA1932A5FC34E04DDBA7A9A5B48FAEC2494FDA90DBDF9AA98238B1DE42B1`。
- `csd_xingongnengLayer` 三分辨率新证据：`1334×750` SHA-256=`601CDF7E2D886DF83C5B6B2DE51EE656C911CE8366F4ACE52FB5FF54120418B5`、`1920×1080` SHA-256=`36D5D8FC9344F59C58A296710565C445C89F64B6F7E7AB17BB96610633C85D7F`、`2340×1080` SHA-256=`62BD38276EEE630E9DA4FC699AC1829E09F702E58E5F40783EB70A45E94FC1F0`；`UpImage` 最终资产为 `Assets/ProjectX/CocosAssets/Sprites/ui_commonPlist/ui_jineng_shengji__78c81ac2fd53.png`，尺寸 `44×66`。
- 新增/修改入口：`ImporterV2/tools/prepare_unity_ui_assets.py`、`ImporterV2/tools/audit_cocos_ui_asset_layout.py`、`CocosUiSpriteResourceIndex.cs`、`CocosUiPrefabBuilder.cs`、`CocosUiSpriteFrameRepairBuilder.cs`、`CocosUiAcceptanceRunner.cs`。项目树无 `.git`，未提交、未推送；本轮未读取、启动或修改 `steam_game`。

## 2026-08-12 Cocos UI 图片目录统一合并

- 按资源语义将原 `Sprites`、`Textures`、`SpritesScale9`、`TexturesScale9` 四套目录统一为 `Assets/ProjectX/CocosAssets/Images`：普通图集子帧为 `Images/AtlasFrames/<atlas>`，整图为 `Images/Direct`，九宫格为 `Images/Scale9/AtlasFrames/<atlas>` 与 `Images/Scale9/Direct`。
- 当前索引为图集/局部帧 `574`、直接纹理 `76`、Scale9 `359`、未解析 `0`，唯一资产 `1009`（PNG `1003`、JPG `6`）；全部路径均位于 `Images` 下，最大相对子目录深度 `3`，不再保留源机器绝对路径层级。
- Unity 安全重绑门禁：Prefab `232/232`、重绑图形节点 `6495`、源帧引用 `8474/8474`、唯一使用 Sprite `939`、错误 `0`；报告 `Generated/CocosUi/SpriteFrameRepair/cocos_ui_sprite_frame_repair_build_report.json`，SHA-256=`52186C5F1E04BAF290E1E6BC0CF27FE4873D96893F74134FE143EC6A56DAC837`。
- 删除前全 Assets GUID 审计为旧副本 `1009`、被引用旧副本 `0`、索引缺失 `0`；随后删除 `1009` 个可再生成零引用副本（`16,728,647` 字节），旧四目录全部移除。删除后复核：残留旧资产 `0`、残留旧引用 `0`、索引缺失 `0`；最终审计 SHA-256=`1024845EAE1C30F853629F87A88E7253CFF9A2113D3DB6DDF5B669B4512B2BAD`。
- 汇总证据：`Generated/CocosUi/SpriteFrameRepair/cocos_ui_asset_consolidation_report.json`，SHA-256=`EEF0812BC2AF6945A35D9348E6F40DB4302E7E44635D10AFFBB33E14830B5577`。`csd_xingongnengLayer/.../UpImage` 已引用新路径 `Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_jineng_shengji__78c81ac2fd53.png`，尺寸仍为真实子帧 `44×66`。
- `Assets/ProjectX/GeneratedPrefabs/FeatureSamples` 与 `Assets/ProjectX/Migration/Evidence` 是正式可重复验收资产和证据，不属于可删除测试数据；本轮未删除。实际删除严格限定为索引外且全 Unity 序列化 GUID 零引用的旧导入副本。
- 最终全量回归只执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率正式截图 `696/696`、问题截图 `0`、错误/待修警告 `0/0`、信息 `1427`；全部截图时间为 `2026-08-12 09:23:02~09:24:29 +08:00`，Unity Console 项目错误/警告 `0/0`。
- 最终报告 `Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，SHA-256=`C286CFF8C4C1CF044A68553024042D0A9DCC99A8B373C33BA578FF0D1D88B4B2`。项目树无 `.git`，未提交、未推送，保留无关内容；本轮未读取、启动或修改 `steam_game`。

## 2026-08-12 Cocos UI 安全重导入与资源治理自动门禁

- 新增 Unity 一键入口 `ProjectX/Cocos UI Importer V2/Run Safe Reimport Gates`，严格串行执行：从 `client/ProjectX/res` 生成真实 Images 索引、导入 Sprite/Border、修复并验证 232 个 Prefab 的 SpriteFrame、重建 Common 与纯交互额外序列化引用、运行严格资源治理；任一步失败立即停止并写失败报告，不自动删除资源，也不调用 `Build And Run` 或全量回归。
- 资源生成器默认源已由历史 `steam_game/game/res` 改为 `client/ProjectX/res`，直接运行脚本也不会误触禁区；本轮未读取、启动或修改 `steam_game`。
- 一键门禁最终 `5/5` 通过、错误 `0`：索引 SpriteFrame `574`、Direct `76`、Scale9 `359`、未解析 `0`；SpriteFrame 修复 Prefab `232/232`、源帧 `8474/8474`；流水线报告 `Generated/CocosUi/SafeReimport/cocos_ui_safe_reimport_report.json`，SHA-256=`FAF9E68CAC4EA61D9DD835FB77B3D504D22456505187D224B2C520B9998242E5`。
- 严格治理门禁：索引资产 `1009`，旧目录复生、索引外路径、重复索引路径、缺失 Meta/GUID、重复 GUID、缺失索引资产、残留旧引用、可安全删除候选和治理错误均为 `0`；Images 最大相对深度 `3`。报告 `Generated/CocosUi/SpriteFrameRepair/cocos_ui_asset_directory_audit.json`，SHA-256=`A40748199796D57DCC5EFA5AE3C92C8A3FC6AF4DDC2292F87F057B526628BECF`。
- 内容重复完成分类：`227` 组中 `226` 组是同纹理不同 Border 的必要 Scale9 变体；`1` 组为 Cocos 源中两个不同图集帧内容相同但源身份和引用链不同，继续保留，不当垃圾合并。
- 测试/验收资产清单：`FeatureSamples` 正式资产 `16` 个、`Migration/Evidence` 正式证据 `29` 个，均保留；Images `1009` 个为可再生成但已引用资产，保留；本轮安全删除候选 `0`。视觉检查产生的无效空白 SceneView 临时截图已删除，有效修复证据保留。
- 修复纯交互构建器的迁移前旧断言：正式 Prefab 当前为 `RectMask2D 235 / ScrollRect 235 / CocosUiPageController 3 / 源参数证明容器 235 / deferred 0`，错误/警告 `0/0`。报告 `Generated/CocosUi/Interactions/cocos_ui_interaction_build_report.json`，SHA-256=`9044A4ABF881C140C0B7BD90F46B80BBEAF8EFEF5CE0B7EE9ECB589818CA1915`。
- 修复验收场景 Toggle 样例拉伸：旧构建器把 `46×46` 普通复选框 Sprite 拉至 `360×120`；源没有 Scale9 证据，因此未制造九宫，而是改为独立容器背景并按源 Sprite 原生方形尺寸等比显示。证据 `Assets/ProjectX/Migration/Evidence/CocosUiInteractions/CocosUiInteractionToggleFixed.png`，SHA-256=`C21D3286001B467015F01FF325834D8E38D204EDBF853F7257A1D9D626B90B06`。
- 最新代码完成后，最终只执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率正式截图 `696/696`、问题截图 `0`、错误/待修警告 `0/0`、信息 `1427`；截图时间 `2026-08-12 09:44:00~09:46:53 +08:00`，Unity Console 项目错误/警告 `0/0`。
- 最终报告 `Generated/CocosUi/Acceptance/cocos_ui_acceptance_report.json`，SHA-256=`44D55A741E6E72D34FA54DF571FA28E7CC697334E7B5F5B98223C97D1008F74E`。新增 `CocosUiSafeReimportPipeline.cs`，修改 `CocosUiInteractionAcceptanceBuilder.cs`、`prepare_unity_ui_assets.py`、`audit_cocos_ui_asset_layout.py`；项目树无 `.git`，未提交、未推送，保留无关内容。

## 2026-08-12 CSB/Lua/C++ → Prefab/节点/资源权威映射

- 新增只读静态取证工具 `ImporterV2/tools/build_cocos_ui_authoritative_mapping.py`；唯一读取范围为 `client/ProjectX`、`unity_game/Generated/CocosUi` 与 Unity `Assets/ProjectX`，不执行 Lua 业务，不读取、启动或修改 `steam_game`。严格入口：`python unity_game/ImporterV2/tools/build_cocos_ui_authoritative_mapping.py --workspace D:\xuancai\Project-kapai --strict`。
- 权威映射门禁通过：Dump/CSB `232/232`、Prefab/GUID `232/232`、节点路径 `12177/12177`、资源引用 `8475`（精确 `7695`、Prefab 实际 GUID/变体集合 `780`、未分类 `0`），CSB 源路径与 Prefab 路径冲突均为 `0`。
- Lua 静态取证扫描 `538` 个文件：字面 `createNode 213`、`createTimeline 9`、`getChildByName 6210`，动态 CSB 表达式 `20`、动态子节点表达式 `89`、`clone 317`、`addChild 645`、字面资源路径 `691`。动态表达式仅登记风险，不猜测运行值。
- 232 个迁移范围外仍有 3 条真实 Lua 字面缺口警告：`View/KaPaiPet/PetBagPetSubUI.lua:28 → csd/yingxiongbeibaoUI.csb`、`View/tmp/CultivateJingLianUI.lua:40 → csd/zhuangbeijinglian.csb`、`View/tmp/CultivateJueXingUI.lua:41 → csd/zhuangbeijuexing.csb`。其余历史短路径通过唯一 basename 映射到真实子目录 CSB；未制造替代 Prefab。
- C++ 不复制进 Unity `Assets`；权威表记录并锁定三条原引擎语义源码及 SHA：`CSLoader.cpp`=`2CC502EA4731B26BAC65C32AD20F743B80A59D9F70CC8ECE426ADF8390708CD7`、`CCNode.cpp`=`C37D96567676530E8A2E3941EC4E7B36E644FEE26A9BCE11F43AE7732D71E4C1`、`UIScrollView.cpp`=`300DE6FB6CBC7F398176F301EC38108301BA06C0573A80D459F6CEABE612634E`。
- `STLITI.TTF` 合法源由用户确认为 `client/ProjectX/res/STLITI.TTF`，文件 `4,111,960` 字节，SHA-256=`CF135C073D731EF7E7AE86E715B7EFCCAD41FE915D620BFF393A07D70A190865`；技术来源缺口已关闭，商业授权证明仍作为项目外法务材料管理。
- 权威总表 `Generated/CocosUi/AuthoritativeMapping/cocos_ui_authoritative_mapping_manifest.json`，`11.61 MiB`，SHA-256=`EA1B485901E06221EEDFFA929E5AC0277092880DE6898E0BD88850E48BF10D3F`；摘要报告 SHA-256=`5374D6E62C040BD496B73126267BC9EB154724A02117B1A661E5F8FEAFE7A010`。
- 新增 Unity 只读注册表 `Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset`，源 `232`、节点 `12177`、重复源/缺失 Binding/查询失败=`0/0/0`，资产 SHA-256=`9EC861E183F32FF0FE54C58635DCFF16816CA97920689FA3CFA766E2C74B6CE3`；注册表报告 SHA-256=`2C68E26542F4CF35D44013A444558B82474478F8E5057E6805A6BBE38731655F`。
- `CocosUiBinding.FindOriginalChildByName` 通过原 Cocos 完整路径查询，Unity ScrollRect/PageView helper 不进入 Lua 兼容视图。独立验收：直接子节点 `11945/11945`、失败 `0`、helper 暴露 `0`、三分辨率截图 `3/3`；场景 `Assets/ProjectX/Migration/Scenes/CocosUiAuthoritativeMappingAcceptance.unity`，报告 SHA-256=`BAEE8629FE9E66595DAC715D59A48331D0C9841109A12C04DAE72A636CFB170A`，截图位于 `Generated/CocosUi/AuthoritativeMapping/Screenshots`。
- 最终全量回归只执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`，Unity Console 错误/警告 `0/0`。最终报告生成时间 `2026-08-12 10:18:35 +08:00`，SHA-256=`A2C869B28F6E9C0EE382D7941CC7F82B137901C31AE9F2452D821AC20A3E2512`。
- 新增/修改：`CocosUiAuthoritativeRegistry.cs`、`CocosUiAuthoritativeRegistryBuilder.cs`、`CocosUiAuthoritativeMappingAcceptanceBuilder.cs`、`CocosUiBinding.cs`、权威注册表/场景/验收 Prefab；项目树无 `.git`，未提交、未推送，保留无关内容。

## 2026-08-12 动态 Lua 路径、模板复制、挂接与生命周期兼容矩阵

- 本轮完整读取 `HANDOFF.md`、权威映射报告/验收报告、最终 UI 报告并核对 Unity 状态后，从新门禁开始；只读取 `client/ProjectX` Lua 与 Cocos2d-x C++ 源码，只修改 `unity_game`，未读取、启动或修改 `steam_game`，未执行 Lua、协议、服务器、存档、地图切换或业务状态，也未制造 Unity 假业务数据。
- 新增严格静态取证入口：`python unity_game/ImporterV2/tools/build_cocos_ui_dynamic_compatibility_matrix.py --workspace D:\xuancai\Project-kapai --strict`。每条记录包含源文件、行号、最近函数声明、调用上下文、字面赋值证据、候选 CSB、候选原节点模板、证明状态与分类；变量名本身不作为取值证据。
- 权威词法基线精确保持：动态 CSB `20/20`、动态 `getChildByName 89/89`、`clone 317/317`、`addChild 645/645`，总记录 `1071`。证明状态：`source-proven=404`、`bounded-source-candidates=337`、`unresolved-static=236`、注释中非活动命中 `94`；没有把通用框架入口、注释或 Lua 表数据 `clone` 冒充 UI 节点行为。
- 分类结果：模板复制 `230`、源证明的动态列表/容器模板挂接 `115`、源证明前端动态查询 `99`、前端或运行容器但静态未闭合 `389`、业务数据驱动 `63`、Lua 数据 clone `7`、无法静态证明 `74`、非活动注释 `94`。业务数据/协议相关冻结 `70`，仅有界或未证明项继续冻结；不会因文件内存在 CSB 就宣称每个 addChild 的父子路径已闭合。
- 静态总表：`Generated/CocosUi/DynamicCompatibility/cocos_ui_dynamic_reference_manifest.json`，SHA-256=`ACC81FF728FB37DF7730480D2E110E92E5EED95ED8F940DF54EBBF514CE758EE`；摘要 SHA-256=`B3C30543652DB6F33AC142A26FEC6288D133ECC921882C3300962FE7C0DD51F1`。C++ 语义锁定：`CCNode.cpp` SHA-256=`C37D96567676530E8A2E3941EC4E7B36E644FEE26A9BCE11F43AE7732D71E4C1`，`UIWidget.cpp` SHA-256=`826E972471D2864F19240C6F895F5FEE102804F3ACBFC8D6E5D0C4C3D5EC8794`。
- 新增 `CocosUiCompatibilityRuntime`，提供指定纯前端接口：`LoadByCsbPath`、`FindByCocosPath`、`FindOriginalChildByName`、`CloneOriginalTemplate`、`AddOriginalChild`。查询、clone 与 addChild 均要求原 `CocosNodeMetadata`；Unity ScrollRect/PageView helper 不进入兼容视图。`AddOriginalChild` 拒绝已有父节点、自身/循环层级和非原节点对象；不模拟 Cocos 业务数据。
- 独立场景：`Assets/ProjectX/Migration/Scenes/CocosUiDynamicCompatibilityAcceptance.unity`；独立 Prefab：`Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiDynamicCompatibilityAcceptance.prefab`；构建入口：`ProjectX/Cocos UI Dynamic Compatibility/Build Runtime Matrix`。构建报告 SHA-256=`8F63063F569FC3160F9BF9B7D8A87D950D7F04D5A7882AA3783AEBEEF17F85F2`，错误/警告 `0/0`。
- 新 Play Mode 运行矩阵使用源证明样本 `ActivityLayer → BtnList/Button`，连续执行三轮：`create/show/hide/reopen/destroy=3/3`，clone 后 Cocos 路径身份 `3/3`，addChild 父子关系 `3/3`，重复进入无残留 `3/3`，重复本地回调绑定拒绝 `3/3`，回调实际调用 `3`，helper 暴露 `0`，错误/警告 `0/0`。运行报告 SHA-256=`EE6E3E43973AED8833675FB481334CF01A59276634AAA34A96F638738762250C`。
- 三分辨率本任务新截图：`Generated/CocosUi/DynamicCompatibility/Screenshots`；`1334×750` SHA-256=`35E7326D5E88E66C366AAECC75FE02935A17282FA0F1AE615185464FC64996C0`、`1920×1080` SHA-256=`FE72E1C34A9F24D830FA41F2AC6E799DAAAD7EB0619E27DB3F609AEFD8D53EF2`、`2340×1080` SHA-256=`38A17EFF31FBFD87ACE41922B07CB7DC9ED0BCC132A1684D3088BDB1701EA439`。
- 3 条真实缺失 CSB 继续冻结且没有生成替代 Prefab：`PetBagPetSubUI.lua:28 → csd/yingxiongbeibaoUI.csb`、`CultivateJingLianUI.lua:40 → csd/zhuangbeijinglian.csb`、`CultivateJueXingUI.lua:41 → csd/zhuangbeijuexing.csb`。
- 最终全量 UI 回归只调用一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。MCP 同步调用在截图阶段超时，但同一次后台任务完成并刷新报告：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、正式截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-12 10:38:25 +08:00`，SHA-256=`21F400179CE8A0E95D914BCB7D7CAEBCC4B74001FEDB2655B13B44B1CE91AE6B`。最终 Unity Console 项目错误/警告 `0/0`。
- 准确恢复动作：先重跑上述 Python `--strict` 入口；通过后在 Unity 执行 `ProjectX/Cocos UI Dynamic Compatibility/Build Runtime Matrix`，打开独立场景并进入 Play Mode，等待 `cocos_ui_dynamic_compatibility_runtime_report.json` 刷新；运行报告通过后，最后且仅最后执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`。任一门禁失败即停在该门禁，不进入下一步。

## 下一步（动态纯前端兼容矩阵之后）

1. `bounded-source-candidates=337` 与 `unresolved-static=236` 继续等待调用者参数、分支条件或真实运行证据；不得按变量名、同名节点或单文件 CSB 粗略猜值。
2. 数据驱动列表只保留空态、模板身份、层级、裁剪、生命周期和本地回调能力；真实数据填充、Lua 回调、协议、服务器、存档、地图切换与业务状态继续冻结。
3. 只有源项目补齐并确认 3 个缺失 CSB 后，才能从新的门禁生成 Prefab 与运行证据；当前 Unity 不兜底。

## 2026-08-12 有限动态子节点路径闭合与逐路径运行矩阵

- 本轮继续遵守只读 `client/ProjectX`、只修改 `unity_game` 的边界；未读取、启动或修改 `steam_game`，未执行 Lua，未接协议、服务器、存档、地图切换、业务状态，也未制造列表数据或 Unity 假业务数据。
- 新增严格有限数据流入口：`python unity_game/ImporterV2/tools/refine_cocos_ui_finite_dynamic_paths.py --workspace D:\xuancai\Project-kapai --strict`。仅求值字面数字循环、字面字符串拼接、单个 `%d` 的 `string.format` 与字面字符串表；通过真实 `createNode` 根、别名和字面 `getChildByName` 链建立父路径。变量名、函数参数、外部常量、业务集合长度及 `pairs/ipairs` 数据均不作为取值证据。
- 上阶段尚未证明的活动动态子节点调用共 `43` 条；本轮由源代码有限闭合 `30` 条、有限节点名 `161` 个、去重后的精确运行路径 `153` 条，覆盖 `12` 个真实源界面；剩余 `13` 条保持冻结。摘要报告 `Generated/CocosUi/DynamicPathClosure/cocos_ui_finite_dynamic_path_report.json`，SHA-256=`7E9F23A270E90F6129E841E8A700A15AD85422F842E4E8722A70B5EC3B2C2E87`；精确清单 SHA-256=`722507AC0248E2A713BE75F3F5AEAB9C60340F8898090749E23CBF457E942B35`。
- 剩余 `13` 条的真实原因：`Common/Utils.lua` 通用调用参数 `3` 条、`ViewBase.nodeName` `1` 条、战斗运行时节点/外部边界 `4` 条、`MainUI` 函数参数 `1` 条、`SkillUI` 的 `pairs(skillIds)` `1` 条、`NationalDayGiftUI` 的业务集合长度/调用者模板 `3` 条。未按同名节点、附近 CSB 或变量名补值。
- 新增独立场景 `Assets/ProjectX/Migration/Scenes/CocosUiFiniteDynamicPathAcceptance.unity`、Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiFiniteDynamicPathAcceptance.prefab`，构建入口 `ProjectX/Cocos UI Dynamic Compatibility/Build Finite Path Matrix`。构建门禁：调用 `30`、节点名 `161`、精确路径 `153`、源界面 `12`、错误/警告 `0/0`；构建报告 SHA-256=`E683FD199C4F676AB478BE9C140A7D3FF6B6428A14836F6CB63E3E92B799F1E6`。
- Play Mode 逐路径门禁：精确路径 `153/153`；`FindOriginalChildByName`、clone 路径身份、`AddOriginalChild` 父子关系、销毁后层级恢复均 `153/153`；源界面 create/show/hide/reopen/destroy 生命周期 `12/12`；重复本地回调绑定拒绝 `153/153`；Unity helper 暴露 `0`；错误/警告 `0/0`。运行报告 `Generated/CocosUi/DynamicPathClosure/cocos_ui_finite_dynamic_path_runtime_report.json`，SHA-256=`C796F7AA576DB77D2DCD47248F7968FCC5CBDA455CB393786F8B87537BC6A056`。
- 三分辨率新截图位于 `Generated/CocosUi/DynamicPathClosure/Screenshots`：`1334×750` SHA-256=`757BAE84F985C1B78AA437487A621F65CCF0FB94EE2EE1A5BE53B87F8277FCF8`、`1920×1080` SHA-256=`239FB6F1775B0DFB0DFBF7CA275373E2FCE17AE2E8413CE81B41FA4F5A3CA635`、`2340×1080` SHA-256=`31C1C862353526EA166339E79B48CA37B7086EDC1646D399DDFD3D431F8A530F`；已目视复核 1920×1080 PASS 画面与计数一致。
- 首次 Play Mode 转换持续停留在 `is_changing=true`，无新报告且 Console 无项目错误；安全退出 Play 后，等待 Editor idle 并对同一场景重试一次即通过。准确恢复动作：若同样现象再次出现，只停止 Play、等待 `is_playing=false/is_changing=false/is_compiling=false`，再重试独立运行矩阵；不得跳过运行门禁或提前执行全量回归。
- 最终且仅最终调用一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。MCP 同步调用在渲染阶段超时，但同一次后台任务完成并刷新新报告：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-12 10:56:30 +08:00`，SHA-256=`8BF9A12C3F54B5EAAF2F3778B5BDD141AD8B7EDB129FA885C01A959AAA494D2F`。最终 Editor idle、非 Play、非编译，Unity Console 项目错误/警告 `0/0`。
- 新增 `ImporterV2/tools/refine_cocos_ui_finite_dynamic_paths.py`、`CocosUiFiniteDynamicPathAcceptance.cs`、`CocosUiFiniteDynamicPathAcceptanceBuilder.cs` 及独立场景/Prefab/报告；项目树无 `.git`，未提交、未推送，保留无关内容。

## 下一步（有限动态路径闭合之后）

1. 可继续对 clone/addChild 的跨文件构造器、委托与调用者实参做显式参数绑定；只有调用点字面实参或完整来源链能够闭合时才提升证明状态，不做名称推断。
2. 当前 `13` 条动态子节点、业务集合长度、战斗运行对象、PageView 动态加页及真实数据填充继续冻结；仅验证空态、模板身份、层级、裁剪、生命周期与本地回调。
3. 3 个真实缺失 CSB 继续冻结，不生成替代 Prefab；下一阶段必须从新 G0 生成新的静态报告、运行报告、截图和最终回归 SHA。

## 2026-08-12 跨文件 clone/addChild 显式调用者绑定矩阵

- 本轮从新 G0 读取最新交接、动态清单、有限路径报告和 Unity 状态；只读 `client/ProjectX/src` Lua 与既有权威清单，只修改 `unity_game`。未读取、启动或修改 `steam_game`，未执行 Lua，未接协议、服务器、存档、地图切换、业务状态，也未制造列表条目或假业务数据。
- 新增严格入口：`python unity_game/ImporterV2/tools/trace_cocos_ui_clone_addchild_callers.py --workspace D:\xuancai\Project-kapai --strict`。仅跟踪字面 `CSLoader:createNode` 根、字面 `getChildByName/getChildByTag`、赋值别名、函数形参和精确冒号调用实参；变量名、类型猜测、业务集合、数据选择模板、导入常量和运行图形不作为证明。
- G1 基线保持为活动未闭合 `524`：clone `77`、addChild `447`；其中直接依赖函数参数 `107`。严格闭合 clone 调用 `21/77`、精确模板变体 `24`，其中跨文件显式调用者绑定 `12`；调用者有限家族 `3`（每个均有两个精确实参路径），未闭合 clone `56`，分类为无法静态证明 `44`、业务数据 clone `7`、业务数据驱动 `5`。
- 精确 clone/addChild 配对形成 `11` 个运行案例，全部由源码明确挂到 `cc.TableViewCell:new()`：`ActivityRankingLayer` 的 `Ranking/Recharge`、`DrawCardsLayer` 的 `IconBg`、`FishLayer` 的 `Item_Team/yulan/Item`、`GodTreeLayer` 的 `DecRow`、`ShopLayer` 的 `Item`、`TheChartsLayer` 的 `Name/TextPanel`、`ZhuanpanLayer` 两个记录区的 `Text`。没有把模型、粒子、动态文本或业务选择对象当成原节点模板。
- 静态摘要 `Generated/CocosUi/CallerBinding/cocos_ui_clone_addchild_caller_report.json`，SHA-256=`B1EC7481FEBA93A24EBE14D96862E6F8D8A47723D3851E55C73F2EBF38C170DB`；逐调用链清单 SHA-256=`5249B6ED2FEA3B6545FF796B2F077F80B1B72D55582AFC3A8122B923BFE88959`。清单逐项保留源文件、函数、clone/addChild 行号、调用者实参证据、CSB、完整模板路径和父容器身份。
- `CocosUiCompatibilityRuntime` 新增纯前端瞬态 Cocos 容器能力：`CreateTransientContainer/DestroyTransientContainer`；`AddOriginalChild` 只接受原 `CocosNodeMetadata` 父节点或由当前 runtime 创建并持有的 `CocosUiTransientContainer`。瞬态容器故意不带原节点元数据，因此 `FindByCocosPath/FindOriginalChildByName` 不会暴露它，也不能把任意 Unity helper 当作 Cocos 节点。
- 新增独立场景 `Assets/ProjectX/Migration/Scenes/CocosUiCallerBindingAcceptance.unity`、Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiCallerBindingAcceptance.prefab`，构建入口 `ProjectX/Cocos UI Dynamic Compatibility/Build Caller Binding Matrix`。构建门禁：clone 调用 `21`、模板变体 `24`、跨文件 `12`、运行案例 `11`、源界面 `7`、错误/警告 `0/0`；构建报告 SHA-256=`43ADA3331961A03F280BC7ECFF3A0B2F0996725A64FE9CCC34B17917DEE47704`。
- Play Mode：模板定位、clone 路径身份、`cc.TableViewCell` 身份、addChild 父子关系、销毁后层级恢复、重复本地回调绑定拒绝均 `11/11`；create/show/hide/reopen/destroy 生命周期 `7/7`；helper 暴露 `0`、瞬态容器泄漏 `0`、错误/警告 `0/0`。运行报告 `Generated/CocosUi/CallerBinding/cocos_ui_clone_addchild_runtime_report.json`，SHA-256=`89290BD7AC7B6FC22102A42A4C4728149DBD652994FFD8FF3EC3E016093F2604`。
- 三分辨率新截图位于 `Generated/CocosUi/CallerBinding/Screenshots`：`1334×750` SHA-256=`B0B0A872709846047D8F7E00C6C9828712F9A6B499397E78967CE1A171AE9AE9`、`1920×1080` SHA-256=`DA7B59260497F0902862EA6FF8E36F6AED73FC8E1596D9ACA75BD1ACC6E0C608`、`2340×1080` SHA-256=`71F4A1B00E72C73F7B41AA1B7C40915F587A66D5824B6353E53E22BFF84A3D21`；已目视复核 1920×1080 PASS 画面与报告计数一致。
- 首次脚本刷新只请求编译但未把新文件纳入 AssetDatabase，产生 `CocosUiTransientContainer` 未找到的编译错误；停在 G3，通过 `force/all` 刷新并等待 domain reload 后错误清零，再执行构建。Play 报告完成后 Editor 状态仍短暂显示 `is_changing=true`，安全停止 Play 后恢复 idle。准确恢复时必须先确认 `is_playing=false/is_changing=false/is_compiling=false` 与 Console `0/0`，不得跳过编译或运行门禁。
- 最终且仅最终执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。同步调用超时后未重试，等待同一次后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-12 11:21:23 +08:00`，SHA-256=`07F1E721E725DD01083A903F4DD41E1501E6A0A50BA0FABAA22054705F0420F5`。最终 Editor idle、非 Play、非编译，Unity Console 项目错误/警告 `0/0`。
- 新增 `trace_cocos_ui_clone_addchild_callers.py`、`CocosUiTransientContainer.cs`、`CocosUiCallerBindingAcceptance.cs`、`CocosUiCallerBindingAcceptanceBuilder.cs` 及独立场景/Prefab/报告；修改 `CocosUiCompatibilityRuntime.cs`。项目树无 `.git`，未提交、未推送，保留无关内容。

## 下一步（显式调用者绑定矩阵之后）

1. 可继续对剩余 `56` 个 clone 做“同类字段赋值顺序 + 初始化方法调用顺序”闭合；必须证明初始化在 clone 前执行，并将多分支路径逐一列出，不能只因同文件存在同名节点就提升状态。
2. 未与 clone 配对的直接 addChild 继续按运行图形、业务数据、协议依赖和纯前端容器分类；只有父节点与子节点两端均有完整来源链时才进入 Unity 运行矩阵。
3. 业务选择模板、模型/粒子/动态文本、真实列表数据、Lua 回调、协议、服务器、存档、地图切换继续冻结；3 个缺失 CSB 仍不生成替代 Prefab。下一阶段必须重新生成静态报告、运行报告、截图和最终回归 SHA。

## 2026-08-12 clone 字段初始化顺序闭合与运行矩阵

- 本轮从新的 G0 读取最新交接、调用者绑定清单、权威映射与 Unity 状态；只读 `client/ProjectX/src` Lua，只修改 `unity_game`。未读取、启动或修改 `steam_game`，未执行 Lua，未接协议、服务器、存档、地图切换、业务状态，也未制造列表条目或 Unity 假业务数据。
- 新增严格入口：`python unity_game/ImporterV2/tools/trace_cocos_ui_clone_initialization_order.py --workspace D:\xuancai\Project-kapai --strict`。只接受唯一字面 `CreateUINode/CSLoader:createNode` 根、唯一原节点路径、简单实例字段、构造器 `New → Init → return`、唯一初始化调用路线和 clone 前字段赋值；多条调用路线、运行图形、业务数据与无法闭合路径继续冻结。
- 上阶段剩余 clone `56` 条中，新闭合 `12` 条调用、`11` 个唯一模板、`7` 个真实 CSB，其中源码明确 clone 后挂入 `cc.TableViewCell` 的 addChild 模板 `2` 个。`PetZhengRongUI` 的真实嵌套链 `Init → InitControlUI → InitUICtr → m_pPetCell 赋值` 已逐级记录，未因同文件或字段名直接提升。
- 剩余冻结 clone `44` 条：业务数据依赖 `12`、接收者不是简单实例字段 `19`、模板路径无法解析 `12`、根创建顺序不唯一 `1`。NPC 奖励项与登录礼包列表虽能定位模板字段，但 clone 由业务数据分支/循环触发，因此未进入无数据运行矩阵。
- 静态逐调用清单 `Generated/CocosUi/InitializationOrder/cocos_ui_clone_initialization_order_manifest.json`，SHA-256=`7E6132BE67B5373A828B0037960980ECB3147EC8A771242AD09498A34651F4EC`；摘要报告 SHA-256=`285A76AC58E06E54A4F6E6AE767741DF264912E6860EDA8B62B4563F9B234D3A`。清单保留构造器/Init 行、初始化调用顺序、嵌套调用路线、根创建、字段赋值、clone 函数/行与源码配对 addChild。
- 新增独立场景 `Assets/ProjectX/Migration/Scenes/CocosUiInitializationOrderAcceptance.unity`（SHA-256=`4B9ECFFE89B8F027FE22657E455D4BFEB5B9DB04C5800FED02D902CEAB0DA550`）、Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiInitializationOrderAcceptance.prefab`（SHA-256=`FF56F745A818685AE0A5922F188D5403D1D3B8C3310563CDC83E037AB50B9E36`），构建入口 `ProjectX/Cocos UI Dynamic Compatibility/Build Initialization Order Matrix`。构建报告 SHA-256=`DCF7E02C2469B36FD396761B16A78A858762A010F73F575A91B5CBC3815C7868`，错误/警告 `0/0`。
- Play Mode：模板定位与 clone 路径身份 `11/11`、源码允许的 addChild 父子关系 `2/2`、销毁后层级恢复 `11/11`、重复本地回调绑定拒绝 `11/11`、create/show/hide/reopen/destroy 生命周期 `7/7`；Unity helper 暴露 `0`、瞬态容器泄漏 `0`、错误/警告 `0/0`。没有给其余 9 个 clone-only 模板制造父容器。运行报告 SHA-256=`067B6DD0A17E94DBD8B4E1CE7DDFAF2832ED3E6EA71E748133BA146FFDCF5127`。
- 三分辨率新截图位于 `Generated/CocosUi/InitializationOrder/Screenshots`：`1334×750` SHA-256=`55C29425DE68EC55ED4F9A81392BB666569DE4845FCC35195ABED1C6108CBBEF`、`1920×1080` SHA-256=`18573E8305221B817682D862CBC78AE0221E771B8E1C7A9FF28E7716CA36A275`、`2340×1080` SHA-256=`F564EE34CF67B65F8BA851B38592F5017032B1BAA5161140523338FA870D9CC8`；已目视复核 1920×1080 PASS 画面、文本与计数一致。
- 最终且仅最终执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。同步 MCP 调用超时后未重试，等待同一次后台任务完成并刷新报告：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-12 12:11:00 +08:00`，SHA-256=`11E5E4BF72E7C4AEA8882E7924279560892A00DE9D233809FE4BC3F93C432F0C`。最终 Editor idle、非 Play、非编译，Unity Console 项目错误/警告 `0/0`。
- 新增 `trace_cocos_ui_clone_initialization_order.py`、`CocosUiInitializationOrderAcceptance.cs`、`CocosUiInitializationOrderAcceptanceBuilder.cs` 及独立 Scene/Prefab/报告。项目树无 `.git`，未提交、未推送，保留无关内容。

## 下一步（clone 初始化顺序矩阵之后）

1. 继续处理剩余 clone 时，先重跑初始化顺序 `--strict` 门禁；只有新增源码形成唯一根、唯一模板、唯一调用路线且赋值先于 clone，才可从冻结 `44` 中提升。业务数据触发的 clone 不得通过制造数据进入矩阵。
2. 剩余未闭合 addChild 只在父端与子端均有完整字段初始化/调用者来源链时进入新矩阵；clone-only 案例不得制造父容器，运行图形、模型、粒子、动态文本与协议对象继续冻结。
3. 准确恢复动作：先执行上述 Python `--strict`；通过后 Unity 执行 `ProjectX/Cocos UI Dynamic Compatibility/Build Initialization Order Matrix`，打开 `CocosUiInitializationOrderAcceptance` 场景进入 Play，等待 `cocos_ui_initialization_order_runtime_report.json` 刷新并确认 Console `0/0`；最后且仅最后执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`。同步超时不得重试，只轮询新报告 SHA、Editor idle 与 Console。3 个缺失 CSB 仍不得生成替代 Prefab。

## 2026-08-12 xLua 单机兼容基础阶段

- 本轮完整读取最新交接、README、当前 Unity 工作区与 Editor 状态；只读扫描 `client/ProjectX` 与所需 Cocos2d-x LuaGen/C++ 导出定义，只修改 Unity-owned 文件。未读取、启动或修改 `steam_game`，未修改 `client/ProjectX`，未接协议、服务器、存档、地图切换或业务状态，也未制造业务数据。
- xLua 固定为腾讯官方 `v2.1.16`，源码 commit=`e961a93675468fb402acbe34e42d4f559c89fc46`；采用官方 `luajit_v2.1.16.tgz`，SHA-256=`214F8F98F29111D965B5A544EC5F6EF66199EF647E62702A418E140D1513ECF1`。主许可证为 MIT，导入的 `LICENSE.TXT` SHA-256=`3B215B8CADF25FF24A555ED59BFA240E3DE1C1A6210EDB6033C9AD351CDDDD7D`，第三方声明随包保留。官方 release 包包含 Windows x86/x64、Android armeabi-v7a/arm64/x86、iOS、macOS 与 Linux x64 原生库；Unity `2022.3.62f3c1` WindowsEditor 已以实际导入、编译和运行闭环确认可用。
- 新增严格静态审计入口：`python unity_game/ImporterV2/tools/audit_xlua_compatibility.py --workspace D:\xuancai\Project-kapai --strict`。扫描 Lua `538` 个、字面 `require` 边 `291`、动态 `require` `44`、未解析字面模块 `7`、`cc/ccui` API 种类 `1099`、全局候选种类 `13781`、C++ 导出模块 `45`；动态项与未解析项只登记，不猜运行行为。依赖矩阵 `Generated/LuaCompatibility/DependencyAudit/projectx_xlua_dependency_matrix.json`，SHA-256=`C6C25AEEF93EE8EA416C960303E2DB5B4354A4393C816BA6092AE4DB31D2AC23`。
- 首个原 Lua 模块选定 `View.WelfareActivity.ReceiveTiliUI`：源码 `client/ProjectX/src/View/WelfareActivity/ReceiveTiliUI.lua` SHA-256=`EEFBD13B20E25EB77282DD24B1809BF2272CCF2AA17CC07C444CFE9029CC7143`，源界面 `csd/tililingquLayer.csb`。该模块无活动字面/动态 `require`，消息、数据和控制函数为空，适合作为无协议、无服务器、无存档、无业务数据的空态首验；没有把注释中的依赖当成运行依赖。
- 新增可审计导入入口 `ImporterV2/tools/import_xlua_runtime.py`。导入采用明确 allowlist、逐文件来源/目标 SHA 与 copy verification，不允许散拷或静默覆盖漂移文件；当前导入 `110` 个文件，其中 xLua 源码 `95`、原生插件 `9`、原 Lua `1`，其余为启动脚本、验收脚本、版本和许可证元数据。清单 `Generated/LuaCompatibility/Import/projectx_xlua_import_manifest.json`，SHA-256=`560D4E8BF146663BB50BEC30CD8D280A8DAC5B745C7D27E7AFA727F137651F4E`；原 Lua 仅导入至 `Assets/ProjectX/Lua/Resources/ProjectXLua/View/WelfareActivity/ReceiveTiliUI.lua.txt`。
- 新增 `ProjectXLuaRuntime.cs` 与 `ProjectXLuaFirstInterfaceAcceptance.cs`：单 `LuaEnv` 生命周期、Resources allowlist loader、受控 `require`、异常隔离与本地日志基线；C# 桥提供最小 `CSLoader`、`ccui.Helper.doLayout`、`LUIBase`、节点查询、显隐、clone、addChild、本地回调绑定/解绑与 destroy。`CocosUiCompatibilityRuntime.UnbindLocalCallback` 用于可验证的回调释放；未嵌入完整 Cocos 引擎，未把可复用 Lua 整体重写成 C#。
- 独立构建入口 `ProjectX/xLua Compatibility/Build First Interface Acceptance`；场景 `Assets/ProjectX/Migration/Scenes/ProjectXLuaFirstInterfaceAcceptance.unity`，Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaFirstInterfaceAcceptance.prefab`。构建报告 `Generated/LuaCompatibility/Build/projectx_xlua_first_interface_build_report.json`，SHA-256=`7338A610FB06CE06717B898E838FBC04DF5E6125B08477E3C27E5FE192E1A8EB`，错误/警告 `0/0`。
- Play Mode 运行门禁全通过：LuaEnv、受控 `require`、create、节点查询、hide/show、clone、addChild、本地回调、重复绑定拒绝、destroy 均成功；回调实际调用 `1`、销毁后回调泄漏 `0`、协议调用 `0`、业务数据记录 `0`、错误/警告 `0/0`。报告 `Generated/LuaCompatibility/Runtime/projectx_xlua_first_interface_runtime_report.json`，SHA-256=`2F228ABD0A93549AC7E11814477E2669ACA52AA2EEF6CDB53C647B4459F98D06`。
- 三分辨率新截图位于 `Generated/LuaCompatibility/Runtime/Screenshots`：`1334x750` SHA-256=`B5EA92310732AACC1F1CC0F5757360F45EFC3A56B20344A4E649DB13F6D6E552`、`1920x1080` SHA-256=`DDEA857BB307693E6D925CAF73D2BCD0E1CFE9FAA8F308C91D6400AD07AF1E95`、`2340x1080` SHA-256=`BF3401B3342EC39079FD2C5D42F36288E28A94EC84E985F5C32A897800002C74`；已目视复核最终 `1334x750` 与 `1920x1080` 画面，真实空态界面与右侧验收结果不重叠。
- 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。MCP 同步调用超时后未重试，等待同一次后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、三分辨率截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-12 16:51:49 +08:00`，SHA-256=`5DBD8A10A6DD162A7A247AA387448F52D3706EB8C534114E0D1A954FD51D4A37`。最终 Unity Console 项目错误/警告 `0/0`；独立场景保持打开、非 Play、非编译。
- 当前冻结：其余原 Lua 批量导入、`44` 个动态 require、`7` 个未解析字面 require、全局环境兼容扩张、其余 C++ 导出对象、调度/事件/Action 完整模拟、协议、服务器、存档、地图切换、真实列表和全部业务状态。项目树无 `.git`，未提交、未推送，保留无关修改。

## 下一步（xLua 单机兼容基础之后）

1. 从新门禁重跑 `audit_xlua_compatibility.py --strict`；审计未通过时不得导入或执行新增 Lua。
2. 审计通过后，使用固定源码目录和官方 archive 重跑 `import_xlua_runtime.py`，核对新 manifest 的来源 SHA、目标 SHA 与 copy verification；不得手工散拷 Lua、xLua 源码或原生库。
3. Unity 刷新后先确认 `is_playing=false/is_changing=false/is_compiling=false` 与 Console `0/0`，再执行 `ProjectX/xLua Compatibility/Build First Interface Acceptance`；打开独立场景进入 Play，等待 runtime report 刷新并核对三分辨率截图。
4. 只有静态审计、导入清单、编译、构建、Play 报告和截图全部通过后，最后且仅最后执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`。同步超时不得重试，只等待同一次后台任务完成并核对新报告 SHA、Editor idle 与 Console `0/0`；禁止 `Build And Run`。

## 2026-08-12 xLua 第二批纯前端空态模块

- 本轮从最新 xLua 交接重新执行 G0 与严格依赖审计；只读 `client/ProjectX/src`，只修改 Unity-owned 文件，未读取、启动或修改 `steam_game`，未修改原 Lua，未接协议、服务器、存档、地图切换或业务状态，也未制造业务数据。
- 新依赖矩阵继续保持 Lua `538`、字面 require `291`、动态 require `44`、未解析字面模块 `7`、C++ 导出模块 `45`、严格失败 `0`；报告 SHA-256=`25109D1F3D8F70FCB335A71065E1C5E22D05594EED2FA93141C90DE72B9960F0`。
- 新增严格选择入口：`python unity_game/ImporterV2/tools/select_xlua_frontend_batch.py --workspace D:\xuancai\Project-kapai --strict`。第二批固定为 `View.FuBenMap.DailyFuBenUI`、`View.KaPaiPet.PetBagFragmentSubUI`、`View.Social.MasterUI`；三者源码均证明无字面/动态 require、无协议/服务器/存档/业务符号，消息 ID 表为空，构造器只进入 `Init`，使用真实 `csd/SocialLayer.csb`，注册 exit handler 后执行原 `Destory`。选择报告 SHA-256=`4D6FBE30CE8BBA300460727CA82BDFB6EBBDA01B76B8869A89AE68DF812867B6`。
- 明确排除并继续冻结 `TouchUI`、`ChatSetting`、`NewActiveCodeUI`：它们虽无 require，但点击回调会发送逻辑消息或调用协议，不能作为无业务空态批次。没有仅按文件大小或模块名猜测安全性。
- 三个新原 Lua 来源 SHA：`DailyFuBenUI.lua`=`55994DC534C8DCDB5A2996BB92B0FF44C668B54F5849F344BCD27209846675EA`、`PetBagFragmentSubUI.lua`=`75192D63AC1AAB5E100C144BA1C3A50EB9D8A8EFE2DA0F24E22C9C309CD3CB1F`、`MasterUI.lua`=`370909CA5308611D8534042E99DEB0E3524E003A57B83733283333C73B775D81`。
- 可审计导入 allowlist 由 `1` 个扩展为 `4` 个原 Lua；总文件 `113`、xLua 源码 `95`、原生插件 `9`、原 Lua `4`，逐文件来源/目标 SHA 与 copy verification 全通过。manifest SHA-256=`A2ACDA9D1B03AAB0F9790C3361D2F6EFA8813B22E3635B4872DFDA8890B050F8`；未手工散拷。
- 新增 `frontend_batch_acceptance.lua.txt`、`ProjectXLuaFrontendBatchAcceptance.cs`、`ProjectXLuaFrontendBatchAcceptanceBuilder.cs`，并扩展 `ProjectXLuaRuntime.RunFrontendBatch`。独立入口 `ProjectX/xLua Compatibility/Build Frontend Batch Acceptance`；场景 `Assets/ProjectX/Migration/Scenes/ProjectXLuaFrontendBatchAcceptance.unity`，Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaFrontendBatchAcceptance.prefab`。构建报告 SHA-256=`6009177CC4BD7AD9BBA3D6951129C73EF7912C176E70E3C1D0130CB197E078FD`，错误/警告 `0/0`。
- Play Mode 全通过：require `3/3`、真实界面创建 `6/6`、挂接 `6/6`、空消息注册 `6/6`、hide/show `3/3`、exit/destroy `3/3`、测试层级恢复 `1/1`；本地回调泄漏 `0`，协议/服务器/存档/业务数据 `0/0/0/0`，错误/警告 `0/0`。运行报告 SHA-256=`7DBC17D56E0DEF5FE944E923B0BB264E04E7FDAA9F76C3601A7E065F3FEAF7F9`。
- 首轮截图暴露真实 Prefab 子节点越出验收预览宿主；只给独立验收 Host 增加 `RectMask2D` 裁剪后重建重跑，未修改原 Prefab 或 Lua。最终目视通过：`1334x750` SHA-256=`77154508890C429C85025C67C65A6F7E522DF9EAD7E6A1F226F157AC649B011A`、`1920x1080` SHA-256=`13ABF1C2362A8864B76F48999461973F336CE04FCA9BEC1AA7FA21E821D05852`、`2340x1080` SHA-256=`66CF6ED2C0E23D1EA73CE61A35510B230E24E2596C18DA3D829958AA85F7374A`。
- 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。同步超时后未重试，等待同一次后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-12 18:03:15 +08:00`，SHA-256=`BCA662E22DCF8A4A4659CE2C1BF7E3DCD5495B90B8EC9C9404FF5B47E6A10A9F`。最终 Editor idle、非 Play、非编译，Console `0/0`。
- 当前累计已实际 require 的原 Lua 为 `4` 个：首批 `ReceiveTiliUI` 加本批 `3` 个。动态 require、未解析模块、消息/协议回调、业务输入、调度/Action/事件扩张及其余 Lua 继续冻结。项目树无 `.git`，未提交、未推送，保留无关修改。

## 下一步（xLua 第二批空态模块之后）

1. 新阶段先重跑 `audit_xlua_compatibility.py --strict` 与 `select_xlua_frontend_batch.py --strict`；只有新增模块的构造/Init 路径能静态证明不触发消息、协议、服务器、存档或业务数据时，才可加入 allowlist。
2. 优先扩展新的纯节点 API 面，不再用三个结构相同的空壳模块堆数量。包含点击消息的模块必须先建立可审计的本地消息隔离/禁止调用门禁；包含协议调用的模块继续冻结。
3. 使用 `import_xlua_runtime.py` 更新 manifest 后，先确认 Unity 编译与 Console `0/0`，再执行 `ProjectX/xLua Compatibility/Build Frontend Batch Acceptance` 并进入独立场景 Play；最终且仅最终执行 `Run Automated Acceptance`，同步超时不得重试，禁止 `Build And Run`。

## 2026-08-12 xLua 原 Lua Init 节点查询闭环

- 本轮从新 G0 重跑依赖审计，只读 `client/ProjectX/src` 与 Unity 权威注册表，只修改 Unity-owned 文件；未读取、启动或修改 `steam_game`，未修改原 Lua，未接消息分发、协议、服务器、存档、地图切换或业务数据。依赖矩阵严格失败 `0`，SHA-256=`287FBCC6E6B7B9DF253C29D91BF99FC79804D3BF8E42C72038CDDFFB73EF01BC`。
- 新增严格入口 `python unity_game/ImporterV2/tools/select_xlua_node_init_batch.py --workspace D:\xuancai\Project-kapai --strict`，按固定源码 SHA、构造器调用链、权威 CSB 唯一 basename 和真实节点路径分别证明可达/不可达方法。最终选择 `View.tmp.CultivateJiBanUI`，源码 SHA-256=`F0B6821DE98F7B3D351CCE366F61AB1203DD8A2708C19EAD9C4536504AA04782`；短路径 `csd/Common_jiban.csb` 唯一映射到 `csd/zhuangbeiyangcheng/Common_jiban.csb`。
- `CultivateJiBanUI` 构造可达链严格为 `New → Init → InitMembers`，退出时进入 `onExit`；原 Lua 自身执行 `jibanUI/zhuangbeiqianghua` 多层查询以及循环动态名称 `shuxing_1..4`。文件内 `AddTouchEvt → LuaNetSendMsg:PetBreakUp` 不在构造链，未调用、未模拟、继续冻结。
- 首次候选还包含 `View.tmp.CultivateDuiHuanUI`，但 Play 门禁在源码第 45 行真实失败：Lua 查询 `shengxingchenggong/Popup`，权威 `csd/zhuangbeiyangcheng/yijianduihuan.csb` 节点树实际为 `Layer/Bg`。该项判定为原 Lua/CSB 复制残留源缺陷，已从 allowlist 撤回并删除 Unity 导入副本；未在 Unity 制造别名或替代节点。选择报告 `rejected_modules=1`，最终 SHA-256=`81083975235F75319242261DA97AF9ED0F472E07B7C4A26641C0D130B0B92885`。
- `CocosUiAuthoritativeRegistry.TryGetPrefab` 新增安全短路径解析：精确路径优先，只在 basename 在 232 条权威记录中唯一时回退；出现同名歧义立即失败。该规则闭合原 Lua 短 CSB 路径，但不会用近似名称猜 Prefab。
- 可审计导入现为总文件 `114`、xLua 源码 `95`、原生插件 `9`、原 Lua `5`；逐文件 SHA/copy verification 全通过，manifest SHA-256=`506E772BC7EA1382792C807288B013E068463C211B2E3B719B42B02BE4525537`。累计实际 require 的原 Lua 为首批/第二批 `4` 个加本轮 `CultivateJiBanUI`，共 `5` 个。
- `ProjectXLuaBridge` 新增只增不减的 `NodeLookupCount`，每次原 Lua 调用 `getChildByName` 才计数；验收没有用 C# 预填字段。新增 `node_init_acceptance.lua.txt`、`ProjectXLuaNodeInitAcceptance.cs`、`ProjectXLuaNodeInitAcceptanceBuilder.cs`；独立场景 `Assets/ProjectX/Migration/Scenes/ProjectXLuaNodeInitAcceptance.unity`，Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaNodeInitAcceptance.prefab`，构建入口 `ProjectX/xLua Compatibility/Build Node Init Acceptance`。构建报告 SHA-256=`67EA52C6A66B4EB0593D82F711AA541DC0D4755DF7AE62E00B32176D907FC346`。
- 最终 Play Mode：require `1/1`、创建/挂接 `2/2`、原 Lua 节点查询 `18/18`、解析字段 `14/14`、动态节点名 `8/8`、hide/show `1/1`、exit/destroy `1/1`、层级恢复 `1/1`；消息分发、协议、服务器、存档、业务数据均为 `0`，回调泄漏 `0`，错误/警告 `0/0`。运行报告 SHA-256=`98DE3221AB6105E826CC416433D1789C7BEFE7AAB74C671A954AD638CFFA2E2C`。
- 三分辨率截图已目视通过：`1334x750` SHA-256=`5AD7ADE58E82D6C3327FBD0F96F4DE85A545FCA498CF2E0DCA582C6EBD30DE07`、`1920x1080` SHA-256=`E5E4DFF2A254B677E0AF19BB954C114695F044C64B3A9E02D3D844237C325ABD`、`2340x1080` SHA-256=`766674FC8F0CFC96EDFA98FDDE86484C47D483837379D9106D72477890EDD465`。
- 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未调用 `Build And Run`。MCP 会话断开后未重试，等待同一后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；生成时间 `2026-08-12 18:17:15 +08:00`，报告 SHA-256=`6FAF826E64ED70C35D24D6B171D855F07D3C9BC4AABF9A0DE3C79DEB8CC0911E`。MCP 传输警告清除后项目 Console 复核 `0/0`。
- 项目树无 `.git`，未提交、未推送，保留无关修改。动态 require、消息/协议回调、业务参数、源缺陷模块、Action/Scheduler/Event 扩张继续冻结。

## 下一步（原 Lua Init 节点查询之后）

1. 下阶段优先选择构造链实际调用 `setVisible`、`setTouchEnabled`、`setString` 等节点属性 API 且输入为源码字面值的模块；含业务参数或配置表的调用不进入空态矩阵。
2. `CultivateDuiHuanUI` 只有原项目修正节点路径或提供原生运行证据后才可重新评估；当前不得在 Unity 增加 `shengxingchenggong → Layer` 或 `Popup → Bg` 别名。
3. 准确恢复：依次重跑 `audit_xlua_compatibility.py --strict`、`select_xlua_node_init_batch.py --strict`、`import_xlua_runtime.py`；Unity Console `0/0` 后执行 `ProjectX/xLua Compatibility/Build Node Init Acceptance`，打开独立场景进入 Play并等待 `projectx_xlua_node_init_runtime_report.json`；最后且仅最后执行 `Run Automated Acceptance`。同步超时或断线不得重试，禁止 `Build And Run`。

## 2026-08-12 xLua 原 Lua 构造期字面节点属性

- 本轮从新 G0 重跑 `audit_xlua_compatibility.py --strict`，只读 `client/ProjectX/src` 与既有权威 UI dump，只修改 Unity-owned 文件；未读取、启动或修改 `steam_game`，未修改原 Lua，未接协议、服务器、存档、地图切换或业务数据。依赖矩阵计数保持 Lua `538`、字面 require `291`、动态 require `44`、未解析字面模块 `7`、C++ 导出 `45`、严格失败 `0`；报告 SHA-256=`37EF5A6CA147633A995F6492E98E7D3D05EAB70234E1B15F8084B08FDF5A1B20`。
- 新增严格选择入口 `python unity_game/ImporterV2/tools/select_xlua_literal_property_batch.py --workspace D:\xuancai\Project-kapai --strict`。固定选择 `View.Activity.LunDaoTaskDelegate` 与 `View.TouchUI`，分别按源码 SHA、`New → Init` 构造链和权威节点树证明：前者对 `Title/Target/Reward1/Reward2/Finish` 执行 `setVisible(false)` 共 `5` 次；后者对真实 `TouchLayer` 执行 `setTouchEnabled(true)` 与 `setSwallowTouches(false)` 各 `1` 次。选择报告 SHA-256=`B73C6905D572CFF439808700D303920D23A0757BF08FA545C6A6CB54DCF232A0`。
- 原 Lua 来源 SHA：`LunDaoTaskDelegate.lua`=`1222D75598C52B77FC51D5A29CBFEBCC9D5437382EF8404A2918C94A7D637337`；`TouchUI.lua`=`F104AEEFEA8A25558743F7E07A4B8BF459E9522955D7C642B1479312E7228B70`。`TouchUI` 点击闭包包含消息代码，但构造器只登记闭包，不调用；本轮以回调调用 `0` 和消息分发 `0` 为硬门禁，没有模拟 `LGameMsg` 或业务事件。
- `setString` 没有为凑覆盖而纳入：`TongguanChapter` 需要关卡业务数据与 `GUITips`，`LoginBgUI` 读取 `GameSdk` 版本状态，`FishControlDelegate` 注册非空消息并创建计时委托；三者均在选择报告中记录并冻结。
- 可审计导入 allowlist 从 `5` 扩为 `7` 个原 Lua；总文件 `116`、xLua 源码 `95`、原生插件 `9`、原 Lua `7`，逐文件来源/目标 SHA 与 copy verification 全通过，manifest SHA-256=`50617C3711F80C17173D04DD3C2F9382BB298E8B1021E87AE938D0578359CA4E`；未手工散拷。
- 最小兼容层新增 `setTouchEnabled/isTouchEnabled`、`setSwallowTouches/isSwallowTouches`、交互标记与消息调用计数。触摸启用同步 Unity `Graphic.raycastTarget` 和 `Selectable.interactable`；swallow 状态只按本阶段查询门禁保存，不扩张完整事件冒泡模型。首次 Play 发现子节点点击回调随根销毁后残留 `1` 个绑定，已修为销毁根时递归释放子树回调，重跑后泄漏 `0`。
- 新增 `literal_property_acceptance.lua.txt`、`ProjectXLuaLiteralPropertyAcceptance.cs`、`ProjectXLuaLiteralPropertyAcceptanceBuilder.cs`；入口 `ProjectX/xLua Compatibility/Build Literal Property Acceptance`。独立场景 `Assets/ProjectX/Migration/Scenes/ProjectXLuaLiteralPropertyAcceptance.unity` SHA-256=`82F0266ABC811B9CA8A9CC04B4A92049BA22433C2C0CF08315D73C48BAF5925C`；Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaLiteralPropertyAcceptance.prefab` SHA-256=`63C00A3A925655BE8955714996D8B63398AE7D692572DA8D1DB2FB380F5FD05C`；构建报告 SHA-256=`8DB53B43809C8CCAF7DC532B48A6C20B1C5E0BB1D82F3ED37FCC125A85865F08`，错误/警告 `0/0`。
- 最终 Play Mode 通过：require `2/2`、构造期 `setVisible(false) 5/5`、`setTouchEnabled(true) 1/1`、`setSwallowTouches(false) 1/1`、交互标记 `1/1`；点击回调登记 `1`、实际调用 `0`，消息分发/协议/服务器/存档/业务数据均 `0`，销毁后回调泄漏 `0`、测试层级恢复。运行报告 SHA-256=`F415B441CB57DDC2FFC27219945B55819B8E2576FEA944C1F96E9FB7B55B4D59`。
- 三分辨率新截图位于 `Generated/LuaCompatibility/LiteralProperties/Screenshots`：`1334x750` SHA-256=`DBA668164357E0DA9F711ECF61451F30E6FD964DFC6CBD3F1FA94AED58E7DD99`、`1920x1080` SHA-256=`227707BAED07A5F955DDDBE61306FB2F7A50CDF80D13043B3000DDA7E7899205`、`2340x1080` SHA-256=`F6AB8AE15D1FC86866C381A852B5029473473260317454262689B0AE05B1CDBC`；已目视复核 `1920x1080` 的 PASS、空态说明、属性计数和冻结边界文字。
- 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未执行 `Build And Run`。同步调用超时后未重试，等待同一次后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；生成时间 `2026-08-12 19:44:18 +08:00`，最终报告 SHA-256=`E6EB56F934F45311D46D9FFD33DCC37F3C4285D558E55A9D635E2FF071C6AF93`。独立场景保持打开，Editor 非 Play、Console 项目错误/警告 `0/0`。
- 当前累计实际 require 的原 Lua 为 `7` 个。动态 require、未解析模块、点击消息实际执行、完整事件冒泡、`setString` 业务输入、协议、服务器、存档、地图切换与业务状态继续冻结。项目树无 `.git`，未提交、未推送，保留无关内容。

## 下一步（构造期字面节点属性之后）

1. 新阶段先重跑依赖审计与 `select_xlua_literal_property_batch.py --strict`；只有新增源码在构造链内使用字面或完全本地常量 `setString`，且无非空消息注册、计时器、协议或业务输入，才可提升覆盖。
2. 若要执行 `TouchUI` 点击闭包，必须先建立独立的本地消息隔离模型和明确消息语义证据；当前不得提供伪 `LGameMsg` 后触发回调，也不得把“登记成功”宣称为业务点击成功。
3. 准确恢复：运行 `audit_xlua_compatibility.py --strict`、`select_xlua_literal_property_batch.py --strict`、`import_xlua_runtime.py`；确认 manifest 为 `116/7/9` 且 Unity Console `0/0` 后执行 `ProjectX/xLua Compatibility/Build Literal Property Acceptance`，打开独立场景进入 Play，等待 `projectx_xlua_literal_property_runtime_report.json`；最后且仅最后执行 `Run Automated Acceptance`。同步超时不得重试，禁止 `Build And Run`。

## 2026-08-12 单机功能—协议—配置表前置盘点

- 用户本轮明确授权只读扫描 `client/ProjectX`、`server` 与仍在迁移的 `steam_game`；未启动服务、未执行旧打表 EXE、未修改三者。所有新增文件仅在 `unity_game`。服务端凭据目录 `server/config/config` 与说明文档内容未读取，报告只保留非敏感路径、数量和 SHA。
- 新增严格静态入口：`python unity_game/ImporterV2/tools/build_standalone_dependency_inventory.py --workspace D:\xuancai\Project-kapai --strict`。脚本 SHA-256=`4BB42FFD1342D59CC195E942D26D858DC8E7BE3EF4CC867DA36E1437662C0872`；只读扫描、旧工具仅登记 SHA，动态/间接项不猜测。
- 门禁通过：前端 View 一级功能 `46`、Lua 协议常量 `144`、发送方法 `517`、接收注册 `126`；服务端协议定义 `267`、`pack_deal.cpp` 主分发注册 `171`。功能矩阵产生协议引用行 `156`，其中 `152` 行按数值精确关联到服务端主分发，`4` 行保留无服务端主分发匹配；协议 ID 未解析 `0`。
- 功能配置关联通过源码字面路径和 `LDataConstMgr` 精确共享成员符号建立：`31/46` 个功能得到至少一个表引用，共 `118` 个去重功能—表引用；仍有 `31` 个间接配置入口保留未解析，不按 getter/表名相似度猜测。
- 旧表物理盘点：源 Excel `176`、服务端 XML `76`、前端 DAT `89`、前端 JSON `22`；按 basename 精确同名得到 Excel→XML `76`、Excel→DAT `76`、Excel→JSON `22`。`steam_game` 当前仅作为移动快照登记 JSON `36`、DAT `3`，与旧前端精确同名复用分别为 JSON `4`、DAT `3`，不得作为 Unity 长期直接依赖。
- 历史工具已登记但未执行：`xl2dat.exe` 1 份、相同 SHA 的 `xl2json.exe` 2 份、`steam_game/tools/excel_to_json.py` 1 份。详细来源、工具、产物、消费者路径和逐文件 SHA 位于 `unity_game/Generated/StandalonePreparation/table_pipeline_inventory.json`，SHA-256=`B3B9BFF50741C660C984E2C7B6566BD281F37122B3C6427279AABB1A2D2DEE70`。
- 功能矩阵 JSON `feature_protocol_config_matrix.json` SHA-256=`607F6E0A9AD456B6669EA11453E9E2638CC2E9CFD3FB41D13916C031A4946094`；人读版矩阵 SHA-256=`6D4BF352A85B66D7DF0046EF84A292871821994CCAE53DF00CEED0B951F31D63`；表链路人读报告 SHA-256=`F3F4A298D49E85EFBDD432FBA2DA525AC7867825C30811A50F704A4B8C1DE154`。
- 新建 `unity_game/DataPipeline` 目录规范：`Authoring`、`SourceManifests`、`Schemas`、`Profiles`、`Tools`、`Validation`、`Catalogs`；中间产物固定到 `.local/DataPipeline/staging`，通过门禁的运行时 JSON 与 catalog 未来发布到 `Assets/StreamingAssets/ProjectX/Data/<profile>`。Excel 保留策划编辑便利；XML/旧 JSON/DAT 是兼容输入；Unity 新权威运行时格式为 schema 校验后的 UTF-8 JSON + 稳定逻辑表 catalog。
- 本阶段未复制任何业务表、未创建伪业务数据、未改 Unity Assets/场景/Prefab/C#，因此未启动 Unity，也未运行 UI 全量验收；前一阶段验收结果未冒充本阶段证据。项目不是 Git 仓库，未提交、未推送，保留无关修改。

## 下一步（单机数据流水线实施前）

1. 等 `steam_game` 迁移冻结或用户指定首个真实功能后，先重跑严格静态入口并比较新旧 SHA；只处理该功能实际涉及的协议和表，不全量复制移动快照。
2. 首批表按 `snapshot → normalize → validate → publish` 串行实施：先建立来源 manifest，再写明确格式适配器；DAT 没有样本等价解码证据时继续冻结。
3. 业务 Lua/C# 只通过稳定逻辑表 ID 和本地服务接口访问数据；禁止硬编码 `steam_game/data`、原服务器 XML 路径或原客户端 DAT 路径。
4. 数据发布门禁通过后再接首个单机业务功能；到真正修改 Unity 运行资产时，才执行对应独立场景验收，最后且仅最后执行受保护的 `Run Automated Acceptance`，禁止 `Build And Run`。

## 2026-08-13 Unity 单机版 M1：xLua 单机兼容基础（Git 门禁重验）

- Git G0 从 `main@b320f3ab3c382b9e305f9da78972080f3ab76dc4`、干净工作树开始，新建本地分支 `feature/xlua-foundation`；未提交、未推送。`client/ProjectX` 全程只读；本轮未读取、启动或修改 `steam_game`。
- Unity G0：项目 `unity_game/game/kapai`，版本 `2022.3.62f3c1`，平台 `StandaloneWindows64`；唯一 MCP 实例 `kapai@b57f5180c2c81c7f`，起始与最终均为非 Play、非编译、idle，最终 Console `0 error / 0 warning`。
- G1 固定腾讯官方 xLua `v2.1.16`、commit `e961a93675468fb402acbe34e42d4f559c89fc46`；原生包 SHA-256=`214F8F98F29111D965B5A544EC5F6EF66199EF647E62702A418E140D1513ECF1`，许可证 SHA-256=`3B215B8CADF25FF24A555ED59BFA240E3DE1C1A6210EDB6033C9AD351CDDDD7D`。主许可证 MIT，BSD-3-Clause/MIT 第三方声明随包保留。审计时官方 master=`59bf42685dbe36fe0e1678a6ba8597f859ef7ca3`，仓库未归档；发行包含 Windows x86/x64、Linux x64、macOS、Android armv7/arm64/x86、iOS，本轮实际运行验证为 WindowsEditor。来源审计 SHA-256=`ADEC018858DEB3A8A5B2FCC546CCE6DE425ADCDE3D6320BFF8EFEA00A88F115F`。
- G2 严格静态审计只读 `client/ProjectX/src` 与 Cocos2d-x LuaGen/C++ 导出：Lua `538`、字面 require `291`、动态 require `46`、未解析字面模块 `7`、cc/ccui API 种类 `1099`、全局候选 `13792`、协议引用种类/出现 `925/2389`、配置访问 `240/931`、配置路径 `108/145`、C++ 导出模块 `45`，严格失败 `0`。矩阵 SHA-256=`F25627A6D9578733FC027993B67A4B253FCEE5E6BCB953BF7A1203FED4570679`。
- G3 导入清单升级为 `projectx-xlua-import-manifest-v2`，报告与 manifest 收回 Git 仓库内 `unity_game/Generated/LuaCompatibility`。总文件 `116`：xLua 源码 `95`、原生插件 `9`、原 Lua allowlist `7`；每项记录 `source_sha256`、`destination_sha256`、`copy_verified=true`，清单 SHA-256=`CE1A0CA004037B1287C1FF5891F7A0A34B2DE92BF4496A8C1D74E533B300FB4D`。缓存只在 `unity_game/.local/xlua`，未散拷 Lua。
- G4/G5：`ProjectXLuaRuntime` 使用单 `LuaEnv`、7 模块显式 require 白名单、初始化失败回收、调用异常隔离、本地日志 `Application.persistentDataPath/ProjectX/Logs/xlua_runtime.log`、公开安全 `Shutdown`；最小兼容面为 `cc.CSLoader:createNode`、`ccui.Helper:doLayout`、节点查询、显隐、clone/addChild、本地回调绑定/重复拒绝/解绑与 destroy。销毁顺序已修为 LuaEnv Dispose 前释放预览 Lua 回调，避免已销毁环境上的 exit handler 调用。
- G6 首验真实原 Lua：`View.WelfareActivity.ReceiveTiliUI`，源 SHA-256=`EEFBD13B20E25EB77282DD24B1809BF2272CCF2AA17CC07C444CFE9029CC7143`，真实 CSB=`csd/tililingquLayer.csb`。该模块静态证明无字面/动态 require、协议或配置引用；没有协议、服务器、存档、地图切换或业务数据。
- G7 独立场景 `Assets/ProjectX/Migration/Scenes/ProjectXLuaFirstInterfaceAcceptance.unity`、Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaFirstInterfaceAcceptance.prefab`。构建报告 SHA-256=`E39646F62A9B012F02B9087ACFE5E41B4899DECF4624EC1FCDF3A9D36E75BBEC`；fresh Play 报告 SHA-256=`D1A2C0D390D0769F0784E2E7F0AADE08B6A8175794F32B3DA6A000DAF6E069C3`。require/create/query/hide/show/clone/addChild/local callback/重复绑定拒绝/destroy/LuaEnv dispose 全通过；回调实际调用 `1`、泄漏 `0`、协议/业务数据 `0/0`、错误/警告 `0/0`。
- 三分辨率验收截图仅本地保留并由 `.gitignore` 排除：`1334x750` SHA-256=`D32AEC148A6A54CFD99AD30869C482A44755CC4B77929F31848C3A85F81B2B09`、`1920x1080` SHA-256=`B87572A989DB188F80D1707FB60CB88B3ECC6E25F973B806A82EEE591E43B70A`、`2340x1080` SHA-256=`613A5845D956E51BB27579A8F9D195AD4B2754AA8AD80C1BB22A3ACB7484B777`；已目视复核 1920x1080 PASS 画面。
- G8 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未执行 `Build And Run`。MCP 同步会话断开后未重试，等待同一后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-13 12:50:07 +08:00`，SHA-256=`642137D34C83021D47CE9435E5ECFE451EBAC80FF7A1B6C5AB5190B473AE9106`。
- 冻结项：其余 Lua 执行扩张、`46` 个动态 require、`7` 个未解析字面 require、完整全局环境、其余 C++ 导出对象、Action/Scheduler/Event、协议、服务器、存档、地图切换、配置业务输入、真实列表与全部业务状态。7 个 allowlist 文件是可审计导入覆盖，不代表 7 个模块均在 M1 执行；M1 fresh 运行只 require `ReceiveTiliUI`。

## 下一步（M1 之后）

1. 新阶段先执行 `python unity_game/ImporterV2/tools/audit_xlua_compatibility.py --workspace D:\xuancai\Project-kapai --strict`；严格失败非空时停止，不导入或执行新增 Lua。
2. 若 `.local/xlua` 缺失，重新从官方仓库检出 `e961a93675468fb402acbe34e42d4f559c89fc46`，下载 `luajit_v2.1.16.tgz` 并先核对固定 SHA；随后执行 `python unity_game/ImporterV2/tools/import_xlua_runtime.py --workspace D:\xuancai\Project-kapai --xlua-source D:\xuancai\Project-kapai\unity_game\.local\xlua\source --plugin-archive D:\xuancai\Project-kapai\unity_game\.local\xlua\luajit_v2.1.16.tgz`。
3. 确认 manifest 为 `116/95/9/7` 且逐项双 SHA 一致，Unity idle、非 Play、非编译、Console `0/0` 后执行 `ProjectX/xLua Compatibility/Build First Interface Acceptance`，进入独立场景 Play，等待仓库内 fresh runtime JSON 并复核三分辨率本地截图。
4. 只有上述全部通过后，最后且仅最后执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`；同步超时或断线不得重试，只等待同一报告刷新。禁止 `Build And Run`。

## 2026-08-13 Unity 单机版 M1 发布与 M2：冻结来源、数据权威和本地档案基础

- M1 已从 `feature/xlua-foundation` 生成提交 `343f033080e034962910f0dbff7ded85c3911e07`（`feat(unity): establish xLua standalone foundation`），并以纯快进从 `b320f3ab3c382b9e305f9da78972080f3ab76dc4` 发布到 `origin/main`；发布后 `local main == origin/main == 343f0330`。M2 从该提交新建本地分支 `feature/standalone-data-pipeline`，M2 尚未提交、未推送。
- 冻结边界：`client/ProjectX`、`server`、`concept/data/excel`、`deploy`、`steam_game` 全部只读，所有写入只在 `unity_game`。显式排除 `server/config/config`、`server/说明文档`、`steam_game/game`、`steam_game/out`、日志和缓存；未启动旧服务、旧客户端或旧打表 EXE。
- G1 新增 `DataPipeline/Tools/snapshot_frozen_sources.py --strict`。清单覆盖原 Lua `538`、客户端原生桥 `178`、服务端协议证据 `116`、Excel `176`、XML `76`、客户端 DAT/JSON `89/22`、冻结 WorkBuddy 数据 JSON/DAT `36/3`，关键证据文件 `10`，严格失败 `0`。来源清单 SHA-256=`ED9A332DDE46AAD8CDB80E16A9B9CD53D9C6056E8BA712F63DF635130040656A`。
- G2 重新执行 `build_standalone_dependency_inventory.py --strict`，不是复用旧统计：功能 `46`、Lua 协议常量 `145`、发送方法 `517`、接收注册 `127`、服务端协议定义/主分发 `267/171`，严格失败 `0`；关键源证据 SHA 与上一批一致。功能矩阵 SHA-256=`781F04385BE1E314B0994623AF0036EFD586566EF2EF4E3563928CA09713384A`，表盘点 SHA-256=`D0DF43C68A29BC194C092C1E030B93B2B2108BAF079F2556D7AB4DFF7947CE2A`。
- 首个纵切由冻结源码证明：`client/ProjectX/src/Logic/LGameLogic.lua` 的 `LoginSocketConnectedSuccess` 在账号为空时唯一写入 `singleplayer/singleplayer`，并唯一进入 `Login.LoginUI`、参数 `0`；源 SHA-256=`499C8EF4C35B9056B705DEFA236E59F04895D36972D1C2642B624952919F1A0C`。Login 功能静态矩阵没有配置表依赖，因此未复制 `player_data.json`，也未导入宠物、背包或任意业务表。
- G3 已实现 `snapshot → normalize → validate → publish`：`normalize_login_defaults.py` 只从冻结 Lua 唯一字面构造链提取；`validate_profile.py` 校验 schema、逻辑 ID、常量、非空字段和来源 SHA；`publish_profile.py` 先写内容寻址表、最后原子替换 catalog。发布表 SHA-256=`B11CA283B5D7B15C990234CFDD003D1E1C93C0236E007DA60738893ECACF9F6C`，catalog SHA-256=`63739E92078D44F452FF09432D74ED31D0726C337687448CC4B73DDED48201B0`；验证/发布报告 SHA-256=`23C929D691EBFA7FE61CEA3E00F3EA549F2637A3DDFDE339B27631CA822EFF8C` / `5EFBCD205EDC9C26883A08D2BA944EB04206559D89E4EA6DE5369FF22971770C`。
- 失败隔离已实际执行：缺失 profile 的 validate/publish 均非零退出，激活 catalog 前后 SHA 保持 `63739E...01B0`；负例报告 SHA-256=`63231A15B5519EB032F63D17350D8EAB6775622C313897EF60ADB77448B2AB4D` / `43A820F6FB609D19639D360F0B1002C90AD11B4D1790D147BC2116F8B0DF0AD6`。
- G4/G5 新增 `ProjectXStandaloneDataService`：运行时只接受 catalog 逻辑表 ID，校验路径不得逃逸 profile 根，并核对逐表 SHA；不包含任何外部源路径运行依赖。本地档案使用临时文件和 `File.Replace` 原子保存。Lua 只通过 `ProjectXStandaloneAcceptanceBridge` 调用受控读取/保存/重载/恢复接口。
- 独立验收场景 `Assets/ProjectX/Migration/Scenes/ProjectXStandaloneDataAcceptance.unity`、Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXStandaloneDataAcceptance.prefab`，构建入口 `ProjectX/Standalone Data/Build M2 Acceptance`。构建报告 SHA-256=`093DE019D2A8E52E490258E9E3C64922222045FDF18F236F77EEABA34FA2A8F2`，错误/警告 `0/0`。
- Fresh Play 运行：逻辑表读取 `1/1`、账号/目标 UI 源身份 `2/2`、真实本地档案写入 `revision 0→1`、全新服务实例重载 `1/1`、夹具恢复 `1/1`、残留文件 `0`、协议调用 `0`、错误/警告 `0/0`。运行报告 SHA-256=`7145B67DABCB3FC5A22DB1F5501D313F43919456AC89EA579309770B40424852`。三分辨率截图仅本地保留，1920×1080 已目视复核。
- 状态严格按四级模型记录：本纵切 `coded=true`、`protocolState=not_applicable`、`runtimePassed=true`、`accepted=false`，完成状态仅为 `runtime_passed`。当前只证明 Play 内真实写入与全新服务对象重载，尚未证明完整 Player 进程关闭/重启后的持久化，不得宣称功能完成或 accepted。
- 最后且仅最后调用一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未执行 `Build And Run`。MCP 会话断开后未重试，等待同一后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-13 13:21:38 +08:00`，SHA-256=`A4C2373F9E88493C0D130160E014E941A5CD4C5B066913EF794F022BCC238C0D`。最终 Editor idle、非 Play、非编译，清除 MCP 传输噪声后 Console `0/0`。

## 下一步（M2 数据权威与本地档案基础之后）

1. 先对 `runtime_passed` 的无账号入口/本地档案执行独立 Player 进程两阶段验收：阶段 A 写入并退出 Player，阶段 B 新进程读取并断言目标 UI 身份 `Login.LoginUI`，最后恢复测试前存档并断言残留 `0`；只有这一批报告绑定 Player、Lua、catalog、配置和存档前后 SHA 后，才能将 `accepted` 改为 `true`。
2. 下一业务功能按 WorkBuddy 复盘顺序选择背包/装备，但必须先做原服务构建端、客户端写包、客户端读包三端字节矩阵；只选择真实合法 ID/位置和该功能实际表，不导入 `player_data.json` 整包，不接受空包、安全模式或 `id=0/pos=999`。
3. DAT 继续冻结；只有建立样本等价解码器并通过旧 DAT→规范 JSON 逐字段/逐记录对照后，才能进入 normalize。`steam_game/data` 永远只作为带 SHA 的冻结迁移证据，不成为 Unity 运行时依赖。
4. 准确恢复 M2：在 `feature/standalone-data-pipeline` 依次运行 `snapshot_frozen_sources.py --strict`、`build_standalone_dependency_inventory.py --strict`、`normalize_login_defaults.py --strict`、`validate_profile.py --strict`、`publish_profile.py --strict`；任何来源 SHA 漂移或严格失败立即停止。Unity Console `0/0` 后执行 `ProjectX/Standalone Data/Build M2 Acceptance`，打开独立场景 Play，确认报告仍为 `runtime_passed/accepted=false`；受保护全量回归只能最后执行一次，禁止 `Build And Run`。

## 2026-08-13 M2 Player 跨进程持久化验收闭环

- 本轮只修改 `unity_game`；`client/ProjectX`、`server`、`concept/data/excel`、`deploy` 与冻结的 `steam_game` 均未读取、启动或修改。当前分支仍为 `feature/standalone-data-pipeline`，M2 尚未提交、未推送。
- 新增 Build-only 入口 `ProjectX/Standalone Data/Build M2 Player Acceptance`，构建独立场景与 Player，不执行 `Build And Run`、不自动启动 Player。首次构建真实停在 xLua 代码生成门禁：`InvalidOperationException: Code has not been genrated, may be not work in phone!`，Build `Failed`、warning/error=`2/2`；未绕过错误、未进入 Player 验收。
- 通过腾讯 xLua 官方菜单 `XLua/Generate Code` 生成 `Assets/XLua/Gen` 后，重新编译为 Console `0/0`；第二次 Build-only 成功：Unity `Succeeded`、warning/error=`0/0`，Player 产物 `6724` 个、总计 `456508219` bytes。构建报告 `Generated/DataPipeline/standalone-dev-m2/player_build_report.json` SHA-256=`FF944FFC2CE26F4DF698E8050C176E73F690717B4C77F4D04568C0E3BCFE2917`；EXE SHA-256=`FA01CCDBAA5F74C777609235B99BA8988285B2BF0754445E85BBA268B2E61EB7`、`Assembly-CSharp.dll`=`DB7C817285EF673EF2134B1243355E5A3A285BCB278CBA8EA4D701BC3C8EABED`、`xlua.dll`=`FAC80FC67C565A395CB3D4C818D0943542FAA2782E94B35ABF18D047ED32F9BE`、Player 内 catalog=`63739E92078D44F452FF09432D74ED31D0726C337687448CC4B73DDED48201B0`。
- 新增 `standalone_player_acceptance.lua.txt`、`ProjectXStandalonePlayerAcceptance`、`ProjectXStandalonePlayerAcceptanceBridge` 与 `DataPipeline/Tools/run_player_acceptance.py`。Lua 仍只经受控 C# bridge 调用 catalog/本地档案接口；A/B 报告、日志、截图与夹具备份只保留在 `.local/DataPipeline/player-acceptance`，不提交截图。
- 两个独立 Player 进程严格串行完成：阶段 A PID=`51824`、exit=`0`，把 `revision 0→1` 后的档案写为 SHA-256=`6B579E06A570262136D70D01D9183135FC2506EE142091D06C7E60280AD7F857`；阶段 B PID=`48268`、exit=`0`，新进程加载 SHA 与阶段 A 精确一致，并断言 catalog 默认账号、`targetUiIdentity=Login.LoginUI` 与 revision `1`。两个 PID 不同，证明不是同一进程内重载。
- 测试前 `singleplayer.json` 不存在；阶段 B `finally` 删除验收创建的档案，恢复 SHA=`MISSING`，临时文件 `0`、夹具文件 `0`，未污染用户本地存档。Player 验收报告 `Generated/DataPipeline/standalone-dev-m2/player_acceptance_report.json` SHA-256=`1FED56C2FA2F39DBCFFF9F94743A1E4CF9005E7BC82EEAA0BD59FC6C95A8C499`，状态 `coded=true / protocol_state=not_applicable / runtime_passed=true / accepted=true`。
- `accepted=true` 仅覆盖 `standalone.login_defaults + 本地档案跨进程持久化`。验收截图与 JSON 均明确记录 `actual_login_ui_opened=false`、`actual_login_ui_status=frozen_not_claimed`；只验证目标 UI 身份字符串来自冻结源码，不宣称实际 Login UI 已迁移或已打开。
- 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未执行 `Build And Run`。MCP 同步会话断开后未重试；等待同一次后台任务完成并刷新报告：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-13 13:48:07 +08:00`，SHA-256=`2B219F8C91C6DA1E2D5828B123C98E7A9E6346DBDF56C12B0D0C3606F60FDF67`。最终 Editor 非 Play、非编译、非更新，Console `0/0`。

## 下一步（M2 accepted 之后）

1. M2 当前代码和生成报告仍未提交；提交前必须核对显式 allowlist，只包含 `unity_game` 的 M2 数据流水线、Player 验收、xLua 官方生成代码与报告，保留所有无关修改，未经确认不推送。
2. 下一业务功能按复盘约束从背包/装备候选开始，但第一门禁仅做原服务构建端、客户端写包、客户端读包三端字节矩阵；协议字节、字段顺序、合法 ID/位置和表依赖未闭合前，不写本地业务服务、不执行 Lua 界面。
3. 只导入该功能实际需要且来源可审计的最小配置表；不导入 `player_data.json` 整包、不使用 `id=0/pos=999`、空包、安全模式或制造业务数据。DAT 继续冻结，直到旧 DAT→规范 JSON 有逐字段/逐记录等价证据。
4. 准确恢复：先核对 `feature/standalone-data-pipeline` Git 状态与上述两份 Player 报告 SHA，确认 Player 本地残留为 `0`、Unity idle、Console `0/0`；然后从新的协议矩阵 G0 开始。任何三端证据不一致即停在矩阵门禁，不进入业务实现；最终全量 UI 回归仍只能在新阶段最后执行一次，禁止 `Build And Run`。

## 2026-08-13 M3 公共基础：Standalone Acceptance Bot G0-G6

- G0 从 `main==origin/main==a526e25a0fe1d20a2f1c18ecea278dfb3f2e9087` 新建本地分支 `feature/standalone-acceptance-bot`。Unity 项目为 `game/kapai`、版本 `2022.3.62f3c1`、平台 `StandaloneWindows64`。只修改 `unity_game`；`client/ProjectX` 只读，未读取、启动或修改冻结的 `steam_game`。无关修改 `game/kapai/Assets/Settings/UniversalRP.asset` 原样保留并排除在本阶段交付外；本阶段未提交、未推送。
- G1 只读审计原 Bot：`client/ProjectX/src/Logic/SelfTestBot.lua` 共 `366` 行，SHA-256=`43324C7450A2739848E9FCA4326ADBBCBBF6F37D64B8D5AC715CCB69982ED03D`，证明其串行调度、safe/deep 分级、引导避让、日志窗口及 PASS/WARN/FAIL 设计；`modules_coverage.lua` 共 `470` 行、`27` 模块，SHA-256=`BD7F565FEC564A31D01E8DB5C457305F7E0652841D7A72315ADA49BA5D42A1D9`。原 Bot 未导入、未执行；其中 `id=0`、`pos=999`、空列表/空响应等占位行为明确不复用。
- G2/G3 建立 Unity-owned 单一注册表、JSON Schema、静态审计器、Player 驱动器和报告契约。注册表 SHA-256=`293F40447E8153E8144B65AC4353DB90E8B190E3059B419618B0B81A41BCB96D`；首个 Lua 场景 SHA-256=`B0B3A39D5A6EBD15EC3956FF9248648D9B85FFCCF09A8413008C39042BBF9035`。严格静态审计 `modules=1`、`actions=8`、失败 `0`；来源审计/契约报告 SHA-256=`C55BD057F3BEC1D658CEFE507A777E048091BA2D3C8BCF6947337E20D07624B4` / `D720BD29DE9D7669CD1CD41D4DAC2810F5BC1BACBA4F6306A65A52F94131C97B`。
- G4 Bot 使用单 `LuaEnv` 加载显式 allowlist Lua；Lua 只描述串行语义步骤，C# Bridge 查找具名 action 并通过 Unity `EventSystem` 对真实 `Button` 发出 pointerDown/pointerUp/pointerClick。每步记录语义路径、回调增量、EventSystem 调用、前后档案 SHA、耗时和错误；宿主隔离异常并安全销毁 LuaEnv。独立场景 `Assets/ProjectX/Migration/Scenes/ProjectXStandaloneAcceptanceBot.unity`，Prefab `Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXStandaloneAcceptanceBot.prefab`。
- G5 首个模块为 `standalone.login_defaults.profile`。阶段 A 串行执行 `snapshot_fixture/open_profile/save_revision/reload_profile/assert_identity`；阶段 B 由全新 Player 进程执行 `load_restart/assert_identity/restore_fixture/assert_residual_zero`。只验证 M2 已证明的 catalog 与本地档案，不依赖协议、服务器、存档业务、地图切换或制造数据；实际 Login UI 未打开，报告明确为 `actualLoginUiOpened=false`、`harness_only_login_ui_not_opened`。
- 首轮 Bot 准确发现确定性缺陷：Git 属性以 LF 检出 JSON，而旧 catalog 记录 CRLF 内容 SHA，运行时严格拒绝漂移并在 fallback 中恢复夹具。已统一所有 M2 JSON 生产脚本为确定性 LF、publisher 在 catalog 最后激活后清理陈旧内容寻址表；完整重跑来源快照、依赖盘点、normalize、validate、publish。新表 `standalone.login_defaults.BFA24AF29D23FDE1.json` SHA-256=`BFA24AF29D23FDE1F3B01B12944416703F817F33460FE45FD4CE02C0263B5BC4`，catalog SHA-256=`1498BFB4AAF7536C39EA4712B084555B86833163DE3F70DBE843BD7F61F235A2`，来源 manifest SHA-256=`69A0269271CAB478BBABEAC377B0C85CACC1E97C8F100624F21DE145270F7191`；旧 `B11CA...` 表及 `.meta` 已由 publisher 删除。
- 用户遇到的 Windows Firewall 弹窗根因不是 Bot 需要联网，而是旧构建使用 `BuildOptions.Development` 启用 PlayerConnection，且时间戳 EXE 路径令 Windows 每次视为新程序。现固定构建目录为 `.local/Builds/standalone-dev-m3-bot`，只用 `BuildOptions.StrictMode`，并在构建/运行报告强制 `developmentBuild=false`、`networkPermissionExpected=false`、稳定路径。未删除系统中指向旧时间戳构建的历史防火墙规则；它们不影响当前固定路径非开发构建。
- 最终 Build-only 报告 `Generated/AcceptanceBot/standalone-dev-m3/player_build_report.json` SHA-256=`0CB5BC23A2E750A2272DB4CF325B49518E36FCD944D3326BE9ED2473DDA3396C`：`Succeeded`、产物 `6627`、Development=`false`、网络权限预期=`false`、raw/actionable warning=`0/0`、error=`0`。构建菜单为 `ProjectX/Standalone Acceptance Bot/Build M3 Player Bot`，不是 `Build And Run`。
- G6 两个 Player 进程无人值守通过：阶段 A PID=`50304`、阶段 B PID=`50260`、退出码均 `0`；9/9 个动作均由 EventSystem 触发，回调增量均为 `1`；跨进程档案 SHA 精确一致，测试前状态恢复，temp/fixture 残留均 `0`，Player 残留进程 `0`。最终报告 `Generated/AcceptanceBot/standalone-dev-m3/bot_acceptance_report.json` SHA-256=`F6EDE68879990F7DBD2368FB21E3C078B41D28038B99098D967F3C0D79452AB4`；本地截图 `.local/AcceptanceBot/standalone-dev-m3/phase_b_bot.png` SHA-256=`C48339D9E7B92C844AED93ED120D4AD0D3BC7CD50E9205DE34CB6F6D386EA5CA`，只保留本地、不提交。
- 最后且仅最后执行一次 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未执行 `Build And Run`。MCP 断开后未并发重试，等待同一后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；生成时间 `2026-08-13 14:31:55 +08:00`，报告 SHA-256=`9719DAC3194D36838714778784FDFA0ECF5211E62059152E8344C2E5D5BC3E3D`。Unity Console 最终复核 `0/0`。

## 下一步（Standalone Acceptance Bot 之后）

1. 进入 M3 背包/装备时仍从新 G0 连续执行到 G6；只有真实终止性阻塞才停止。首个 G1 必须先闭合原服务构建端、客户端写包、客户端读包的三端逐字节矩阵，字段顺序、长度、合法 ID/位置和实际配置依赖不一致即停在矩阵门禁。
2. 协议真值未闭合前不得写本地业务服务或执行业务 Lua；禁止 `id=0`、`pos=999`、空响应、安全模式和制造业务数据。只导入该纵切实际需要、来源和目标 SHA 可审计的最小表；DAT 继续冻结。
3. 新功能在 G5 注册为新的 Bot 模块，复用串行 EventSystem 动作、夹具 snapshot/restore、跨进程 SHA 和 residual-zero 契约；不得绕过真实 Button 回调直接调用业务方法，也不得把 harness 身份字符串宣称成实际 UI 已打开。
4. 准确恢复：依次运行 `python AcceptanceBot/Tools/audit_standalone_acceptance_bot.py --workspace D:\xuancai\Project-kapai --strict`；Unity 执行 `ProjectX/Standalone Acceptance Bot/Build M3 Player Bot`；运行 `python AcceptanceBot/Tools/run_standalone_acceptance_bot.py --workspace D:\xuancai\Project-kapai --strict`。三项全部通过后，最后且仅最后执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`；同步断线不得并发重试，禁止 `Build And Run`。

## 2026-08-13 M3 背包/装备纵切：G1 三端协议终止性阻塞

- 本轮从新 G0 开始，完整读取本交接、`README.md`、`AcceptanceBot/README.md` 和 WorkBuddy 反思摘要，只吸取“原服构建端为行为权威、禁止空包/占位、自检假绿、证据必须同批”等教训。未读取、启动或修改冻结的 `steam_game`；未读取服务端凭据目录或说明文档内容。
- G0 现场：Git 分支 `feature/standalone-acceptance-bot`，`HEAD==origin/main==a526e25a0fe1d20a2f1c18ecea278dfb3f2e9087`；Bot 基线报告 SHA-256=`F6EDE68879990F7DBD2368FB21E3C078B41D28038B99098D967F3C0D79452AB4`，Cocos UI 基线报告 SHA-256=`9719DAC3194D36838714778784FDFA0ECF5211E62059152E8344C2E5D5BC3E3D`，仅作为旧基线，不作为 M3 新证据。Unity 唯一实例 `kapai@b57f5180c2c81c7f`，项目 `game/kapai`、版本 `2022.3.62f3c1`、Build Target `StandaloneWindows64`，场景 `ProjectXStandaloneAcceptanceBot`，Editor idle、非 Play、非编译，Console `0 error / 0 warning`。
- G0 变更边界：保留全部既有 M2/Bot 未提交修改；无关 `game/kapai/Assets/Settings/UniversalRP.asset` 保持未修改、未纳入本轮，现场 SHA-256=`F292364559DFCCD9F89CAD8B446770D0FEAB16D3AD5B233C419E753D35F3E008`。本轮未提交、未推送。
- G1 新增严格只读审计入口：`python DataPipeline/Tools/audit_m3_bag_equipment_protocol.py --workspace D:\xuancai\Project-kapai --strict`。脚本 SHA-256=`CC5870861B211CF93B1773EBAB7241DB9345510DB5E3ADDC99C90DE8D05C9A93`；源码证据逐文件记录路径、SHA、字节数和行号。严格源码取证通过，但按设计以 exit=`2` 报告 `blocked_terminal_three_end_mismatch`。
- G1 终止性不一致一：协议 `319/op=2、3` 的客户端写包为 `op:u8 + petId:u16 + equipUid:u32`；原服 `CEquipManeger::WearPetEquip/TakeOffPetEquip` 读取 `op:u8 + formationPos:u8 + equipUid:u32`。首个身份字段宽度即不同，导致服务端从 `equipUid` 前 1 字节开始错读；语义也不同：客户端 `PetEquipSubUI` 明确把 `petData.id` 作为 `petId` 传入，原服却要求 `formationPos < 5`。
- G1 终止性不一致二：`319/op=1` 分页头 `op/total/packetCount/packetIndex/recordCount` 一致，但单条记录不是同一协议。客户端读取 `uid/id/suitType/wpos/star/stoneLevel/locked + base/add 两组属性`；原服构建 `uid/id/type/wpos/formationPos/name/strongLevel/baseAttr + 四组强化属性`。首个分歧位于 `uid/id/type/wpos` 之后的第 9 个记录字节，后续字符串与属性块无法维持记录边界。
- 原服合法性证据：`server/config/xml/pet_equip.xml` 有真实装备 `60` 条，ID `1001..1906`、部位 `1..6`、套装 `1..10`；原服阵位仅 `0..4`。由于客户端发送“神将 ID”而原服读取“阵位”，当前无法建立三端一致的合法身份样本；没有用 `id=0`、`pos=999`、空列表或安全模式规避。
- G1 JSON 报告：`Generated/DataPipeline/standalone-dev-m3-bag-equipment/m3_bag_equipment_protocol_matrix.json`，SHA-256=`6E75608D3C68462C74D9464056EC14DB38857A25315C5C861EAF0BE827493C1A`；Markdown 摘要 SHA-256=`E2B226527F7F36C0EB2BA01D296FBBE41F024CFB113A6BF7933AFB8FDF832D24`。
- 按用户门禁，这属于唯一允许停止的真实终止性阻塞。G2-G6 均未进入：未确定或导入配置表，未读取/解码 DAT，未建立 catalog，未写本地背包/装备服务，未导入或执行装备 Lua，未注册 Bot 模块，未构建/运行 Player，也未执行最终 Cocos UI 回归。旧 Bot/UI 报告 SHA 保持旧基线，不冒充 M3 证据。
- 精确恢复：先取得与当前客户端 `319` 匹配的原服务分支或正式协议规范；统一 `op=2/3` 的身份语义与字节宽度，统一 `op=1` 单条装备结构；在原 C++ 层加入使用真实合法装备与身份/位置的非空列表、穿、脱固定字节向量测试。完成后从新来源快照重跑上述 G1 脚本，只有报告 `mismatches=[]` 且 exit=`0` 才允许进入 G2。

## 下一步（M3 背包/装备 G1 阻塞之后）

1. 不要在 Unity 侧选择客户端或原服任一结构自行“兼容”，否则会把协议分裂固化为新的事实源；先在冻结源项目所有者处确认权威协议版本。
2. 恢复时必须同时提供三项同批证据：原服非空 `op=1` 构建字节、客户端 `ReadPetEquipData` 消费字节、`op=2/3` 客户端写包与原服读取字节；任何一项仍不一致继续停在 G1。
3. G1 真正通过后，再从 G2 只选择实际需要的最小配置来源；`pet_equip.dat`、`equip_star.dat` 等 DAT 在没有等价解码证据前继续冻结，禁止导入 `player_data.json` 整包。

## 2026-08-13 M3 背包/装备纵切：用户授权后的 G1-G6 闭环

- 用户明确要求由实现方解决协议缺口，并授权在找不到匹配旧模块时补齐 Unity 单机模块；只有无法从源码判定的玩法规则才询问。前述 G1 原始不一致证据不删除、不改写：原服务仍是历史不兼容版本；Unity 单机版新增显式合同 `projectx.standalone.pet-equipment.v1`，请求身份沿用当前客户端 `heroId:u16`，列表记录沿用当前客户端 reader。修订 G1 严格审计 exit=`0`，状态 `passed_with_versioned_standalone_adapter`，报告 SHA-256=`8B59D74B74280E2B26AF2D3ACB5410BEE26F2CD07C32D4672FC2C786186BD547`。
- G2 只使用 `server/config/xml/pet_basic_config.xml` 与 `server/config/xml/pet_equip.xml`：发布一个逻辑表 `standalone.pet_equipment.catalog`，包含真实英雄 `id=10 / 女娲娘娘 / 推荐套装 9;10` 与原表全部 `60` 条装备模板；验收装备为 `id=1801 / 星日马•武器 / part=1 / suit=9`。不导入 `player_data.json`，DAT 状态固定为 `frozen_no_equivalent_decoder`，未读取或解码 DAT。
- G3 新增 `normalize_pet_equipment_catalog.py`、独立 schema、profile/registry 注册，并扩展 validator 对多来源 SHA、英雄/装备计数、唯一 ID、合法部位/推荐套装做语义校验。validation/publish 均严格通过，SHA-256=`733FE83CB250DC814628DC1E8422A1D8225E2CCFEA1975C5AA337F553370D956` / `C9865CD95DD16B42F7282ED3A5B7EADA460964D45FEE03EDDD9B672C398541B0`；runtime catalog SHA-256=`AA8E34568451BB55A87CB7D53D4EF9F14AA50EFDE932264CEE0DC5EF51A16C4E`。发布为内容寻址 JSON，不含外部运行时依赖。
- G4 可审计 xLua allowlist 从 `7` 扩为 `9` 个原 Lua，新增原始 `View.Pet.PetUIDef` 与 `View.Pet.PetEquipSubUI`；导入 manifest 逐文件来源/目标 SHA 与 copy verification 通过，SHA-256=`88A4554DF77FC7302AE7786101D5A5CBB4FCC9338E864F8D71F79E7958D119BB`。Player 内真实 `require` 原 `PetEquipSubUI` 并调用原 `SetPetData`，断言 `m_pPetId=10` 与 `ShowPetInfo` 路径已进入；C# 仅提供 catalog、本地状态、穿/脱和 Unity UI/Cocos API 适配，没有整体重写 Lua或嵌入完整 Cocos。
- G4 本地服务使用合法验收 UID=`18010001`（模板 `1801` 的非零实例 UID），状态文件 `ProjectX/Profiles/pet_equipment.json` 原子保存；穿戴断言 `heroId=10 / equippedPart=1`，卸下断言回到背包。该实例只在 snapshot 后建立，Phase B finally 恢复测试前状态，不作为默认业务数据。
- G5 Bot 注册表现有 `2` 模块；新模块 `standalone.pet_equipment.vertical_slice` 的 Phase A 为 `snapshot/open bag/equip/assert/persist`，Phase B 为 `restart load/assert/unequip/assert/restore/residual-zero`。静态来源/契约审计 modules=`2`、actions=`18`、失败 `0`，报告 SHA-256=`2D85344195B565F0143C4479EC430434964A149D8A6C316969A3C04976ADD91E` / `86AE9400AB227A938B71CB47F87F1EE972D4871336167053C4A1A2E07A2B23F9`。
- G5 独立 Player 构建固定为 `.local/Builds/standalone-dev-m3-bot`、`BuildOptions.StrictMode`、非 Development、网络权限预期=false；未执行 Build And Run。构建 `Succeeded`、产物 `6629`、raw/actionable warning=`0/0`、error=`0`，报告 SHA-256=`1A378C45B2C6BAAB32AE3F2005F511329561FC003F21D9F9BB23F96006D9D764`。
- G6 两个独立 Player 进程 PID=`56000/55976`、退出码均 `0`；Phase A `5/5`、Phase B `6/6` 均经真实 Unity EventSystem 的 pointerDown/pointerUp/pointerClick 进入 Button，单步 callback delta 全为 `1`，没有直接调用业务方法绕过 UI。Phase A 保存 SHA=`A6028AAF4970CAA051F560D70641CE58A8B8FA6121C66BD429646DBA836003D6`，Phase B 新进程加载 SHA 精确一致；fixture 恢复、临时文件和 fixture 残留均为 `0`。
- G6 首轮 Bot 报告 SHA-256=`1923F0777B34BA36C6D6A548F180C3BCED5CF0CAB153261E7090073C499B7DB5`，截图 SHA-256=`19042A5B9486E9D71CE03000FA0580FE974F680E10545215127F6A386FBBEF06`。用户复核后明确纠正：画面是 Unity 背包/装备验收测试面板，不是玩家正式游戏 UI；原字段 `actual_pet_equipment_ui_opened` 属于命名过度，提交前已改为 `acceptance_harness_pet_equipment_panel_opened` 并要求重跑 Bot。该测试面板用于验证 EventSystem 操作、本地服务、跨进程持久化、截图与夹具恢复，为后续正式 UI 自动化提供执行器。
- 最后执行 `ProjectX/Cocos UI Importer V2/Run Automated Acceptance`，未执行 `Build And Run`。MCP 等待超时后未重试，等待同一后台任务完成：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-13 15:07:47 +08:00`，SHA-256=`F697ABB769349825FBF8C8406704920126C4E33E80CCA9BC2539E6C7FA158519`。Editor 恢复响应，Console 最终复核 `0 error / 0 warning`。
- 全程未读取、启动或修改 `steam_game`；`client/ProjectX` 与原服务源码/配置只读。Git 仍为 `feature/standalone-acceptance-bot`，`HEAD==origin/main==a526e25a0fe1d20a2f1c18ecea278dfb3f2e9087`，未提交、未合并、未推送。无关 `UniversalRP.asset` 保持 SHA-256=`F292364559DFCCD9F89CAD8B446770D0FEAB16D3AD5B233C419E753D35F3E008`，未纳入交付。

## 下一步（M3 背包/装备 accepted 之后）

1. 提交前按显式 allowlist 复核 M2/Bot/M3 累积未提交文件，继续排除 `Assets/Settings/UniversalRP.asset`；未经用户明确授权不得 commit/merge/push。
2. 下一纵切从新 G0 开始，不复用本轮截图、报告时间戳或 SHA。若未来需要与旧联网服务互通，必须单独实现并测试 `legacy-server-v1 ↔ standalone-v1` 版本转换器；不得把当前单机合同宣称为旧服务三端已一致。
3. 恢复本纵切：先重跑 G1 审计、两个 normalizer、validation/publish、Bot source audit；Unity Build-only 后运行 `run_standalone_acceptance_bot.py --module standalone.pet_equipment.vertical_slice --strict`。任何来源 SHA、跨进程 SHA、EventSystem 回调或 residual-zero 失败都不得接受；全量 Cocos UI 回归仍只在最后执行，禁止 Build And Run。

### 提交前 UI 定位纠正与复验

- `ProjectXStandaloneAcceptanceBot` 的准确定位是独立自动化验收壳，不是玩家正式游戏界面。它负责串行驱动真实 Unity EventSystem/Button、调用受控本地服务、验证跨进程持久化、截图、snapshot/restore 和 residual-zero；当前英雄、装备槽、背包卡属于验收测试面板。后续正式背包 UI 可以把同一 Bot action 绑定到正式界面的真实 Button，复用驱动器与报告契约。
- 提交前将误导性的 `actual_pet_equipment_ui_opened` 全部改为 `acceptance_harness_pet_equipment_panel_opened`，画面说明同步改为“Unity 背包/装备验收测试面板”。修订后的 source audit/contract SHA-256=`4EA17B48DED9B5556835E8F4F37AF3D8CE4FAC202B937B94190F28B8AF36F354` / `9DE01EE83E55790C3D6496E0A8866E8B919301EC53F1D138ECCE5B7157BB7280`。
- 修订后重新 Build-only：`Succeeded`、warning/error=`0/0`，报告 SHA-256=`7216990AD70BD59B5C633B7CA5487C4DAC565C53882C58C017761C12B9A14D7C`。重新运行两个独立 Player PID=`56304/55568`，11/11 EventSystem 动作、跨进程 SHA、restore、residual-zero 全通过；最终 Bot 报告 SHA-256=`E3C70544DF19B0582883B253BD79546DA8AD80B62BED9E720A564B81699EDF82`，本地截图 SHA-256=`29E50D9347AF475ED0E93CF5FE006708A31C2E1C2F75D7CEC329F1D5A1952666`。
- 修订批次最后重新执行一次全量 Cocos UI 回归：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、错误/警告 `0/0`、信息 `1427`；报告生成时间 `2026-08-13 15:19:06 +08:00`，SHA-256=`26BBBF85F25F20192C3E270504364DE52FBCFB48902E563631CD4E6D221D8F62`。Console `0/0`。

## 2026-08-13 单机正式主界面数据与功能图标纵切

- 正式界面只实例化原 Cocos 导入 Prefab `csd_UImainLayer.prefab`，源 SHA-256=`802FD8B573C7C444F1DA385A0CEF241F9D3ACC185F5A81E5BACB8DDAEE92E0EA`；没有新画主界面。新增 `ProjectXMainHudController`，绑定 `Head/Icon`、等级、总战力、VIP、经验条、地图、坐标和系统时间。运行档案为 `80级 / 战力10006 / VIP0 / 灵雾村 / 112,144`，不再使用截图值 `1149576`、`新手村` 或 `99999999` 等硬编码。
- 主界面最小档案 `Assets/ProjectX/Migration/Data/MainHud/main_hud_profile.json` SHA-256=`FB1971572BDC99C2D2E219BB7B702FE0711A266F7AD3D6BD5768A93D399FD395`。人物数据来源绑定已发布 Unity-owned 快照 SHA-256=`4DB02754501782A23E2D9343525357672DAC2D5CCB904CD2A3EE767E8E7B8440`，地图来源 `map1_entities.json` SHA-256=`215E35B3079441AB71F3DCE24103EDFE38DDC493BF9F3A1D84F2C5436B022C7E`。没有读取、启动或修改冻结的 `steam_game`。
- 原职业头像 `1..6_touxiang.png` 从只读 Cocos 资源复制到 Unity-owned `CocosAssets/Runtime/RoleBust`，逐文件来源/目标 SHA 一致；Source Gate 同时绑定 `MainUI.lua`、`LRoleDataMgr.lua`、`LDataConstMgr.lua`、`PreViewCheckControl.lua`、`Function_Level.xml` 和全部头像 SHA，源门禁通过。
- 功能目录 `main_hud_function_catalog.json` SHA-256=`0AF99D8985DDC9A01B95FC3E71A868D08E0421C1D4A81A95264E7F270F62D191`，共 `22` 条原功能表入口，先执行单机范围过滤，再执行 `defaultDisplay OR 原条件满足`。等级边界实测：level 1=`210,180,111,200`；level 28=`210,170,150,160,130,180,111,370,140,200,230`；level 29 新增 `100,270,320`；level 80 可见 `16` 条。神器 `200` 因真实持有神器 1 满足 OR 条件而可提前显示；羽翼 `190` 因持有羽翼 3 不满足配置要求 1/8，保持隐藏。
- 各组没有被错误地统一走功能表：Group1/3/4/8 和 Group6 的 `btn_wanfa` 使用功能配置；Group5 按副本/帮派/战场场景状态；Group6 的 `btn_kunlunshan` 按 `OpenedActData` 动态活动；Shortcut 的邮件/组队/帮派邀请按各自事件；BuffList 按世界、付费、经验和队伍状态。完整审计见 `Generated/OriginalRoleUi/main_hud_group_visibility_audit.md`。
- 单机范围固定剔除：`Panel_QuestAndTeam`、`ButtonGroup2`、`ButtonGroup7`、`xingongneng`、组队入口和 Team Buff；同时排除帮派、跨服、排行、竞技、鲜花社交、在线邻近玩家、在线/付费 Buff。邮件、动态活动等没有独立本地状态服务时保持隐藏，不用等级表或模板身份制造显示数据。
- 第一次全量回归准确发现原导入 Prefab 被直接改成 inactive 的 4 个节点，报告 SHA-256=`451D4B23946516E525D8B9E1D6E3DD95E9ACBE37B68DD64D002DEFB596AAFC95`、`VISIBILITY_MISMATCH 4`。恢复原 Prefab 源状态后，仍由运行控制器隐藏这 4 个单机节点；源资源完整性与单机运行行为不再冲突。
- 独立运行验收报告位于 `Generated/OriginalRoleUi/main_hud_acceptance_report.json`；运行时已断言所有显式剔除节点为 false，Console `0/0`。用户在提交前明确要求截图不纳入版本控制。
- 修复后最后执行受保护 `Run Automated Acceptance`，未运行 `Build And Run`：Prefab `232/232`、节点 `12177/12177`、资源 `3234/3234`、截图 `696/696`、问题截图 `0`、错误/警告 `0/0`、信息 `1427`；最终报告 SHA-256=`1721BDFCBCC635374EC75C023C719CE8BAE55593EC69F8D9590FBA3F9D427E75`。Editor 非 Play/非编译/非更新，场景 `ProjectXOriginalRoleGame`，Console `0/0`。

## 下一步（正式主界面纵切之后）

1. 当前只完成主界面数据与入口显隐，不代表尚未开发的图标点击后功能已完成；后续每个功能仍按独立纵切接入本地服务和正式 UI。
2. 邮件、Buff、动态活动等状态型入口必须先建立各自可审计的单机状态源，再接事件显示；不得改用等级表兜底。组队、帮派、跨服、排行、竞技、鲜花社交和在线/付费状态继续冻结。
3. Git 仍保留既有 M2/Bot/M3 未提交改动与无关 `UniversalRP.asset`；提交时必须显式 allowlist，继续排除 `UniversalRP.asset` 和本地截图，未经新的明确授权不得提交或推送。

### 回归范围纠正

- 用户指出每个业务模块都生成 `696` 张全量截图不合理。该判断已写入项目规则：普通功能纵切只验收当前模块的正式场景/Prefab、业务状态边界和必要状态断言；提交时按用户要求不包含主界面截图，保留等级/状态矩阵和 Console `0/0`。
- `Run Automated Acceptance` 的 `232 Prefab × 3 分辨率 = 696` 仅保留给 Cocos UI 导入器、映射/全局资源规则修改、全量重导、版本里程碑或用户明确要求。以后业务纵切不得把它列为默认最后门禁，也不得用全量静态截图替代当前模块的真实 UI 自动化。
- 本轮曾执行的全量回归只作为发现“原 Prefab 不应直接改显隐”的一次诊断，不纳入主界面模块交付报告；仓库中的全量报告恢复到任务前版本，主界面验收报告只绑定模块截图和模块断言。

### 主界面 10 级与点击穿透修复

- 用户实测功能按钮点击会同时触发角色寻路。根因是 `CocosMapClickToMove.Update()` 直接消费鼠标左键，没有查询 EventSystem。现新增 `IsScreenPointBlockedByUi` 与 `TryHandleScreenClick`：对点击位置执行 UI Raycast，地图 `mapRoot` 自身及其子节点不算遮挡，其他 UI 命中则拒绝创建寻路请求。
- Play Mode 使用正式设置按钮 `Layer/Main_UI/ButtonGroup3/btn_xitong` 中心点验收：`uiRaycastBlocked=true`、`handledAsWorldClick=false`、请求目标/路径状态/路径节点数全部不变；同屏地图中心 `mapCenterBlocked=false`，证明没有把地图点击整体禁用。修复源码 SHA-256=`C57B9BB89B4ABD78B7CDE2D8A4C5D11204BCA5001F5F5113F59F4789C307BDF1`。
- 主界面档案等级由 `80` 改为 `10`，档案 SHA-256=`F5EADE59D3C009C4A60F62C5143841286073163177F962255F4DB304553D9346`。10 级实际可见功能 ID=`210,170,150,180,111,370,200,230`；其中神器 `200` 仍因真实持有神器 1 满足 OR 条件显示，不是等级误开。
- 10 级模块通过运行断言；Unity 编译与 Play Mode Console `0 error / 0 warning`，未执行 696 张全量回归。截图按用户提交要求排除。

### 主界面功能图标收缩与自动紧凑排序

- 用户指出红框 `locker` 无效且条件隐藏后的功能图标留有空槽。只读核对原 `MainUI.lua` 后确认两者均为 Cocos 原有行为：`openOrCloseBtmBtnNew` 用 `locker` 的 selected 状态控制 `ButtonGroup3/4/8`，0.5 秒横移各组自身宽度；`sortButtonGroup` 过滤不可见按钮后调用 `Utils.AlignNodes`，Group1 从左到右，Group3/4/8 从右到左紧凑排列。`MainUI.lua` SHA-256=`7D99420F6D99B61C1EBD3028137AA363308BD036F10E7D89E5AE6D77733BE175`，`Utils.lua` SHA-256=`6158D0FF7D72599D321C155486B8C5CE9A45A2E6F24D88B13144B92DE6E3B759`。
- `ProjectXMainHudController` 已实现上述等价行为，保持源业务顺序，不重排 Transform 子节点。等级 `1/10/28/29/80` × Group `1/3/4/8` 全部验证无间隔；10 级 Group3/4 坐标均为 `430,530,630`，Group8 为 `630`。控制器 SHA-256=`D4F68DCDA0FB58578ABAB6E34CDFE821C11496A92C5F851B85A21E4623ACD625`。
- 真实 EventSystem pointer click 验收：`locker` 从 expanded=true 切到 false，再由 false 切回 true；展开 X=`1245/1325/1325`，收起 X=`1925/2005/2005`，恰好各移动 `680`。点击 `locker` 同时被地图寻路 UI Raycast 拦截，目标、路径状态与节点数不变。
- 收起/展开及紧凑排序以 EventSystem、坐标矩阵和寻路状态断言验收；Play Mode Console `0 error / 0 warning`，未执行 696 张全量回归。截图按用户要求不纳入提交；模块报告 SHA-256=`30BBE0C5DCCE7005D118FE9985C99346308C6FDC49F6C279A5E3A2341AAF0271`。
- 提交前发现 `ProjectXOriginalRoleGame.unity` 为 `185157409` bytes（GitHub 显示约 `176.58 MB`）。用户明确要求本次不提交该场景及其 `.meta`；本地文件保留，可由 `ProjectX/Standalone Game/Build Original Role And Bag Scene` 重新生成。Prefab、构建器、控制器、运行资源、数据和无截图验收报告继续纳入提交。

## 2026-08-13 Head → RoleWindow 来源梳理与第一批正式接入

- 完整功能矩阵已写入 `Generated/OriginalRoleUi/role_window_function_matrix.md`；后续主角装备纠正与接入后的最新 SHA 见本节末尾追加记录。矩阵覆盖 Head 入口、关闭/重复打开/一级窗口互斥、5 个页签、人物页模型/主角装备槽/属性/战力/等级/经验/货币/按钮/红点、普通背包与神将伙伴装备边界、遮罩/层级/点击穿透，以及每项来源、数据依赖、Unity 状态、冻结原因和优先级。
- 原版真实链路固定为 `MainUI.lua Head → InitUI("Role.RoleMainUI", FirstClassLayer, 1)`；`RoleMainUI` 的 5 个子页依次为 `RoleAttrUI/RoleBagUI/RoleSynthesisUI/RoleResolve/PetEquipResolveUI`，对应已导入原 Cocos Prefab `RoleLayer/BagLayer/PropSynthesis/FenjieLayer/Fenjie2Layer`。Source Gate 现同时固定这些 Lua、CSB 与 Prefab SHA，不再只覆盖人物/背包两页。
- 10 级开放规则已按 `Function_Level.xml` 与 `RoleMainUI:TabClicked` 落地：人物 `110`、背包 `111`、合成/炼化 `112` 均为 `1-1`；分解页实际检查 `EMID_SJEQUIP=155`，为 `1-55`。因此 10 级点击“分解”会保留当前炼化页、记录 `lastRejectedTab=5`，不会错误选中或显示 `Fenjie2Layer`。
- `ProjectXOriginalRoleUiBuilder` 已把 3 个缺失的正式原版页面接入同一 RoleWindow；`ProjectXOriginalRoleUiController` 统一管理 5 页唯一 active、标题、ChooseBg 选中态、基本/高级属性切换和锁定回退。未新画 UI，未把 M3 验收壳当作正式普通背包。
- 新增 Unity-owned `Assets/ProjectX/Migration/Data/RoleWindow/role_window_profile.json`，SHA-256=`A3E7732A87581F2C30306F2C27F6DB136230C7CEC547909BEF07B13AAB1FA8A7`。人物页绑定真实 `10级 / 战力10006 / 镇国 / 攻击5473 / 最大生命38325` 与基础/高级属性；旧占位 `ID=1 / 80级 / 1149576 / 41725/41725 / 0/1932800` 已移除。角色 ID、当前 HP、下级经验缺乏单机权威数据，分别显示 `-`、`-/38325`、`0/-` 并在报告中冻结，不伪造值。
- Play Mode 使用正式场景真实 Unity EventSystem Raycast + `pointerDown/pointerUp/pointerClick` 逐帧操作 11 步：Head 打开、基本/高级属性、Tab1-4、10级 Tab5 拒绝、关闭、重复打开/关闭。每步 EventSystem 命中 `1`、handler 精确解析到目标 Button、UI 点均阻止地图点击，地图目标/hasPath/pathNodeCount 均不变；RoleWindow 始终单实例，关闭恢复 MainHUD。
- 页签状态实测：人物 `[1,0,0,0,0]`、背包 `[0,1,0,0,0]`、合成 `[0,0,1,0,0]`、炼化 `[0,0,0,1,0]`；尝试分解后仍为炼化状态。每态仅 1 个页面 active、仅 1 个 ChooseBg 选中，标题分别为人物/背包/合成/炼化。运行角色模型存在，Console `0 error / 0 warning`。
- 无截图 JSON 报告 `Generated/OriginalRoleUi/role_window_acceptance_report.json`；后续主角装备纠正与背包数据接入后的最新 SHA 见本节末尾追加记录。合成、普通物品/未上阵神将伙伴炼化、神将装备分解奖励、改名/称号/世界等级仍按各自缺失的本地合同冻结。
- 未执行 696 张全量回归，未执行 `Build And Run`；未读取、启动或修改 `steam_game`。本地大场景重建后仍保留且不提交；截图/Captures 与无关 `UniversalRP.asset` 继续排除。Git 未提交、未推送。

## 下一步（RoleWindow 第一批之后）

1. 主角装备/普通 RoleBag 独立单机合同已建立；下一批继续接正式 ItemInfo、等级/职业穿戴校验、道具使用效果、丢弃和开格。不得复用神将装备 M3 合同冒充主角装备或普通道具背包。
2. 普通背包合同通过后再接合成：固定 `IsCompoundItem`/配方配置和 `QuerySynthesisItem(op=4/5)` 等价语义；随后单独建立 RoleResolve 的普通物品/未上阵神将选择与奖励预览合同。
3. 神将装备分解必须在 55 级开放门槛之外另建分解奖励合同；M3 当前只证明神将装备目录、列表、穿/脱与跨进程保存，不能直接宣布 `PetEquipResolveUI` 业务可用。
4. 后续每个纵切继续只做模块级验收：正式 EventSystem/Button、状态恢复、点击不寻路、Console `0/0`、无截图 JSON；除全局导入规则变化或用户明确要求外不跑 696 张回归，禁止 `Build And Run`。

### 术语纠正与主角装备/普通背包第一批接入

- 用户明确纠正：RoleWindow 的 `MyHeroInfo.EquipList` 是主角装备；“神将”是可上阵、与主角共同杀敌的宠物伙伴。M3 `projectx.standalone.pet-equipment.v1` 只属于神将伙伴装备，不得与主角装备混称。`PetEquipResolveUI` 是神将伙伴装备分解；`RoleResolve` 中的 Pet 分支是未上阵神将伙伴分解。
- 原源码进一步固定有效主角装备位不是 Prefab 表面的 10 个，而是 `LRoleData.MAX_EQUIP_NUM=8`：帽、甲、带、鞋、武器、链、戒、腕。`RoleAttrUI`/`RoleBagUI` 只迭代 `1..8`；Prefab 的 `EquipIcon9/10` 不提升为业务槽。
- 新增独立合同 `projectx.standalone.main-character-inventory.v1`，对应原协议 7 装备全量、8 普通背包、17 穿/脱交换、15 op=6 整理。Unity-owned seed 固定 `equip=8 / bag=34 / capacity=200`，来源为既有冻结快照 SHA-256=`A9959A26F2800903545E021B80A66E5B750F4D394A2BE5B0189CACA9073ED79E`；服务支持穿戴交换、卸下入包、整理、原子保存与重载。
- 人物页与背包页同步显示主角装备 `8/8 + 8/8`；背包使用原 Row 模板按 `5格/行` 创建可滚动前 `40` 格，显示 `34` 项数据与数量，图标 `33/34`。物品 `2506` 的表图号 `2400` 在核对的 client 资源变体均没有 `equip2400.png`，保持空图标，不自造资源；恢复条件是补齐原资源或得到权威替代规则。
- 正式 ArrangeBtn 经真实 EventSystem 执行整理：revision `+1`、格位连续、地图 requestedTarget/HasPath/PathNodeCount 不变；穿戴交换与卸下重载也通过。所有验收在 finally 后把本地状态字节级恢复。Head 打开、切背包、关闭继续通过，Console `0 error / 0 warning`。
- 最新矩阵 SHA-256=`BCEF21ECB39CE1455C10AD367BDAB2AEE695DFC4F3F11C9F94811F9C9569E52C`；最新无截图报告 SHA-256=`E1FE9C70288276DF149B98D46E33DF33D7E591C7CADDC9A857747E5F82904B0F`；正式 Prefab SHA-256=`5DAC0086EF926098F222FE5A70DD66AE2437C28E9518C81439A012A58D1A5EE2`。
- 本批未执行 696 张全量回归，未执行 Build And Run；未提交、未推送。大场景与 `.meta` 仍只在本地保留并排除，`UniversalRP.asset` 未触碰。

### 正式 ItemInfo 与主角装备穿脱纵切

- 原链路已按只读源码落地：`RoleBagUI` 的人物装备槽/背包格分别发送 `ShowItemInfo(itemType="Equip"/"Bag")`；`ItemInfoUI` 的“卸下/穿戴”分别发送协议 17 `op=0/1`。当前 Unity 复用已导入原 `csd_ItemInfoLayer.prefab`，没有把神将伙伴装备弹窗或验收壳冒充主角装备详情。
- 构建器按 `LDataConstMgr:LoadItemData` 的真实二进制布局只读解码 `item_template.dat`，把当前 42 个物品定义序列化进正式 Prefab。人物装备和背包装备可见原图标、名称、品质名称色、职业要求、描述与来源；原 Lua 已注释“使用等级”显示，因此本轮不自创等级文本或前端等级拦截。
- 人物页前 8 个有效装备槽均为正式 Button：有装备时打开 ItemInfo，动作“卸下”进入首个空背包格；背包前 40 格均为正式 Button，装备显示“穿戴”并按部位交换。动作完成后人物/背包两页装备与背包格同步刷新并原子保存。普通物品只显示详情；使用、出售、丢弃、合成、分解、来源跳转和开格仍按缺失业务合同冻结。
- Play Mode 以 `PointerEventData(EventSystem.current)` 进入真实 `Button.OnPointerClick` 共 14 次，覆盖 Head 打开、已装备详情、详情关闭、背包详情、同部位交换、卸下、重复 Head 与 RoleWindow 关闭。地图 requestedTarget/HasPath/PathNodeCount 全程不变；Console `0 error / 0 warning`。
- 验收存档在 finally 中按原字节恢复，前后 SHA-256 均为 `EDD98D6C7ED55046E8C903A36883D6AC1169D0327CC8A163138DE141B5F7381F`。最新矩阵 SHA-256=`A764AC8CA468C3EE9DB2BCE93D989DC8846132330B05E55992EB39237E9316DD`；无截图报告 SHA-256=`8184A8C98580BC124164591BDFD39EDC8881FF778529FF2FAE0E22796B77A3E0`；正式 Prefab SHA-256=`AA7B54722719EF80519F3C116043F8CC50AE0A77D05779F188CFD31AC8F84913`。
- 项目未安装 Easy Save/ES3。现有 `projectx.standalone.main-character-inventory.v1` 保留为可审计领域合同，继续使用显式 schema/version、UTF-8 JSON 与临时文件原子替换；若后续确需 Easy Save，只允许在保持领域服务接口不变的前提下做可插拔存储后端小试验，不直接替换已经验收的合同。
- 本批仍未执行 696 张全量回归、未执行 Build And Run、未读取/启动/修改 `steam_game`、未提交/推送。重建后的大场景与 `.meta` 只在本地保留；`UniversalRP.asset` SHA-256 仍为 `F292364559DFCCD9F89CAD8B446770D0FEAB16D3AD5B233C419E753D35F3E008`。

## 下一步（正式 ItemInfo/主角穿脱之后）

1. 先从 `ItemInfoUI:InitItemBtns` 的真实分支逐类梳理当前 34 个普通物品：`CanUse`、sell、`IsResolveItem`、`CanDiscard`、合成目标与来源列表；只为单机效果明确的物品建立本地命令，其他继续冻结。
2. 优先补齐 ItemInfo 的装备基础属性、强化/淬炼/洗炼动态字段；必须先给当前快照增加对应状态，不能拿模板基础值冒充实例动态值。
3. 普通物品动作验收继续使用模块级 EventSystem/Button、保存前后 SHA、地图不误触与 Console `0/0`；不跑 696 全量回归，不执行 Build And Run。

### 用户实机图驱动的 RoleWindow 视觉纠偏

- 用户提供 3 张原 Cocos 实机图，明确指出人物/背包在字体、颜色、角色尺寸上仍有差异，且背包左侧必须与人物页一致显示主角形象。只读复核 `RoleAttrUI.lua` 与 `RoleBagUI.lua` 后确认两页都显示同参数 `ModelAniNode`；后续公共层纠正已将 Unity 改为人物/主背包共用唯一模型与 `RoleEquip`，绑定同一权威 `CocosMainCharacterData`。当前档案已有坐骑/羽翼/神器，因此保留真实外观，不按截图旧账号状态擅自隐藏。
- 模型缩放从无来源的 `1.1` 调整为 `0.65`，人物页与背包页同时生效；后续 Play Mode 实测共享模型总数=`1`。人物/主背包共用玩家名、战力与底部货币：金币=`10000`、绑定通宝=`0`、通宝=`0`、神魂=`99999`；竞技积分缺乏权威单机来源，显示 `-` 并保持冻结。
- 原 `AppUIDef.lua` 的 `UICOLOR_BROWN=0x70,0x3b,0x33` 已用于人物/背包正文及侧边页签；顶部标题按实机图恢复为浅米白 `E6DAD2FF`；字体继续使用已导入原 `STXINWEI`。`RoleAttrUI:ShowBaseAttr` 会动态重写九项基础属性名，Unity 已从 CSD 占位词“力量/灵力/体质”等纠正为“物攻/物防/法防/生命/速度/命中/闪避/暴击/抗暴”。
- 装备槽和背包格不再只叠裸图标，现显示来自原 `AppDef.ColorKuangArr` 的 `ui_dikuang_icon_01..08`；品质 `3/6/7` 已从原 atlas 补齐，所有品质均使用真实原框，物品数量保持白色覆盖文字。
- 真实 EventSystem `pointerDown/pointerUp/pointerClick` 实测：Head 打开人物页、人物↔背包页签、进阶属性、关闭均通过；背包页战力=`10006`，UI 点击前后地图角色坐标不变。最终 Console=`0 error / 0 warning`，未运行 696 全量回归，未执行 Build And Run。
- 无截图报告 `Generated/OriginalRoleUi/role_window_acceptance_report.json` SHA-256=`C1452382FC8EA4C1AC3B13B9AC19F8652FA98E811592161C042CD6E98A042799`；正式 Prefab SHA-256=`D56385F91F325A8742DD5EF7D1191AFF322643B469E8B445023A7E58E074AD80`。本地重建场景现为 `227797319` bytes，继续按用户要求保留但不提交；截图/Captures 不纳入 Git。
- Git 仍为 `feature/standalone-acceptance-bot`，`HEAD==origin/main==eeaef93c57221a8367c8de471f324387565e05da`，未提交、未推送。`UniversalRP.asset` 保持 SHA-256=`F292364559DFCCD9F89CAD8B446770D0FEAB16D3AD5B233C419E753D35F3E008`，未触碰；未读取、启动或修改 `steam_game`。

## 下一步（RoleWindow 视觉纠偏之后）

1. 继续按用户实机图做模块级像素复核，优先处理仍可见的字距、字号和模型锚点；品质框 `1..8` 已补齐，不再列为资源缺口。
2. 进入普通物品功能前，先从 `ItemInfoUI:InitItemBtns` 建立当前 34 个物品的动作矩阵；使用/出售/丢弃/合成/分解只接源码与单机数据都明确的分支。
3. 继续只做当前模块 EventSystem、存档恢复、点击不寻路、Console `0/0` 验收；未经用户授权不提交、不推送。

### RoleWindow 公共层级与完整品质框纠正（覆盖上一节模型实例结论）

- 用户确认 `csd_RoleLayer.prefab` 当前 7 行差异是其本人修改，作为当前 Unity 基线保留；Source Gate 已固定当前 SHA，不回退、不覆盖。该修改仍属于用户资产，不宣称为原 Cocos 字节等价。
- `AppUIDef.lua::ColorKuangArr` 与 `ui_commonPlist.plist/png` 证明品质框 `1..8` 全部存在。此前 Unity 静态引用提取只生成 `1/2/4/5/8`，不是源资源缺失；现已从原 atlas 精确导出品质 `3/6/7`，构建器绑定真实 `01..08`，不再用相邻品质代替。
- `RoleCharacterPage/Panel_12` 现为整个 RoleWindow 的公共内容板：唯一 `RoleEquip`、唯一模型、唯一 `RoleAttribute`、唯一 `RoleBag`、唯一 `SharedCurrencyBar`，以及从三个原 Prefab 提升进来的左侧 `Synthesis/RoleResolve/PetEquipResolve`。后两者原节点都叫 `Fenjie`，合并后已按业务语义重命名，原 `CocosNodeMetadata.path` 保持不变；运行层级 `RoleResolve=1 / PetEquipResolve=1 / Fenjie=0`。
- 切页规则固定为：人物=`RoleEquip + RoleAttribute`；背包=`RoleEquip + RoleBag`；合成=`Synthesis + RoleBag`；炼化=`Fenjie + RoleBag`；分解=`Fenjie2内容 + RoleBag`。右侧 `RoleBag` 在背包/合成/炼化/分解之间保持同一实例，仅左侧切换。原 `PropSynthesis/FenjieLayer/Fenjie2Layer` 外层及其 3 个重复 `RoleBag` 已销毁。10级分解仍按55级门槛拒绝，业务数据/动作继续冻结。
- 重建正式 Prefab/场景成功。Play Mode 真实 `EventSystem` 依次发送 `pointerDown/pointerUp/pointerClick`，结果：`t1=True;t2=True;t3=True;t4=True;t5locked=True;sameRoleBag=True;parents=True;counts=True;oldRoots=False;closed=True;mapStable=True`。另临时把运行档案等级设为55验证分解页：`t5AtLevel55=True;sameRoleBag=True`，随后恢复 `level=10/tab4`，地图状态不变。最终 Console=`0 error / 0 warning`。
- 无截图报告 `Generated/OriginalRoleUi/role_window_acceptance_report.json` SHA-256=`67D97DAC974452931B9EE896B3E99376ED8502F27D74DB280410BABF93AAE1A5`；矩阵 SHA-256=`408DE5823F3ED99C1935B0870D895DE96F7ECCBB79C9DC54BAECCBFFA119EB4F`；正式 Prefab SHA-256=`65B779E40D720348FDD49F11228C16AE555D90B4698970D6B8B69E67AC6DBDC1`。场景 `186795946` bytes，只在本地保留，不提交。
- 本批未执行 696 张全量回归、未执行 `Build And Run`、未读取/启动/修改 `steam_game`、未提交/推送。分支仍为 `feature/standalone-acceptance-bot`，`HEAD==origin/main==eeaef93c57221a8367c8de471f324387565e05da`；`UniversalRP.asset` 与其他无关脏文件均保留。

### 分解页签锁定反馈修复

- 用户报告10级点击“分解”看似无效。源码确认不是按钮失效：`RoleMainUI:TabClicked(5)` 调用 `Utils:CheckModelNotOpened(EMID_SJEQUIP)`，Function_Level 155 为 `1-55`；未开放时原逻辑回退当前页，并通过 `RSI_PREVIEW_MSG2` 提示“%d级开启此功能”。此前 Unity只实现了回退，漏了提示。
- 已用原 `ui_common_tipbg`、原 RoleWindow 字体与原黄色文字补齐2秒滚动提示。10级真实 EventSystem点击结果：`selected=4; rejected=5; tipActive=True; tipText=55级开启此功能; tipLastSibling=True`；临时55级仍可正常打开 `PetEquipResolve + 同一RoleBag`，随后恢复10级。
- 正式 Prefab SHA-256=`AD9BC3064FF487F4196258BF670E355FC214CC6484C1485F1D319D13C0EC446C`；无截图报告 SHA-256=`21D4B3EDD6559C1C12EED655D4BAF47E95CC73DB5DB575F47C07BA8DC4682B74`；矩阵 SHA-256=`1036E51A6C15D7EF9B93952277C8C94447195DF1CAC68845FFCF8B0B8FEA97C5`。Console `0 error / 0 warning`；未提交、未推送。

### 普通背包 200 格虚拟化与层级精简

- 原源码证据固定：`LRoleDataMgr.lua` 的 `LCEquip.PACK_MAX=200`；`RoleBagUI:ShowRightCellInfo/ShowBagGridLock` 以 `GetPacSize()==MyHeroInfo.packageOpenNum` 区分已解锁格和 `CloseIcon` 锁格，首个锁格再按 `nextOpenPackageTime` 显示径向进度。因此普通背包状态是“有道具 / 已解锁空格 / 未解锁”，不是只生成已有道具节点。
- 正式 Prefab 不再保存 8 个 `MainCharacterBagRow_Runtime_*`，也不保存 200 个格子。最终层级为 `RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1`：`BagIcon1` 是唯一模板，`GridLayoutGroup=80×80 / spacing 5×5 / 5列`；原零尺寸冗余外层 `BagCheck` 已删除，实际滚动/裁剪节点改名 `BagViewport`，其原 `CocosNodeMetadata.path` 保留；提取 `BagIcon1` 后原 `Row` 整体删除。
- 打开背包时按“可视区 + 一屏缓冲”创建对象池。当前 viewport 高 `420`，运行池固定 `50`；顶部绑定逻辑 `0..49`，滚到底复用同一批节点绑定 `150..199`，滚动前后 child count 均为 `50`。没有一次创建 200 个 GameObject。
- 三态用运行态临时 `unlockedBagCapacity=40` 验收：同屏 `item=33 / emptyUnlocked=7 / locked=10`；随后恢复冻结快照的 `unlockedBagCapacity=200`。当前权威 player snapshot 的 `packageOpenNum=200`，所以默认界面没有锁格；开格购买与计时推进继续冻结，等待本地开格命令与时间服务。
- 正式 Prefab SHA-256=`2A47FCE43CB67B7EE9C1CB2E6A35FAC7471DDFCB8D8B738985C54F830FC924E2`；Builder=`F0F07B9D1A8EDBADB2C1CFE39E7A9EC838607E4649EB2CBD971AAA2D71785ACD`；Controller=`7FF2553BDB288F09FCDC1A6BEAE34414047E793F05734FF123B13ED0CB3AA0CD`；InventoryService=`DB62C653A1666C6521A3210A393BF0F3AA47B4F31A5CFECF7F1EF5CE4844E12A`。
- 功能矩阵 SHA-256=`217A579B09741E04B6C51E741EB493B5C346E268509BEA27E2A89E6FD39D98EA`；无截图报告 SHA-256=`7C36ABBF08B6339357F117B0331DB64E8145633AF34A47CD4BA0353EB038B4B5`。重建后 Play Mode Console `0 error / 0 warning`；未执行 696 全量回归、未执行 Build And Run、未读取/启动/修改 `steam_game`、未提交/推送。大场景 `185979223` bytes 继续仅本地保留，`UniversalRP.asset` 与所有无关脏文件未处理。

### RoleWindow / RoleCharacterPage / RoleModel 三级动态加载

- 用户制作的 `Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleCharacterPage.prefab` 已作为正式页面资产直接嵌入动态 RoleWindow，不再由构建器每次重新拼装 Role/Bag/Synthesis/Resolve。构建器只读取并校验页面中已有的装备、虚拟背包与公共页节点，不再重复创建运行子节点。
- `RoleNode` 已还原为空挂点：`csd_RoleCharacterPage.prefab` 编辑态 child count=`0`。新增独立 `ProjectXRoleModelRuntime.prefab`，仅有 `RectTransform + CocosModelAniPlayer`，无 ANI 子层，`professional/mount/wing/artifact/weaponEffect` 均为 `0`，不携带默认角色数据。
- RoleWindow 不再常驻主场景或 `ProjectXOriginalRoleScreen.prefab`。新增 `ProjectXRoleWindow.prefab`；正式链路为 `Head/Bag Button -> ProjectXOriginalStandaloneGameController 动态实例化 RoleWindow -> RoleUiController 从场景当前 CocosMainCharacterController.Character 取值 -> 在 RoleNode 实例化 RoleModel prefab 并 Configure`。关闭时先关闭模型再销毁整个 RoleWindow，HUD 恢复；再次打开创建新窗口/新模型实例。
- 真实 EventSystem `pointerDown/pointerUp/pointerClick` 验收：点击 Head 前 active RoleWindow=`0`，点击后=`1`；模型父节点=`RoleNode`、`IsLoaded=true`、加载5层。模型 `[professional,mount,wing,artifact,weaponEffect]=[1,3,3,1,1]` 与地图当前主角完全一致。关闭按钮点击后 active RoleWindow=`0`、动态控制器引用清空、HUD恢复；再次点击 Head 创建不同 instance id，且仍只有1个窗口与1个已加载模型。
- 正式主屏 Prefab SHA-256=`79C5AB2CCDF3D68AB75C8B6E30958DE12C879E575E238C6F913A403324BA6565`；RoleCharacterPage=`B90F05CCE777AA4E0B8E71D90BFBAC6C48F8E444D48D6F2713A57266EFB421F5`；RoleWindow=`201C5CAE6CA73AFBAAE95CAB45F0077CDAB610F0AA850CBDDA3F7AADD730DFC2`；RoleModel=`399DF6E129212459A5F56C61F8EF1F6921E23A9E30600483863898284CBDDF9C`。
- Builder SHA-256=`89E0AC6420A23EDD6FD3D1F9D0AC763D44AF2023B2F625F1AE39BDF1F4B3A3F0`；RoleUiController=`C489EFB8D646C2FEA4B91F0AA532ADE3B338672F9E958819937404C8C5BB10C5`；StandaloneController=`9731E41F26567960594AD58F787C8CED219A326A41462649FE7D33EB8EFC2B91`。矩阵=`DD271FAC5AC7DC06FF2E448E6917B42CFA321BDD73E9447CF2BBBA9BC33292F2`；无截图报告=`90A41F6025E5A005C6572BE4B6967951049B2B0ADE9C3DE50626FF5BF08DBCBF`。
- 重建后本地场景降为 `143377835` bytes，仍按用户要求不提交。Play Mode Console `0 error / 0 warning`；未执行696全量回归、未执行Build And Run、未读取/启动/修改`steam_game`、未提交/推送；`UniversalRP.asset`与其他无关脏文件均保留。

### 主角背包分类样本、ItemInfo 全格点击与脚本拆分

- 用户要求清空旧测试背包，并按原表每类只放一个代表物品。当前 seedRevision=`2`，背包 `17` 项：八类主角装备 `1/31/41/51/61/71/81/91`，以及婚戒/普通物品/可使用礼盒/自动使用/单次使用/批量使用/神将天书/改名卡/活跃礼盒 `101/13/15/16/17/19/21/22/23`；已穿戴主角装备 `8` 槽保留。定义、名称、描述、来源和 pictureId 均只读解码原 `item_template.dat`，图标全部来自原 `res/item`，缺图 `0`。
- 旧存档只在 `seedRevision` 低于新种子时执行一次可控刷新；随后玩家穿戴、卸下和整理继续保留，不会每次打开重置。当前仍是开发期 UTF-8 明文 JSON。
- `ProjectXOriginalRoleUiController` 已降为窗口/页签/数据服务编排器。子功能拆为 `ProjectXRoleBagController`（200 格虚拟池和三态）、`ProjectXRoleEquipmentController`（八槽显示/点击）、`ProjectXRoleItemInfoController`（原 ItemInfoLayer 字段与动作意图）、`ProjectXRoleModelController`（RoleNode 动态模型）；共用只读 `ProjectXRoleItemViewCatalog`。新脚本均补充中文 XML 职责说明与关键算法注释。
- 用户纠正 C# 不得写死属性中文或另造文案表。已删除临时 `role_ui_text_catalog.json`：九项属性名称完全保留原 CSD/Prefab 文本，运行时只写 `AttributeNum` 数值；页标题取原页签 Button 文本；“穿戴/卸下/需求职业/职业名/级开启”由 Builder 直接读取原 `client/ProjectX/src/Common/Tips.lua` 键并序列化进正式 Prefab。Source Gate 新增 Tips.lua SHA，键缺失或源表漂移会阻止构建。
- 原 `ItemInfoUI.lua` 的 Bag/Equip 分支会清空 `typeLabel`，Unity 同样保持空，不自创“类型/背包中/已装备”等标签。装备详情显示原图标、名称、品质名色、原表职业要求、`item_template` 描述与来源；普通道具使用/出售/丢弃/合成/炼化/来源跳转仍冻结，等待对应单机命令。
- RoleEquip 点击详情已完整接入。Play Mode 用真实 `EventSystem` 的 `pointerDown/pointerUp/pointerClick` 验收：背包代表物 `17/17` 打开正确 itemId，RoleEquip `8/8` 打开正确已穿戴 itemId，详情关闭 `25/25`；总 UI pointer click=`53`。背包正式 Prefab 仍只有一个 `BagIcon1`，运行池=`50`，逻辑容量=`200`；全部点击前后地图 requestedTarget/HasPath/PathNodeCount 不变。Console=`0 error / 0 warning`。
- 存档底层新增最小接口 `IProjectXSaveStore`，当前后端为 `ProjectXJsonFileSaveStore`（明文 JSON + 临时文件原子替换）。Easy Save 3 尚未安装、当前代码不引用 ES3；进入统一存档后端替换阶段时再通知用户安装，并新增 ES3/AES 适配器，领域服务与数据合同不改。
- 正式 RoleWindow Prefab SHA-256=`E4E0E9EFA20BD7AEFD017BAD4B3CFA806668DBEFA8067B1C17A6EF11EF51A829`；Builder=`9AD19EC45284C587F22EAB73DB3D0CBAE88DB2E12914D81BE9CEC603E132A608`；窗口编排器=`5FBD1384E88B32266FA050D5E5996699CDB8D3489E3C7D774AC1E87D1FB84758`；InventoryService=`E17603D8C22FEEBE5CC5A4C394D1E8A74D8597ED33364EF32776CDE404DA4FFF`。本地重建场景 `143377106` bytes，继续不提交。
- 无截图报告已更新：`Generated/OriginalRoleUi/role_window_acceptance_report.json`，SHA-256=`8B1F34C4A8EB2C27214277714E937EF0A73C273FB9C4E44E54CF06975F8C7625`。未执行 696 全量回归、未执行 Build And Run、未提交、未推送；分支/HEAD/originMain 仍为 `feature/standalone-acceptance-bot / eeaef93c... / eeaef93c...`。`UniversalRP.asset`、Captures、截图及其他无关脏文件均未处理。
## 2026-08-13 普通背包正式持久化与合成闭环

- 修正正式存档策略：`main_character_inventory_seed.json` 只在本地存档不存在时首次建档；已有 `standalone.main_character_inventory.state` 不再因 `seedRevision` 提升被测试种子覆盖。存档继续位于 `Application.persistentDataPath/ProjectX/Profiles/main_character_inventory.json`，UTF-8 JSON 通过临时文件 + `File.Replace` 原子写入。
- 接入原 `Common.InputNumUI + EnterNumLayer.csb` 数量输入界面，来源 SHA 已纳入 `ProjectXOriginalUiSourceGate`。真实 EventSystem 输入 `10`：道具 1165 从临时夹具 `12` 扣至 `2`；退出 Play、重新进入并重新实例化 RoleWindow 后仍为 `2`，证明不是会话内存数据。
- ItemInfo 按原 `InitItemBtns` 动作顺序支持多按钮：穿脱/使用/合成、出售、炼化或丢弃、来源。当前代表样本的 `sell` 全为 `0`，因此原规则不显示出售；501 实测显示 `合成/丢弃/来源`，来源文本来自原 `origin + structuredSource`。
- 按原 `hecheng.dat` 与 `RoleSynthesisUI` 接入材料选择、单次合成(op=4)、全部合成(op=5)、材料扣除、产物堆叠/入首个空格和原子保存。夹具中 501×7 全部合成后为 501×1 + 502×2；退出 Play 重新进入后仍为同值。
- 两组持久化验收均在 finally 语义下恢复测试前存档，前后 SHA-256 均为 `F1CF4AD68328E2EE9DBD843405F5ABBF1FB20BEABE7042902FB6959EB25BCECD`，残留 `0`；Unity Console `0 error / 0 warning`。报告：`Generated/OriginalRoleUi/backpack_persistence_acceptance_report.json`。
- 尚未宣称普通背包全功能完成：道具具体使用奖励/效果、真实可出售样本的货币事务、炼化选择与神魂持久化、来源模块图标与实际跳转仍待补齐。未读取/启动/修改 `steam_game`，未执行 696 全量回归或 Build And Run，未提交/推送，未处理 `UniversalRP.asset` 与其他无关脏文件。

## 2026-08-14 普通道具真实使用奖励与跨进程保存

- 新增独立 `ProjectXRoleItemUseService`，不把使用、合成、穿脱等业务堆进同一脚本。Builder 从原服务器 `drop_matching.xml -> level_reward.xml -> reward.xml` 闭合奖励链并序列化到物品定义；运行时只有闭合成功的道具才显示“使用”，未接效果的类型不再伪装成单纯扣数量。
- 本轮没有改存档造数量，也没有使用临时夹具。直接从恢复后的正式玩家存档 revision `8` 取已有 `1121x1` 与 `580x1`，经真实 EventSystem 点击可见背包格及 ItemInfo“使用”：`1121 -> 834x40 + 神魂75`，`580 -> 2251x1`；结果写入 revision `10`，动作后存档 SHA-256=`09F323DDF29FB6E784ADAD5BB140E844744A12EBABB92EE7FB5E53E96340C935`。
- 停止 Play 后重新进入、再次通过 EventSystem 打开背包，新进程加载态仍为 `1121=0 / 834=40 / 神魂=100074 / 580=0 / 2251=1 / money=10000 / revision=10`，证明奖励与消耗均来自磁盘存档，不是会话内临时数据。
- 验收结束已把原玩家存档精确恢复：前后 SHA-256 均为 `F1CF4AD68328E2EE9DBD843405F5ABBF1FB20BEABE7042902FB6959EB25BCECD`，revision 回到 `8`，`1121/580` 均恢复，残留 `0`。Console=`0 error / 0 warning`。
- 正式 RoleWindow Prefab SHA-256=`29E450AD328090208610A6CCAAE1563418745B90038EEBE1518C4E740E2AA39A`；ItemUseService=`9B9555B0AC7DD4454ADC78D5F911089D137B588D2E5E99E100386DD9DA36BE31`；InventoryService=`3C167E8EA92D33967B50F9C1CBB8810B741DA365143285AAF2B7AD2CFC497C40`；Builder=`435E9463B72D74792FD3DA663DD2C4ACF9BA86F2BE21D63C502C587CA3841254`。
- 普通背包仍未整体宣称完成：当前真实存档样本 `sell=0`，不能伪造出售通过；炼化需要真实可炼化物进入玩家存档；活动、商店、副本等外部来源目的地仍是独立迁移依赖。未执行 696 全量回归、未执行 Build And Run、未提交/推送，未处理 `UniversalRP.asset` 与其他无关脏文件。
- 来源显示已继续拆成独立 `ProjectXRoleItemSourceController`。真实存档物品 `501` 经 EventSystem 打开来源面板后，按原 `m_source` 解析出 `211/33/17`，三枚原图标全部显示；这三个外部系统尚未迁移，因此按钮明确禁用，不再出现“可点但什么也没发生”。RoleWindow 内部 `112/113/114` 跳转已接到合成/炼化/分解页签，但当前正式存档没有含这些来源且可直接点击的真实物品，未用夹具宣称通过。

## 2026-08-14 角色模块复盘后的迁移标准停点

- 用户要求先总结角色大模块的错误与迭代方式，形成标准并确认后，才继续修 Bug 或迁移其他功能。当前实现工作已暂停，没有继续修改角色代码、Prefab 或正式存档。
- 新增讨论稿 `MigrationSpecs/MIGRATION_STANDARD_V1.md`，固定最终 Prefab、原 Lua、真实协议/配置/存档和真实验收四个真相源，并规定一个页面/按钮/列表只能有一个业务所有者。
- 用户补充两项强制门禁：所有代码调整必须留下函数级备注；每个小模块实施前必须核对前端代码、服务器代码、配置表、协议号和数据来源，详细说明迁移范围内每个函数，并形成 MD 交由用户确认。
- 新增 `MigrationSpecs/SUBMODULE_SOURCE_AUDIT_TEMPLATE.md` 与 `MigrationSpecs/CODE_CHANGE_NOTE_TEMPLATE.md`；项目级 `AGENTS.md` 已引用上述门禁。
- 迁移规范已于 `2026-08-14` 由用户以“确认规范 v1.1”正式确认。后续角色窗口、背包、合成、炼化、分解和其他模块必须执行 v1.1 门禁；每个小模块仍需先提交独立源码审计文档并单独获得用户确认。
- 用户要求面向他的所有术语使用中文；规范、模板和项目规则已改为中文状态、中文数据来源、中文验收术语。代码类名和函数名必须保留原文时，首次出现补充中文解释。
- 用户询问大模块验收后能否清除全部子节点上的 `CocosNodeMetadata`（Cocos 节点元数据组件）。只读审计确认角色页当前有 `242` 个该组件，原 Lua 节点查找、路径别名、逻辑适配器、控制器、构建器和来源门禁仍直接依赖，当前不能删除。
- 规范新增“元数据解耦”门禁：大模块验收后可单独建立优化小模块，先生成集中节点绑定表并移除运行时依赖，再只清理发布运行版预制体；Cocos 导入源和用户视觉基准预制体继续保留，未经确认不得批量删除。
- 用户继续要求明确是否引入 YooAsset、Easy Save 3（ES3），并规范 C#脚本与项目资源目录。只读审计确认：当前 ProjectX 有143个C#脚本，85个位于 `Migration/Runtime`、58个位于 `Migration/Editor`，程序集定义文件为0；YooAsset未安装，ES3未安装，当前只有 `IProjectXSaveStore` 抽象和 JSON 原子写入后端。
- 已确认 `MigrationSpecs/PROJECT_STRUCTURE_AND_PLUGIN_STANDARD.md` v1.1。建议在角色大模块验收后、第二个大模块前独立引入 YooAsset；ES3 仅在用户提供正版授权资源包后作为 `IProjectXSaveStore` 后端引入。两者均禁止被业务脚本直接调用。
- v1.1 同时规定目标 `Scripts/Runtime/Core/Infrastructure/Shared/Features`、`Editor`、`Tests` 目录，程序集最小拆分，以及正式运行资源、迁移源、生成资源、第三方插件和测试证据分区。插件安装、文件移动和程序集调整仍须各自先审计、再确认、后实施。

## 2026-08-14 迁移规范 v1.2 确认与角色模块下一停点

- 用户已用原文“确认没问题，下一个什么？我们新窗口继续”确认 `MigrationSpecs/MIGRATION_STANDARD_V1.md` 与 `MigrationSpecs/PROJECT_STRUCTURE_AND_PLUGIN_STANDARD.md` v1.2。
- v1.2 新增：中文小模块文件名、正式UI顺序与前置依赖告知、单次实施边界、未知值初始化、多存档字符串ID、运行时视觉适配白名单、编辑器/独立程序分级验收、结构化报告及发布纳入/排除清单。
- 本地角色ID合同已按用户纠正改为字符串 `<Unix秒级时间戳>-<同秒序号>`：例如 `1786697729-0000`；同秒序号单调递增，进程重启、时间回拨、旧档导入产生碰撞时继续增加序号。人物页只显示 `1786697729` 时间戳主体，不显示 `yyyyMMdd...` 明文日期。
- 角色模块按 `MigrationSpecs/Role/00-角色大模块UI顺序与功能盘点.md` 的正式UI顺序继续。下一个小模块是 `02 主角装备展示、详情、卸下/穿戴/交换与属性联动`。
- 新窗口不得直接实施02。首先从新G0复核01尚未通过的独立运行程序门禁：`csd_UImainLayer.prefab`存在本轮之前的SHA漂移，必须判断该文件是用户修改、已提交基线还是应更新来源门禁；禁止覆盖。若证明为与角色窗口无重叠的范围外修改，按v1.2记录外部阻断/隔离证据和精确恢复动作，再决定是否允许进入02审计。
- 02只允许先创建 `MigrationSpecs/Role/02-主角装备展示详情与穿脱交换.md` 源码审计，完整覆盖原Lua/C++、服务器协议17、配置表、逐字段收发、八个有效槽、详情、穿戴/卸下/交换、属性与模型联动、正式存档及失败回滚。审计交用户确认前禁止修改业务代码、Prefab、场景和正式存档。
- 当前分支/本地HEAD/远端SHA：`feature/standalone-acceptance-bot` / `0ca43fce191c27d3811b2acfa472d9c0c8608009` / `0ca43fce191c27d3811b2acfa472d9c0c8608009`。v1.2规范、模板、`AGENTS.md`及本段HANDOFF尚未提交或推送。
- 继续保留全部无关工作树内容：`csd_UImainLayer.prefab`、`UniversalRP.asset`、角色截图、可重建大场景及`Captures`；未经用户明确授权不得纳入提交。

## 2026-08-14 角色02首批事务层实施（整体仍未通过）

- 用户确认：01 G5保持外部阻断但允许02准备；协议77本地不模拟尾字节并登记“旧协议保留字段，当前无业务语义”；交换采用服务器两分支；授权 `main-character-inventory` schema v2多存档与保留v1源文件的加法迁移；同 transactionId只执行一次；属性真值只接受真实服务器 fixture/数据库实例快照。
- `server/sql/role_xiuxian.txt` 虽含真实数据库导出，但属于修仙机器人表；示例 id80 解压后首模板ID=88，与当前从5001起的 `item_template` 异版本，不能闭合正式角色属性真值。属性/战力继续冻结；恢复动作是提供同版本 `role_info.equipment/package + 角色属性/战力` 快照或运行服务器fixture。
- 已实现 `projectx.standalone.main-character-inventory.v2`：字符串 saveId/roleId/transactionId、每档独立路径、v1只读加法迁移、强化/淬炼/当前及备选洗炼/自定义名承载、职业失败、首空格/满包交换、卸下满包失败、成功事务幂等记录和保存故障回滚。
- 原 Lua仍控制穿脱调用、失败提示、成功事件和槽5模型事件；C#只返回本地服务结果并桥接。未接入属性/战力新公式。
- Unity纯内存验收报告 `Library/Role02Acceptance/role02_inventory_acceptance_report.json`：`10/10 PASS`、`0 FAIL`，已覆盖日期ID迁移、Unix秒显示、同秒防碰撞与STXINWEI字体资产；刷新/编译/验收后 Console=`0 error / 0 warning`。正式v1存档SHA仍为 `74516CDA91C6BF4E340E18B9CDB1B9E82D29CDE643FB77E7E33DAFA55B8398C6`。
- 审计与函数级备注：`MigrationSpecs/Role/02-主角装备展示详情与穿脱交换.md`、`02-主角装备展示详情与穿脱交换-代码调整备注.md`。
- 02整体仍未通过：缺真实属性fixture、正式Lua UI/EventSystem、动态详情、槽5唯一模型、跨进程Player及完整恢复矩阵。未改Prefab/场景，未安装YooAsset/ES3，未移动资源，未提交、未推送；UImain、UniversalRP、截图、场景、Captures继续隔离。

### ItemInfo 重复瞬态文本缺陷修复

- 用户实测发现：每次点击装备重新打开详情，`infoListView/__LuaListContent` 下都会继续增加 `__CocosTransient__ccui_Text`，造成数据重复和排版错误。根因是原 Cocos 每次销毁 ItemInfo 节点，而 Unity 为保留最终视觉复用同一个 `RoleItemInfoLayer` Prefab；旧关闭流程只隐藏来源节点，没有清掉 Lua 动态子树。
- `ProjectXLuaRuntime.cs` 新增复用型 Prefab 瞬态子树清理：只删除绑定完成后由 Lua 创建的非来源节点；先隐藏并脱离层级，再延迟销毁，覆盖同一帧关闭后立即重开。来源 Prefab 节点和构建期序列化节点全部保留。
- 真实 EventSystem 逐槽验收：星耀冠、天衣、珠翠玉环、平步青云、黑炎刀、秘魔灵珠、石中戒、三清护手 `8/8` 均打开各自名称与内容；每次打开活动瞬态文本/列表固定 `4/2`，关闭后 `0/0`。乱序 `5→2→8→1` 复点内容随装备正确切换，关闭残留始终 `0`；另做3轮同帧开关压力，未累积。
- 修复后脚本 SHA-256=`FA57D62A0F701723F158CEE2805FDD8E1C7320DD29D371090B7A284D87816CA6`；截图 `game/kapai/Captures/Role02/role02_iteminfo_slot5_after_multi_slot_regression.png`；Unity Console=`0 error / 0 warning`。02整体状态仍不因该Bug修复升级为完全通过。

### 角色ID Unix时间戳与字体纠正

- 用户明确要求：ID字体为 `STXINWEI`；ID显示截图中的 Unix 秒级时间戳，不显示 `yyyyMMdd...` 明文日期。
- `IDNum` 当前正式 Prefab 已绑定 `Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF`，未改写 Prefab。存档身份改为 `<Unix秒级时间戳>-<同秒序号>`，界面只显示时间戳主体；现有日期格式和v1 Unix纪元100纳秒格式均支持加法迁移。
- 正式默认v2档已从 `20260814083429382-0000` 原子迁移为 `1786696469-0000`；revision=`12`、equip=`8`、bag=`17`。真实EventSystem点击Head后：`IDNum.text=1786696469`、`font=STXINWEI`、10位时间戳断言通过。
- 验收截图：`game/kapai/Captures/Role02/role02_unix_timestamp_stxinwei_verified.png`；InventoryService SHA-256=`A1FC55D249624318E6913C0B121D8225EA22B27411AB9401E98C259D16604CC4`，Bridge SHA-256=`8CA5F6A88C1A78B3CC4F43C33A4C740047CE429627B4713CA7DCE9A741151066`；Console=`0 error / 0 warning`。

## 2026-08-14 Role02 当前 main 可完成门禁收口

- 基线固定为 `main / 309b270a5013017a5206b2f6a3c427369620c747`。已完成新G0，只为 `csd_RoleCharacterPage.prefab` 与 `csd_ItemInfoLayer.prefab` 生成逐节点Markdown（264/33节点），两个Prefab生成前后SHA不变；未批量生成其他界面文档。
- 已修复正式Lua链路：背包装备实例与“已穿戴状态”分离；动态强化、自定义名、淬炼、当前/备选洗炼进入ItemInfo；原Lua消息注册/派发恢复；动态动作克隆激活；槽5LightEffect驱动人物页与地图唯一模型武器层。未新增或猜测属性/战力公式，详情明确不显示未验证战力。
- Editor正式EventSystem已通过：8/8有效装备槽详情；有空格卸下/穿戴；200/200满包交换；错职业零写；同事务幂等；保存故障回滚；A/B多存档隔离；窗口关闭瞬态残留0；人物页与地图模型武器层同步且无重复角色模型。
- 最新事务报告 `game/kapai/Library/Role02Acceptance/role02_inventory_acceptance_report.json` 为 `10/10 PASS / 0 FAIL`，生成时间 `2026-08-14T11:53:36.5585780Z`；最终Unity刷新/编译 Console=`0 error / 0 warning`。临时Role02夹具已精确删除，残留0；这些新建测试档不可恢复，正式默认档未作为夹具使用。
- 非Development Player仅完成build-only。三个独立Phase A进程均正常加载场景后超时，没有报告、测试档或Phase B证据；因此Player跨进程门禁为真实终止阻断，Role02整体仍**未通过**。下一任务先验证最终构建场景验收组件和最早Awake命令行，再只跑A；A成功后才能跑B。测试Builder已改为SessionState门控，验收组件不会注入其他普通构建。
- 属性/战力继续冻结。恢复条件仍是同版本真实 `role_info.equipment + package + 角色属性/战力` 快照或可恢复服务器fixture，经独立审计确认后再实施。
- 本轮误触一次ModelAni源码等价菜单，受保护报告内容仍为16/16，Git差异仅时间戳；因文件任务前已脏，无法恢复任务开始瞬间值，已停止触碰并在Role02代码备注登记。
- 未读取/启动/修改`steam_game`，未执行696截图验收，未执行Build And Run，未开始程序集拆分或新业务模块，未提交、未推送；UImain、UniversalRP、截图、大场景、Captures及其他用户脏文件继续隔离。

## 2026-08-14 CSharp脚本目录整改审计

- 用户要求“目前cs脚本很多了，还是尽快进行项目目录整理”。已建立独立分支 `feature/project-structure-cleanup`，未混入角色业务修复。
- 当前 `Assets/ProjectX/Migration` 共144个C#：Runtime 85、Editor 59；缺失同名`.meta`为0、Runtime引用`UnityEditor`为0、项目`.asmdef`为0。
- 已创建 `MigrationSpecs/ProjectStructure/01-CSharp脚本目录整改.md` v0.1，完整登记144个脚本的目标分层，并规定纯路径移动、GUID/SHA不变、分批编译回归和最终全UI保护回归。
- 本轮目录移动不同时增加asmdef；程序集拆分在目录稳定后独立审计。角色02仍保持原门禁状态，不因目录整理升级为完全通过。
- 用户已回复“确认”，授权按v0.1进入G0-G6纯路径移动；程序集仍须另行审计。当前开始建立144个脚本的SHA/meta GUID基线。
- 目录纯移动的G6门禁已纠正为模块级验证，不要求696截图全UI回归。本轮曾因旧表述误触发一次受保护自动验收；未重复触发，等待Unity自行结束，后续以GUID/SHA、编译0/0、ModelAni、Role02和关键菜单为准。
- 用户进一步明确：“后续除非我告知，要不然不用跑696截图”。已写入项目 `AGENTS.md` 作为硬规则；任何模块或全局改动都不得自行把696截图作为默认回归。
- CSharp纯目录移动G0-G6已完成：144/144脚本迁入 `Assets/ProjectX/Scripts`，缺失meta=0，脚本SHA/meta GUID聚合指纹始终为 `CBCC98E36C7999FE33C3E73B5E1129514299836F83F57CF29184CAEE093D5037`；旧空 `Migration/Runtime`、`Migration/Editor` 已删除。
- 最终模块回归：ModelAni源码等价16/16、Role02 10/10 PASS、关键Editor菜单可发现、Console 0错误/0警告。程序集仍为0个，后续必须另建asmdef审计，不得与本次纯移动混批。
- 误触发的696截图任务自行结束并报告6个既有视觉差异，均来自本轮未修改的RoleLayer及本地隔离UImain；该重任务不属于目录整改门禁，未据此修改任何Prefab或场景。

## 2026-08-14 UI人工细化与节点文档

- 用户明确后续 UI 视觉细化由其本人完成；Codex 只处理用户无法自行调试的操作、行为故障和明确指定的界面调整，不得主动覆盖人工 Prefab 改动。
- 用户进一步纠正：节点文档不用一次性覆盖全部界面，必须在每个界面迁移前按需准备。本轮临时生成的233份全量文档已撤出工作树，不纳入提交。
- 新增 Unity 菜单 `ProjectX/Documentation/Generate Selected Cocos UI Node Markdown`。在 Project 窗口选中本次目标 Prefab 后，只生成该界面的节点级 Markdown。
- 单界面文档包含完整层级路径、激活状态、RectTransform、组件、资源引用、交互配置和人工调整入口；Prefab 结构或关键节点属性改变时，与该界面变更同批更新。
- 重新导入生成 Prefab 前先保护用户人工细化，禁止未经授权批量覆盖。工具编译与抽样生成验证均为 Console 0错误/0警告，未运行696截图。

## 2026-08-14 Role02 非Development Player门禁解除

- 基线保持`main / 309b270a5013017a5206b2f6a3c427369620c747`，沿用当前本地脏工作区，未提交、未推送。
- 已确认旧Player阻断根因：`SessionState + PostProcessScene`没有把验收组件序列化进最终场景。Builder现改为构建临时场景副本，显式加入并校验唯一验收组件，构建结束恢复原场景并删除临时资产；最新构建`Succeeded`、`developmentBuild=false`、组件数1、错误0。构建报告记录5条warning，最终Unity Console为`0 error / 0 warning`。
- Phase A独立PID=`98216`、exit=`0`，revision `1→2`，状态SHA=`822DD8984D184FE09AB9D06024E2C6BDDA67D1591B30049DA33F49AFC6D387E5`；Phase B独立PID=`53576`、exit=`0`，逐字节读取同一A状态SHA，revision `2→3`，事务只推进一次，隔离档SHA不变。
- Phase B恢复后主档和隔离档均为`MISSING`，夹具文件残留0、瞬态残留0、Player进程残留0。聚合证据：`Generated/OriginalRoleUi/Role02/role02_player_acceptance_report.json`；构建证据：同目录`role02_player_build_report.json`。
- 用户复现的`Original Lua role model already has one live proxy`已修复。原Lua的属性/背包子页会各自创建`ModelAniNode`，Unity现在由新子页接管唯一代理；真实Play模式`属性→背包→属性→背包`及关闭重开回归后，活动窗口模型1、活动代理1、Console `0/0`。
- 结论：Role02当前可实施的非Development Player跨进程A/B门禁真正通过。属性/战力公式仍冻结，直到取得同版本真实`role_info.equipment + package + 角色属性/战力`fixture或可恢复服务器fixture；不得据此开始程序集拆分或新业务模块。

## 2026-08-14 迁移规范v1.3与兼容层职责边界

- 新增 `MigrationSpecs/COMPATIBILITY_LAYER_BOUNDARY_STANDARD_V1.md`，汇总人物/背包阶段的兼容层越权、双重所有者、Prefab覆盖、事务影响集合丢失、0基/1基错位、动态对象残留和存档验收污染风险。
- 核心规则：兼容层只能做 Cocos→Unity API翻译、数据桥接、纯平台视觉适配和生命周期，不得替原 View Lua 决定页签、显隐、装备、背包或弹窗业务。
- 用户以“`1.2版本不要升到1.3么？`”明确确认版本升级。`MIGRATION_STANDARD_V1.md`现为v1.3，兼容层规范状态为“已确认”；`AGENTS.md`、源码审计模板和代码调整备注模板已同步强制所有权矩阵、四类兼容范围、完整事务影响集合及单一索引转换门禁。
- 本轮只修改治理文档，没有因此修改业务代码、Prefab、程序集或回归范围。
- 未读取/启动/修改`steam_game`，未执行696截图或Build And Run；受保护报告、Prefab、场景、截图、Captures继续隔离。
