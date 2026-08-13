# Cocos ModelAni 到 Unity 的源码一致性规则

本文件把 Cocos C++ 作为行为真值。Unity 不直接加载 Cocos2d-x C++ DLL，而是在托管层复刻数据格式与组合规则，并用自动门禁逐项验证。

| 原 Cocos 规则 | 原源码 | Unity 实现 | 自动验证 |
|---|---|---|---|
| 八方向枚举：右下、下、左下、左、左上、上、右上、右 | `ModelAni..cpp` 的 `HeroMoveState`、`UpdateFace` | `CocosModelFace`、`FaceActionIndex()` | 16 组合方向矩阵 |
| 左下、左、左上水平翻转 | `ModelAni::UpdateFace` | `FaceFlipped()` | Body/Wing/Ride flip 断言 |
| Body 与 Wing 原点均为 `(0,0)` | `GetEffectDataByInf()` 的 `Data->Offset = Vec2(0,0)` | `ApplyFaceAndOrder()` | 每个方向检查 RectTransform 原点 |
| Body Z=1；Wing Z 随方向为 `0,0,0,2,2,2,2,2` | `LoadBody*`、`LoadWings*`、`ChangeZorderByIndex` | `BodyZOrder`、`WingZOrders` | 16 组合 ZOrder 矩阵 |
| 坐骑节点位置 `(0,0)`，独立 ImodAnim | `LoadHorseStandAni()`、`LoadHorseRunAni()` | `RideLayer` | 原点、激活状态、独立时钟断言 |
| 无坐骑待机使用 `hero/*_fd`，跑动使用 `hero/*_pb` | `LoadHeroBodyStand()`、`LoadHeroBodyRun()` | `ConfigureBody()` | 精确 ANI/PNG 路径断言 |
| 坐骑跑待机共用由 `mount_client.dat:isSameState` 决定 | `IsUseStandAni()`、`GetRidePbAffix()` | `CocosMountData.SharesStandAndRun` | mount id=1 资源路径断言 |
| Wing ANI 随职业/坐骑变化，PNG 使用 `Wings/W_*` | `GetEffectDataByInf(HE_WING)` | `ConfigureWing()` | 精确 ANI/PNG 路径断言 |
| ANI 模块裁剪坐标为左上原点，Unity V 轴换算 | `ImodAnim::initAnimWithName*` | `CocosAniPlayer.RenderCurrentFrame()` | 独立 ANI 完整解析与现有裁剪报告 |
| `_durTime` 等于整个 ANI 最后读取的 duration；值 1 兼容为 5；乘 `1/30` 秒 | `ImodAnim.cpp` 568-590 | `CocosAniData.SourceTickDuration` | 独立读取最后 duration 字节并比对 |
| Weapon 默认 Z=1、原点 `(0,0)`，跟随八方向动作和翻转 | `LoadWeaponStandEffect()`、`LoadWeaponRunEffect()` | `WeaponLayer`、`ConfigureWeapon()` | 16 组合动作/翻转/原点/ZOrder 断言 |
| Weapon 路径由职业、特效 ID、坐骑 ANI/PNG 名和 `fd/pb/zd` 组成 | `GetEffectDataByInf(HE_WEAPON)` | `ConfigureWeapon()` | 无坐骑待机/跑动及乘骑路径断言 |
| Body、Weapon、Wing 追加到同一 ImodAnim，共用最后追加 ANI 的时钟 | `LoadStandAni()`、`LoadRunAni()`、`initAnimWithNamesSync()` | `bodyWingElapsed`，优先 Wing、其次 Weapon 作为时钟 | 4 tick 同步前进断言 |
| Ride 和神器是独立 ImodAnim | `m_pRide*Anis`、`m_pShenQiAni` | `rideElapsed`、`artifactElapsed` | 按各自 duration 计算帧数 |
| 地图阻挡文件前 4 字节为宽高 Word，之后按行逐位读取；bit=1 不可走 | `GameMapLayer::LoadMapData()` 471-530 | `CocosMapCollisionGrid` | map1 `93×50`、可走 `2819`、阻挡 `1831` |
| 地图切片数量按 1024 向上取整，文件按总数到 1 逆序加载并从右向左排列 | `GameDataMgr::GetMapSliceMaxCount()`、`MapNode::LoadOneMapSp()` | `CocosMainWorldBuilder.BuildMapSlices()` | map1 切片位置 `6/6` |
| 主角显示坐标将协议 Y 转为 `mapHeight-posY` | `MapObjNode::InitRole()`、`HeroNode::SetServerPos()` | `CocosMapCollisionGrid.CocosToVisual()` | 请求/有效出生点与可走性断言 |
| 换装更新 Weapon/LightEffect/Horse/Wing/ShenQi 后调用 `HeroDataChanged()` | `HeroNode::ChangeModel()` 258-269 | `CocosCharacterProfileProvider.ApplyAppearance()`、`CocosMainWorldController.ApplyProfile()` | 五层动态刷新 `2/2` 且位置不重置 |

## 当前范围

- 已实现：主角 Body、Weapon、Ride、Wing、神器五层组合，八方向、翻转、ZOrder、资源选择、ANI 裁剪和源码时钟。
- 已接入真实单机主角数据与地图角色节点：职业、武器特效、坐骑、翅膀、神器均由只读存档/装备数据解析，运行时可连续切换待机/跑动和八方向。
- 当前 `mount_client.dat` 20 条配置全部共享站立/跑动资源；真实数据验证 `zd`，并以 `ResolveStateSuffix(running, isSameState)` 对 `false → pb` 分支做无伪造配置的语义门禁。
- 地图移动方向按 `Astar.cpp::CalcMoveDirection()`：坐标除以 32 后整型截断，差值钳制到 `-1/0/1`；同格时回退为原始坐标差符号。
- 地图移动状态按 `HeroNode::ChangeMoveAnimate()`：静止↔移动才切换待机/跑动，移动中换向只更新 Face；Unity 实现在 `CocosMapCharacterMotor`。
- 正式地图 1 已接入真实 6 张 JPG 切片与 `.map` 阻挡网格；运行时只读 Unity 自有 Profile/地图副本，不依赖正在变化的 `steam_game` 路径。
- 人工布局档案已取消。预览器只读，不再保存会覆盖源码规则的位置配置。

## 验收入口

Unity 菜单：`ProjectX/Cocos ANI/Verify ModelAni Source Equivalence`

报告：`Generated/CocosAni/Composite/modelani_source_equivalence_report.json`
