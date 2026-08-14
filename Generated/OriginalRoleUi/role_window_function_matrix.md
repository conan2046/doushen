# RoleWindow 功能点矩阵

基线：2026-08-13；只读来源为 `client/ProjectX`、`server/config/xml/Function_Level.xml` 与 Unity 已导入 Cocos Prefab。`steam_game` 未读取、未启动、未修改。

## 1. 入口、窗口链路与层级

| 功能点 | 原源码/资源证据 | 数据/服务依赖 | 当前 Unity 状态（梳理时） | 缺口与处理 | 优先级 |
|---|---|---|---|---|---|
| 主界面 Head 入口 | `MainUI.lua:2052-2079`：`Head` 点击发送 `InitUI("Role.RoleMainUI", FirstClassLayer, 1)`；`csd_UImainLayer.prefab :: Layer/Main_UI/Head` | 无业务数据；Unity EventSystem/Button | Head 绑定动态窗口入口；主场景与主界面 Prefab 均不常驻 RoleWindow，点击后实例化 `ProjectXRoleWindow.prefab` | 必须以真实 pointer click 验收，不能直接调 `OpenRole` 冒充 | P0 已接 |
| 默认打开人物页 | `RoleMainUI.lua:63-65`：SelectTab(openTab)，Head 传 `openTab=1` | 页签开放条件 | `Open()` 固定 SelectTab(1) | 保留 | P0 |
| 关闭 | `RoleMainUI.lua:38-43` 把关闭回调交给 FirstClassBg；`FirstClassBg.lua` + `OneLevelLayer.csb/CloseBtn` | 无 | 已绑定 `CloseBtn`，关闭后恢复 HUD | 需验收窗口、页面和选中态一致恢复 | P0 |
| 重复点击 | Head 在 HUD 内；打开后 HUD 被 FirstClass 层替代，用户无法再次点击 Head | 无 | HUD 打开 Role 时隐藏 | 验收单实例、无重复窗口/监听 | P0 |
| 窗口互斥 | 原 `FirstClassLayer` 是一级界面；Role 与其他一级界面不并存 | UI 栈 | RoleWindow 动态创建；关闭即销毁并恢复 HUD；打开神将伙伴装备页也会销毁 RoleWindow | 验收关闭后活动窗口数0、重复打开仅1实例 | P0 已接 |
| 遮罩与层级 | `OneLevelLayer.csb` 的 `Layer/Panel_12/BlackBg/Bg`；Unity Canvas sortingOrder=100 | GraphicRaycaster | 已使用原 Prefab，根 Canvas=100 | 不新画遮罩；验收点击 UI 不触发地图寻路 | P0 |
| 点击穿透 | 原交互节点经 `MarkIntaractCObj`；Unity `CocosMapClickToMove` 已按 EventSystem raycast 拦截非地图 UI | EventSystem | 主 HUD 已修复；Role 尚未专项验收 | Head、Tab、Close 均断言 world-click=false | P0 |

## 2. 一级页签

