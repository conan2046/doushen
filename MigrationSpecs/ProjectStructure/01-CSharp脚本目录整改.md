# 项目结构/01 CSharp脚本目录整改

状态：`纯目录移动完全通过；程序集待独立审计`
文档版本：`v0.1`
适用迁移规范：`v1.2`
创建日期：`2026-08-14`
用户本轮要求：`目前cs脚本很多了，还是尽快进行项目目录整理`
确认原文/日期：`确认` / `2026-08-14`

## 1. 目标与边界

- 目标：将 `Assets/ProjectX/Migration/Runtime` 与 `Assets/ProjectX/Migration/Editor` 中的144个项目脚本迁入 `Assets/ProjectX/Scripts` 正式分层目录。
- 本轮只做路径整理：移动 `.cs` 时必须原样移动同名 `.meta`，不修改脚本内容、类名、命名空间、序列化字段、菜单路径或业务行为。
- 本轮不新增 `.asmdef`。目录稳定后，另建“程序集拆分”审计，重新核对xLua、编辑器反射、序列化类型和独立程序构建。
- 本轮不移动 Prefab、Scene、图片、Lua、配置、StreamingAssets、第三方插件或 Cocos 迁移源。
- 本轮不处理 YooAsset、ES3，不读取、启动或修改 `steam_game`。
- 角色02仍保持当前门禁状态；目录移动不作为角色02业务通过证据。

## 2. 当前证据

| 项目 | 当前结果 |
|---|---:|
| ProjectX C#总数 | 144 |
| `Migration/Runtime` | 85 |
| `Migration/Editor` | 59 |
| 缺失同名 `.meta` | 0 |
| 项目 `.asmdef` | 0 |
| Runtime直接引用 `UnityEditor` | 0 |
| 最大脚本 | `ProjectXLuaRuntime.cs`，约106.9KB |

高引用脚本必须保持 GUID 不变：`CocosNodeMetadata.cs`被238个YAML资产引用，`CocosUiBinding.cs`被236个引用，`CocosUiScrollProxy.cs`被121个引用，`CocosUiCompatibilityRuntime.cs`被24个引用，`ProjectXLuaRuntime.cs`被16个引用。

## 3. 目标目录与完整文件清单

以下清单覆盖全部144个脚本；每项均包含同名 `.meta`。

### 3.1 Runtime正式代码（56）

#### `Scripts/Runtime/Core/Presentation`（1）

`ProjectXOriginalStandaloneGameController.cs`

#### `Scripts/Runtime/Infrastructure/Config`（3）

`CocosCharacterProfileProvider.cs`、`CocosUnityCharacterProfile.cs`、`ProjectXStandaloneDataService.cs`

#### `Scripts/Runtime/Infrastructure/LuaBridge`（1）

`ProjectXLuaRuntime.cs`

#### `Scripts/Runtime/Infrastructure/Persistence`（2）

`ProjectXSaveStore.cs`、`SinglePlayerSaveData.cs`

#### `Scripts/Runtime/Shared/Cocos/Animation`（7）

`CocosAniData.cs`、`CocosAniPlayer.cs`、`CocosLayeredAniEffect.cs`、`CocosModelAniPlayer.cs`、`CocosMountData.cs`、`CocosSceneEffectData.cs`、`CocosSceneEffectLayer.cs`

#### `Scripts/Runtime/Shared/CocosUi`（10）

`CocosNodeMetadata.cs`、`CocosUiAniBindingSet.cs`、`CocosUiAuthoritativeRegistry.cs`、`CocosUiBinding.cs`、`CocosUiCompatibilityRuntime.cs`、`CocosUiPageController.cs`、`CocosUiScreen.cs`、`CocosUiScrollProxy.cs`、`CocosUiTransientContainer.cs`、`CocosUiView.cs`

#### `Scripts/Runtime/Shared/Presentation`（2）

`ProjectXMainHudController.cs`、`TopCurrencyBar.cs`

#### `Scripts/Runtime/Features/World`（12）