| 页签 | 真实子 UI / Prefab | 开放证据 | 数据/协议依赖 | 当前 Unity 状态（梳理时） | 缺口/冻结原因 | 优先级 |
|---|---|---|---|---|---|---|
| 人物 | `RoleAttrUI.lua` → `RoleLayer.csb` → `csd_RoleLayer.prefab` | `EMID_HERO=110`；Function_Level `1-1`, default=1 | 角色档案、属性、装备、Buff/帮派 | 已显示，但 80 级/ID=1/战力1149576/HP41725 为旧占位 | 改用 Unity-owned 单机档案；未知 ID/当前 HP/帮派不得伪造 | P0，可立即 |
| 背包 | `RoleBagUI.lua` → `BagLayer.csb` → `csd_BagLayer.prefab` | `EMID_BEIBAO=111`；`1-1`, default=1 | 主角装备、普通道具包、整理/使用/解锁协议 | 正式主背包已并入 `RoleCharacterPage`：与人物页共用唯一 `RoleEquip`、模型和货币栏，仅切换右侧 `RoleAttribute/RoleBag`；已接 8 槽、200 逻辑格、17 类各一个真实样本与整理；Prefab 仅保留 1 个 `BagIcon1` 模板，运行时按可视区+一屏缓冲建立并复用对象池 | 使用效果、丢弃、开格继续冻结；不得与合成/炼化/分解页面内同名材料 `RoleBag` 混为同一节点 | P0 已接；P1 余项 |
| 合成 | `RoleSynthesisUI.lua` → `PropSynthesis.csb` → `csd_PropSynthesis.prefab` | `EMID_HECHENG=112`；`1-1`, default=1 | `PackageList`、`IsCompoundItem`、`QuerySynthesisItem(op=4/5)` | 源 Prefab 的左侧 `Synthesis` 已提升到公共 `Panel_12`；右侧复用唯一主 `RoleBag`，切页不换实例 | 配方/材料过滤/合成服务未建立，操作冻结；后续只改变公共背包的数据过滤，不创建第二个背包节点 | P1 |
| 炼化 | `RoleResolve.lua` → `FenjieLayer.csb` → `csd_FenjieLayer.prefab` | `RoleMainUI.lua:87` 同样检查 `EMID_HECHENG(112)`；`1-1` | 可分解普通物品、未上阵神将伙伴、预览与 `QueryResolveItem/Pet` | 源 Prefab 的左侧 `Fenjie` 已提升到公共 `Panel_12`；右侧仍为同一个主 `RoleBag` | 普通物品/未上阵神将的筛选与奖励合同缺失，操作冻结 | P1 |
| 分解 | `RoleMainUI:TabClicked(5)` → `Utils:CheckModelNotOpened(EMID_SJEQUIP)`；`Utils.lua` 对等级限制调用 `ShowScrollTips(string.format(RSI_PREVIEW_MSG2, level))`；原文案 `%d级开启此功能`；`Fenjie2Layer.csb` | Function_Level `155: 1-55`；神将装备列表、筛选与分解请求 | 10级点击保持炼化页，并用原 `ui_common_tipbg`/原字体/原黄色文字显示“55级开启此功能”2秒；55级实测切到 `PetEquipResolve+同一RoleBag` | M3 仅有穿/脱合同，无分解奖励合同，业务冻结 | P0 门槛与反馈已接；P2 业务 |
| 页签选中态 | `FirstClassBg.lua` AddTabBtn/SelectTab；`RoleMainUI.lua:70-109` | 当前页索引 | ChooseBg + interactable | 选中态已有；锁定回退缺失 | 实现锁定回退并验收标题、ChooseBg、active page 唯一 | P0 |
| 页签红点 | `OneLevelLayer.csb :: Button1/Prompt`；RoleMainUI 未直接赋值 | 红点事件/状态服务 | 模板节点存在 | 无 RoleWindow 页签红点数据证据，保持隐藏 | P2，等待明确红点生产者 |

## 3. 人物页可见功能

| 功能点 | 源证据 | 数据来源 | 当前 Unity 状态（梳理时） | 缺口/处理 | 优先级 |
|---|---|---|---|---|---|
| 角色模型 | `RoleAttrUI:ShowRoleModel`；`RoleLayer/RoleNode` | 当前场景 `CocosMainCharacterController.Character`：`professional/weaponEffectId/mountId/wingId/artifactId` | `csd_RoleCharacterPage/RoleNode` 是空挂点；独立 `ProjectXRoleModelRuntime.prefab` 仅有播放器、数据字段全0且无 ANI 子层。RoleWindow 打开后读取地图当前主角数据实例化并加载，关闭随窗口销毁 | 当前运行实测模型数据 `1,3,3,1,1` 与地图主角完全一致、加载5层；不保存默认角色实例 | P0 已接 |
| RoleWindow 公共 Panel | 用户制作的 `csd_RoleCharacterPage.prefab`；各源 Prefab 左右区仍可由 `CocosNodeMetadata.path` 追溯 | 主角档案 + `main-character-inventory.v1`；功能页业务合同 | `ProjectXRoleWindow.prefab` 嵌套唯一 `csd_RoleCharacterPage`；其 `Panel_12` 下唯一 `RoleEquip/RoleAttribute/RoleBag/SharedCurrencyBar/Synthesis/RoleResolve/PetEquipResolve`。窗口本身仅在 Head/Bag 入口点击后动态挂载 | 主场景不常驻窗口；业务数据缺失只冻结数据/动作，不恢复重复层级 | P0 已接 |
| 名称/职业/等级/战力 | `ShowRoleName/Zhiye/Lv/Power` | 单机角色快照 + Main HUD 档案 | 名称正确；职业未绑定；等级/战力为旧占位 | 绑定 `Player/镇国/10/10006`，来源 SHA 固定 | P0 |
| 角色 ID | `ShowRoleId` 读取 `MyHeroInfo.id` | 登录选择角色协议 | 硬编码 1，属于伪数据 | 显示缺省占位并在报告标记 `role_id_known=false`；恢复需本地身份服务 | P0 修正；P2 恢复 |
| 帮派 | `ShowRoleFaction` | Faction.Info | 未绑定 | 单机无帮派服务；按“无”空态显示，不开放帮派跳转 | P1 |
| HP | `ShowRoleHp` 需要 current hp + maxHp | 快照仅有 maxHp=38325 | 硬编码 41725/41725 | 当前 HP 未知，不伪造；显示 `-/38325`，进度 0，并报告冻结 | P0 修正 |
| EXP | `ShowRoleExp` 需要 exp + 等级经验表 | HUD 有 exp=0，但 nextLevelExperience=0 | 硬编码 0/1932800 | 显示 `0/-`，进度0；恢复需已发布等级经验表 | P0 修正 |
| 基础属性页 | `RoleAttrUI:359-410`：攻/物防/法防/生命/速度/命中/闪避/暴击/抗暴 | 已发布角色快照 attr | 未绑定 | 绑定 9 项真实快照值；基本/高级切换用真实 Button | P0 |
| 高级属性页 | `RoleAttrUI:412-470` 15 项百分比 | 快照含对应原始基点字段 | 未绑定 | 按 `LRoleDataMgr.lua:864+` 的 `/100` 规则显示 | P1 |
| 主角装备槽 | `LRoleData.MAX_EQUIP_NUM=8`；`RoleAttrUI/RoleBagUI` 的 EquipBtnTouched → `ShowItemInfo(itemType="Equip")`；`ItemInfoUI:AddEquipedBtns` → `QueryPutOffEquip(pos-1)` | 独立主角装备合同 `projectx.standalone.main-character-inventory.v1`；快照 `equip[1..8]` | 人物页与背包页同步显示 8/8；点人物页正式槽打开原 `ItemInfoLayer`，显示表名/品质色/职业要求/描述，按钮“卸下”并更新两页 | Prefab 多出的 9/10 不作为业务槽；强化、淬炼、洗炼等完整动态属性需对应状态合同后补 | P0 已接主链；P1 详情扩展 |
| 改名 | `btn_gaiming` → `GaiMingUI` | 改名协议/消耗 | 节点可见但无功能 | 禁用交互；恢复需本地名称唯一性/消耗规则 | P2 冻结 |
| 称号 | OtherBtns/Button1 → RoleTitleUI | titleIds/称号配置/穿戴保存 | 节点存在 | 当前快照仅有 titleIds，无正式称号服务与 UI 纵切 | P2 冻结 |
| 属性说明 | AttributeBtn → MsgBox | 纯文案 GUITips | 节点存在 | 可后续直接接原文案弹窗 | P2，可实现但不阻断主链 |
| 装备说明 | OtherBtns/Button4 → MsgBox | 纯文案 GUITips | 节点存在 | 可后续直接接原文案弹窗 | P2 |
| 世界等级/Buff | Button6，只有满足 Buffer limit 时显示并请求 QueryWorldLevel | Buff 状态与协议 | 无状态源 | 运行时隐藏；恢复需本地 Buff/世界等级服务 | P2 冻结 |
| OtherBtns 2/3/5 | CSD 有节点；RoleAttrUI 无点击绑定 | 无已证业务行为 | 节点存在 | 不猜功能、不接事件 | P3 冻结 |

## 4. 背包页、主角装备与神将伙伴边界