`CocosMainCharacterController.cs`、`CocosMainCharacterData.cs`、`CocosMainWorldController.cs`、`CocosMapCameraFollow.cs`、`CocosMapCharacterMotor.cs`、`CocosMapClickToMove.cs`、`CocosMapCollisionGrid.cs`、`CocosMapDepthItem.cs`、`CocosMapDepthLayer.cs`、`CocosMapEntityLayer.cs`、`CocosMapEntityProfile.cs`、`CocosMapEntityView.cs`

#### `Scripts/Runtime/Features/Role/Domain`（1）

`ProjectXRoleAttributeCalculator.cs`

#### `Scripts/Runtime/Features/Role/Application`（3）

`ProjectXRoleItemUseService.cs`、`ProjectXStandaloneMainCharacterInventoryService.cs`、`ProjectXStandalonePetEquipmentService.cs`

#### `Scripts/Runtime/Features/Role/Presentation`（8）

`HeroCharacterScreen.cs`、`HeroRosterController.cs`、`ProjectXLuaRoleBackpackBridge.cs`、`ProjectXLuaRoleWindowController.cs`、`ProjectXOriginalPetEquipmentController.cs`、`ProjectXOriginalRoleUiController.cs`、`ProjectXRoleEquipmentController.cs`、`ProjectXRoleModelController.cs`

#### `Scripts/Runtime/Features/Bag/Presentation`（5）

`ProjectXRoleBagController.cs`、`ProjectXRoleItemInfoController.cs`、`ProjectXRoleItemSourceController.cs`、`ProjectXRoleItemViewUtility.cs`、`ProjectXRoleQuantityInputController.cs`

#### `Scripts/Runtime/Features/Synthesis/Presentation`（1）

`ProjectXRoleSynthesisController.cs`

### 3.2 Editor正式工具（33）

#### `Scripts/Editor/Bootstrap`（1）

`ProjectXMcpBootstrap.cs`

#### `Scripts/Editor/Builders/Animation`（3）

`CocosCompositeAnimationBuilder.cs`、`CocosModelAniPlayerEditor.cs`、`CocosReferencedFxMigrationBuilder.cs`

#### `Scripts/Editor/Builders/CocosUi`（6）

`CocosUiAniBindingBuilder.cs`、`CocosUiAuthoritativeRegistryBuilder.cs`、`CocosUiFeatureSampleBuilder.cs`、`CocosUiScrollPagingMigrationBuilder.cs`、`CocosUiScrollPagingNodeMatrixBuilder.cs`、`CocosUiScrollPagingRecoveryBuilder.cs`

#### `Scripts/Editor/Builders/Role`（1）

`ProjectXOriginalRoleUiBuilder.cs`

#### `Scripts/Editor/Builders/World`（6）

`CocosMainCharacterIntegrationBuilder.cs`、`CocosMainWorldBuilder.cs`、`CocosMainWorldInteractionBuilder.cs`、`CocosMapEntityBuilder.cs`、`CocosMapMigrationPreviewBuilder.cs`、`CocosMapMovementBuilder.cs`

#### `Scripts/Editor/Importers/CocosUi`（16）

`CocosUiCommonPrefabBuilder.cs`、`CocosUiDumpLoader.cs`、`CocosUiFontBindingIndex.cs`、`CocosUiFontMigrationBuilder.cs`、`CocosUiFontNativeEvidenceBuilder.cs`、`CocosUiImportAutoRun.cs`、`CocosUiImportModels.cs`、`CocosUiImportWindow.cs`、`CocosUiNativeScale9Evidence.cs`、`CocosUiPrefabBuilder.cs`、`CocosUiSafeReimportPipeline.cs`、`CocosUiSafeVisualWarningResolver.cs`、`CocosUiScrollPagingBindingIndex.cs`、`CocosUiSpriteFrameRepairBuilder.cs`、`CocosUiSpriteResourceIndex.cs`、`CocosUiStretchPolicy.cs`

### 3.3 验收代码（55）

#### `Scripts/Tests/Editor/Acceptance`（26）