| 功能点 | 源证据 | 依赖 | 当前 Unity/缺口 | 决策 |
|---|---|---|---|---|
| 普通道具格/锁格 | `LRoleDataMgr.lua:8`：`PACK_MAX=200`；`RoleBagUI:654-745`：`GetPacSize()` 区分已解锁与 `CloseIcon` 锁格，首个锁格附 `nextOpenPackageTime` 进度；5 格/Row | `main_character_inventory` 的 `bagCapacity/unlockedBagCapacity/nextOpenPackageTime` | 200 逻辑格；Prefab 的 `MainCharacterBagRows_Runtime` 直接子级仅 1 个 `BagIcon1`；运行时池=可视格+一屏缓冲，滚动重绑逻辑位置。已验收“有道具/已解锁空格/未解锁”三态；冻结快照 `packageOpenNum=200`，默认无锁格 | 开格购买/计时推进仍冻结；恢复需本地开格命令与时间服务。物品 2506 缺原图继续保持空图标，不造替代资源 |
| 整理 | `QuerySortPackage()` → 协议 15 op=6；LocalServer 压紧非空格并持久化 | 主角普通背包状态 | 正式 ArrangeBtn 经 EventSystem 调用本地等价服务，revision+1、格位连续、验收后状态字节级恢复 | 已实现 |
| 丢弃 | 源按钮存在，原逻辑未完成/未绑定有效删除流程 | 道具可丢弃规则 | 缺失 | 冻结 |
| 道具点击/使用/详情 | `RoleBagUI:BagGridTouched` → `ShowItemInfo(itemType="Bag")`；`ItemInfoUI:InitItemBtns` 按装备/可用/合成/出售/分解/丢弃/来源分支 | `item_template.dat` 已按原二进制布局解码当前 25 个物品定义（背包17+已穿戴8）；具体使用效果与数量输入规则未建立 | 17 个代表物逐格 EventSystem 点击均读取正确 itemId；显示原名称/品质色/职业要求/描述/来源；按原 Lua 保持 typeLabel 空，非装备不伪造动作 | 使用/出售/丢弃/合成/分解/来源跳转继续冻结，恢复需各自规则和本地服务 |
| 主角装备槽 | `MyHeroInfo.EquipList[1..8]`；`ItemInfoUI` 的穿戴/卸下按钮；协议 17 op=1/0 | 独立主角装备服务；8 槽与 200 格普通背包同一状态 | 正式 `ItemInfoLayer` 已接；背包装备穿戴同部位交换，已装备卸下到首个空格，两页即时刷新并原子保存 | 原 `ItemInfoUI` 已注释使用等级显示；当前只显示源码仍保留的职业要求，不自创等级拦截。完整动态装备属性待状态合同 |
| 神将伙伴定义 | `PetMainUI/PetFormationSubUI/PetEquipSubUI`；`fightPos` 为上阵位置 | 神将是可上阵并与主角共同战斗的宠物伙伴 | 已修正术语，不再把主角装备称作神将装备 | 阵容与并肩战斗属于神将纵切，不混入 RoleBag |
| M3 神将装备关系 | M3 服务合同 `projectx.standalone.pet-equipment.v1`，原 Lua `PetEquipSubUI` | 神将伙伴、60 模板、穿/脱持久化 | 属于伙伴装备，不是主角装备或普通 RoleBag | 只在来源证明的神将装备入口复用 |
| 5 种货币加号 | `RoleBagUI:AddBtnTouched` 跳钱树/充值/塔/竞技 | 多活动/商业化服务 | `SharedCurrencyBar` 位于公共 `Panel_12`，五页保持同一实例并显示权威单机数值 | 加号跳转冻结；切页不复制货币栏 |

## 5. 验收门禁

- Source Gate：MainUI、FirstClassBg、RoleMainUI、5 个子 Lua、7 个对应原 Cocos Prefab/CSB、Function_Level 均固定 SHA。
- 真实 EventSystem：Head 打开；Tab 1–4切换；10 级点 Tab5 被拒绝且选中态不变；Close 返回 HUD。
- 窗口：任一时刻仅 MainHUD / RoleWindow / PetEquipmentWindow 之一打开；重复调用不产生副本。
- 点击穿透：Head、Tab、Close 的屏幕点 UI raycast blocked=true，地图寻路目标/路径不变；地图空白点仍可寻路。
- Console：`0 error / 0 warning`。
- 公共层：所有左页与唯一右侧 `RoleBag` 均直属同一个 `Panel_12`；人物=`RoleEquip+RoleAttribute`，背包=`RoleEquip+RoleBag`，合成=`Synthesis+RoleBag`，炼化=`Fenjie+RoleBag`；右侧 `RoleBag` instance id 始终不变，旧功能页根节点为 `0`，全部点击后地图目标/路径不变。
- 主角装备/背包：`equip=8`、`bag=17`、17 个 AppDef 类别各一个真实 `item_template` 样本、图标 `17/17`；逻辑容量 `200`，Prefab 模板 `1`，运行池 `50`。
- 整理：正式 ArrangeBtn 的原子保存链路保留；本轮 17 类详情验收不改变存档状态。
- ItemInfo：真实 `PointerEventData(EventSystem.current)` 总点击 `53`；背包详情 `17/17`、RoleEquip 详情 `8/8`、详情关闭 `25/25`，地图状态不变。穿戴交换/卸下链路此前已通过，本轮非写入展示验收未重复修改状态。
- 脚本职责：窗口编排、背包虚拟化、RoleEquip、ItemInfo、角色模型分别由独立控制器承担；存档底层经 `IProjectXSaveStore` 隔离，当前为明文 JSON，Easy Save 3 等用户后续安装后再接适配器。
- 报告：`Generated/OriginalRoleUi/role_window_acceptance_report.json`，不写截图路径、不纳入截图。