`CocosAniMigrationVerifier.cs`、`CocosAniPlaybackAcceptanceBuilder.cs`、`CocosAudioAcceptanceBuilder.cs`、`CocosCharacterCoverageAcceptanceBuilder.cs`、`CocosExpandedCharacterAcceptanceBuilder.cs`、`CocosMapMigrationVerifier.cs`、`CocosModelAniSourceVerifier.cs`、`CocosParticleAcceptanceBuilder.cs`、`CocosUiAcceptanceRunner.cs`、`CocosUiAuthoritativeMappingAcceptanceBuilder.cs`、`CocosUiCallerBindingAcceptanceBuilder.cs`、`CocosUiDynamicCompatibilityAcceptanceBuilder.cs`、`CocosUiFiniteDynamicPathAcceptanceBuilder.cs`、`CocosUiImportVerifier.cs`、`CocosUiInitializationOrderAcceptanceBuilder.cs`、`CocosUiInteractionAcceptanceBuilder.cs`、`CocosUnifiedPresentationAcceptanceBuilder.cs`、`ProjectXLuaFirstInterfaceAcceptanceBuilder.cs`、`ProjectXLuaFrontendBatchAcceptanceBuilder.cs`、`ProjectXLuaLiteralPropertyAcceptanceBuilder.cs`、`ProjectXLuaNodeInitAcceptanceBuilder.cs`、`ProjectXOriginalUiSourceGate.cs`、`ProjectXRole02InventoryAcceptance.cs`、`ProjectXStandaloneAcceptanceBotBuilder.cs`、`ProjectXStandaloneDataAcceptanceBuilder.cs`、`ProjectXStandalonePlayerAcceptanceBuilder.cs`

#### `Scripts/Tests/Runtime/Acceptance`（29）

`CocosAniPlaybackDemo.cs`、`CocosAudioAcceptanceDemo.cs`、`CocosCharacterCoverageAcceptanceDemo.cs`、`CocosExpandedCharacterAcceptanceDemo.cs`、`CocosMapMigrationPreviewProbe.cs`、`CocosMapMovementDemoDriver.cs`、`CocosParticleAcceptanceDemo.cs`、`CocosReferencedFxGalleryDemo.cs`、`CocosUiAniBindingDemo.cs`、`CocosUiCallerBindingAcceptance.cs`、`CocosUiDynamicCompatibilityAcceptance.cs`、`CocosUiFiniteDynamicPathAcceptance.cs`、`CocosUiFontMigrationDemo.cs`、`CocosUiFontNativeEvidenceDemo.cs`、`CocosUiInitializationOrderAcceptance.cs`、`CocosUiInteractionAcceptanceDemo.cs`、`CocosUiScrollPagingAcceptanceDemo.cs`、`CocosUiScrollPagingNodeMatrixAcceptance.cs`、`CocosUnifiedPresentationAcceptanceDemo.cs`、`ProjectXLuaFirstInterfaceAcceptance.cs`、`ProjectXLuaFrontendBatchAcceptance.cs`、`ProjectXLuaLiteralPropertyAcceptance.cs`、`ProjectXLuaNodeInitAcceptance.cs`、`ProjectXStandaloneAcceptanceBot.cs`、`ProjectXStandaloneAcceptanceBotAction.cs`、`ProjectXStandaloneAcceptanceBotBridge.cs`、`ProjectXStandaloneDataAcceptance.cs`、`ProjectXStandalonePlayerAcceptance.cs`、`ProjectXStandalonePlayerAcceptanceBridge.cs`

## 4. 实施批次

| 批次 | 数量 | 内容 | 每批硬门禁 |
|---|---:|---|---|
| G0 | 144 | 记录源路径、目标路径、脚本SHA、meta GUID及YAML引用数 | 清单144/144；缺失meta=0 |
| G1 | 25 | Infrastructure、Shared/Cocos、Shared/CocosUi、Shared/Presentation | Unity资产移动；GUID/SHA不变；编译0错误/0警告 |
| G2 | 12 | World | 同上；主世界与ModelAni回归 |
| G3 | 19 | Role、Bag、Synthesis、Core Presentation | 同上；角色窗口、Role02 10/10、主HUD回归 |
| G4 | 33 | Editor正式工具 | 同上；菜单路径与导入器可调用 |
| G5 | 55 | Editor/Runtime验收代码 | 同上；原验收入口全部可发现 |
| G6 | 144 | 全量收口 | 源目录C#=0；目标144；GUID/SHA 144/144；ModelAni、Role02及关键菜单模块级回归；Console 0/0 |

每批失败立即停止，保留已通过批次；通过原路径/目标路径清单和 Git rename 记录回滚，不删除或重建 `.meta`。

## 5. Unity移动规则

1. 移动前读取 Unity Editor 状态，确保非Play、非编译、无域重载。
2. 通过 Unity AssetDatabase/MCP资产移动完成，禁止复制后删除。
3. 目标目录由Unity创建并保留目录 `.meta`。
4. 每个脚本移动前后校验脚本SHA-256一致、meta GUID一致。
5. 每批等待编译完成，再检查 Console 错误与警告。
6. Prefab/Scene中的 `m_Script` GUID引用数量必须与G0一致。
7. 不借目录整改修改代码内容；发现依赖问题则冻结并另建代码调整备注。

目录纯移动不要求696截图全量UI回归。用户已明确要求“后续除非我告知，要不然不用跑696截图”；因此只有用户在当前任务明确授权时才可执行该重任务，Prefab/场景/UI生成逻辑变化本身也不能自动触发。本轮曾因旧G6表述误触发一次 `Run Automated Acceptance`，不得重复触发，也不把该重任务作为目录整改完成的必要条件。

## 6. 程序集后续阶段

目录移动完全通过后，再单独审计并逐步新增：`ProjectX.Core`、`ProjectX.Infrastructure`、`ProjectX.Features.Role`、`ProjectX.Editor`、`ProjectX.Tests`。该阶段必须先解决循环依赖、xLua生成代码可见性、编辑器反射、运行时验收代码的Player构建归属，不能与本轮纯移动混批。

## 7. 本地隔离项

以下现有内容不属于本次整改，必须原样保留且不纳入提交：

- `Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_UImainLayer.prefab`
- `Assets/Settings/UniversalRP.asset`
- `Assets/ProjectX/Migration/Scenes/ProjectXOriginalRoleGame.unity`及`.meta`
- `Generated/OriginalRoleUi/*.png`
- `game/kapai/Captures/**`

## 8. 待用户确认

用户已于2026-08-14回复“确认”，授权按本文v0.1进入G0正式基线和G1-G6纯路径移动；程序集仍须另行审计。

## 9. 实施结果

| 门禁 | 结果 |
|---|---|
| G0 | 144/144脚本、144/144 meta；聚合指纹 `CBCC98E36C7999FE33C3E73B5E1129514299836F83F57CF29184CAEE093D5037` |
| G1 | 25个 Infrastructure/Shared 脚本完成；编译0错误/0警告 |
| G2 | 12个 World 脚本完成；ModelAni源码等价 `16/16` |
| G3 | 19个 Role/Bag/Synthesis/Core脚本完成；Role02 `10/10 PASS` |
| G4 | 33个正式Editor工具完成；关键菜单3/3可发现 |
| G5 | 55个验收脚本完成；菜单路径在新目录正常注册 |
| G6 | `Migration/Runtime`与`Migration/Editor`脚本0，目标目录144；缺失meta=0；聚合指纹不变；Console 0错误/0警告 |

高风险序列化引用复核：`CocosNodeMetadata=238`、`CocosUiBinding=236`、`CocosUiScrollProxy=121`、`CocosUiCompatibilityRuntime=24`、`ProjectXLuaRuntime=16`，均与G0一致。空的旧 `Migration/Runtime`、`Migration/Editor` 目录及其meta已通过Unity资产接口删除；`Migration/Data`、`Evidence`、`Scenes`继续保留。

首次尝试用逐资产批处理移动脚本时，Unity在第一个脚本后触发域重载，批处理返回失败；实际只移动了 `CocosAniData.cs`。其SHA/GUID校验通过后，后续改为 `AssetDatabase.StartAssetEditing/StopAssetEditing` 单事务移动，每个审计批次只编译一次，无重复或遗漏。

误触发的696截图任务最终自行结束，报告为232个Prefab、696张截图、6个既有视觉差异、0警告。6项全部位于本轮未修改的 `csd_RoleLayer.prefab` 与本地隔离的 `csd_UImainLayer.prefab`，不是目录移动或脚本丢失；该报告不作为本模块门禁。随后重新执行ModelAni与Role02模块回归，Console恢复为0错误/0警告。
