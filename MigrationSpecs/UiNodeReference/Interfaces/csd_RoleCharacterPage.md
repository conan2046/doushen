# csd_RoleCharacterPage 节点调整文档

> 自动生成的当前 Prefab 结构快照。用于人工细化定位，不代表业务行为已验证。

## 基本信息

- Unity Prefab：`Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleCharacterPage.prefab`
- Cocos 来源：`无对应 Cocos dump（Unity 专用界面）`
- Prefab GUID：`4386fb81455da2444b874e2ba5caa523`
- 节点数：**264**

## 调整注意

- 优先改目标节点，不重排无关子节点；动态生成、滚动和业务数据节点在行为未证明前保持冻结。
- 修改图片时同时检查 `Image Type`、九宫格 Border、颜色和 Raycast Target。
- 修改文字时同时检查字体、字号、对齐、行距、溢出和本地化长度。
- 修改交互区时检查 Button/Toggle/ScrollRect 与 EventSystem，避免透明节点拦截点击。
- 此目录可能被 Cocos UI 重新导入覆盖；人工细化前建议保留独立提交。

## 节点快速索引

| # | 完整路径 | 激活 | 组件 |
|---:|---|:---:|---|
| 1 | `csd_RoleCharacterPage` | 是 | CocosNodeMetadata, CocosUiBinding |
| 2 | `csd_RoleCharacterPage/Panel_12` | 是 | CocosNodeMetadata |
| 3 | `csd_RoleCharacterPage/Panel_12/Bg` | 是 | CocosNodeMetadata |
| 4 | `csd_RoleCharacterPage/Panel_12/Bg/bg1_4` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 5 | `csd_RoleCharacterPage/Panel_12/Line1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 6 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 7 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 8 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Base1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 9 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Base2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 10 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Base2/Image` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 11 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 12 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 13 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_3` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 14 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_4` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 15 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_1` | 是 | CocosNodeMetadata |
| 16 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_2` | 是 | CocosNodeMetadata |
| 17 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_3` | 是 | CocosNodeMetadata |
| 18 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_4` | 是 | CocosNodeMetadata |
| 19 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_5` | 是 | CocosNodeMetadata |
| 20 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_6` | 是 | CocosNodeMetadata |
| 21 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Btn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 22 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Btn/Text` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 23 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Button_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 24 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 25 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg/Icon` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 26 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg/Text_135` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 27 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg/Value` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 28 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 29 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/Image_Bg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 30 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List` | 是 | CocosNodeMetadata, CanvasRenderer, Image, RectMask2D, ScrollRect, CocosUiScrollProxy |
| 31 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List/IconBg_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 32 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List/__CocosScrollContentDriver` | 是 |  |
| 33 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 34 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title/TitleL` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 35 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title/TitleName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 36 | `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title/TitleR` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 37 | `csd_RoleCharacterPage/Panel_12/RoleAttribute` | 否 | CocosNodeMetadata |
| 38 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1` | 是 | CocosNodeMetadata |
| 39 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/Career` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 40 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/CareerName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 41 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/GuildName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 42 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/IDNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 43 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/LevelBtn` | 否 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 44 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleCareer` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 45 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 46 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBar` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 47 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 48 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 49 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleGuild` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 50 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleID` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 51 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLevel` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 52 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLevelNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 53 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 54 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBar` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 55 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 56 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 57 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2` | 是 | CocosNodeMetadata |
| 58 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 59 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute1` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 60 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute1/AttributeNum1` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 61 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute10` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 62 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute10/AttributeNum10` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 63 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute11` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 64 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute11/AttributeNum11` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 65 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute12` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 66 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute12/AttributeNum12` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 67 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute13` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 68 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute13/AttributeNum13` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 69 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute14` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 70 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute14/AttributeNum14` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 71 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute15` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 72 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute15/AttributeNum15` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 73 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute16` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 74 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute16/AttributeNum16` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 75 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute2` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 76 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute2/AttributeNum2` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 77 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute3` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 78 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute3/AttributeNum3` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 79 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute4` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 80 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute4/AttributeNum4` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 81 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute5` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 82 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute5/AttributeNum5` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 83 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute6` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 84 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute6/AttributeNum6` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 85 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute7` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 86 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute7/AttributeNum7` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 87 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute8` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 88 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute8/AttributeNum8` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 89 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute9` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 90 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute9/AttributeNum9` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 91 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button, ProjectXStandaloneAcceptanceBotAction |
| 92 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn/BtnName1` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 93 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn/BtnName2` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 94 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AttributeBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 95 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 96 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute1` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 97 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute1/AttributeNum1` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 98 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute2` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 99 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute2/AttributeNum2` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 100 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute3` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 101 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute3/AttributeNum3` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 102 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute4` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 103 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute4/AttributeNum4` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 104 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute5` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 105 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute5/AttributeNum5` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 106 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute6` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 107 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute6/AttributeNum6` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 108 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute7` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 109 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute7/AttributeNum7` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 110 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute8` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 111 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute8/AttributeNum8` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 112 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute9` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 113 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute9/AttributeNum9` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 114 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button, ProjectXStandaloneAcceptanceBotAction |
| 115 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn/BtnName1` | 否 | CocosNodeMetadata, CanvasRenderer, Text |
| 116 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn/BtnName2` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 117 | `csd_RoleCharacterPage/Panel_12/RoleAttribute/Line2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 118 | `csd_RoleCharacterPage/Panel_12/RoleBag` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 119 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport` | 是 | CocosNodeMetadata, CanvasRenderer, Image, RectMask2D, ScrollRect |
| 120 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime` | 是 | GridLayoutGroup |
| 121 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button, ProjectXStandaloneAcceptanceBotAction |
| 122 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/CloseIcon` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 123 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/MainCharacterBagCount_Runtime` | 是 | CanvasRenderer, Text |
| 124 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/MainCharacterBagIcon_Runtime` | 是 | CanvasRenderer, Image |
| 125 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/MainCharacterBagQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 126 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/SelectIcon` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 127 | `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/UnlockIcon` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 128 | `csd_RoleCharacterPage/Panel_12/RoleBag/Bg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 129 | `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 130 | `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/ArrangeBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button, ProjectXStandaloneAcceptanceBotAction |
| 131 | `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/ArrangeBtn/BtnName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 132 | `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/DiscardBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 133 | `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/DiscardBtn/BtnName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 134 | `csd_RoleCharacterPage/Panel_12/RoleEquip` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 135 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button, ProjectXStandaloneAcceptanceBotAction |
| 136 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 137 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 138 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 139 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon10` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 140 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon10/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 141 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 142 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 143 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 144 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 145 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 146 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 147 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 148 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 149 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 150 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 151 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 152 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 153 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 154 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 155 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 156 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 157 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 158 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 159 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 160 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 161 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 162 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 163 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 164 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 165 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 166 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 167 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8/MainCharacterEquipmentIcon_Runtime` | 是 | CanvasRenderer, Image |
| 168 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8/MainCharacterQualityFrame_Runtime` | 是 | CanvasRenderer, Image |
| 169 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon9` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 170 | `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon9/IconBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 171 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 172 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 173 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button2` | 否 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 174 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button3` | 否 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 175 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button4` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 176 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button5` | 否 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 177 | `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button6` | 否 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 178 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 179 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 180 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleName` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 181 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleName/Name` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 182 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleNode` | 是 | CocosNodeMetadata |
| 183 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/btn_gaiming` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 184 | `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/btn_gaiming/Text` | 是 | CocosNodeMetadata, CanvasRenderer, Text, ContentSizeFitter |
| 185 | `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 186 | `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower/RolePower` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 187 | `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower/RolePowerBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 188 | `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 189 | `csd_RoleCharacterPage/Panel_12/RoleResolve` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 190 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 191 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Base1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 192 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Base2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 193 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Base2/Image` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 194 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 195 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 196 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_3` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 197 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_4` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 198 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_1` | 是 | CocosNodeMetadata |
| 199 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_2` | 是 | CocosNodeMetadata |
| 200 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_3` | 是 | CocosNodeMetadata |
| 201 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_4` | 是 | CocosNodeMetadata |
| 202 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_5` | 是 | CocosNodeMetadata |
| 203 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_6` | 是 | CocosNodeMetadata |
| 204 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Btn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 205 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Btn/Text` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 206 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Button_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 207 | `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 208 | `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg/Icon` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 209 | `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg/Text_135` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 210 | `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg/Value` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 211 | `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 212 | `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/Image_Bg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 213 | `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List` | 是 | CocosNodeMetadata, CanvasRenderer, Image, RectMask2D, ScrollRect, CocosUiScrollProxy |
| 214 | `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List/IconBg_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 215 | `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List/__CocosScrollContentDriver` | 是 |  |
| 216 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Title` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 217 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Title/TitleL` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 218 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Title/TitleName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 219 | `csd_RoleCharacterPage/Panel_12/RoleResolve/Title/TitleR` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 220 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 221 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 222 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/AddBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 223 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/GoldNumBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 224 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/GoldNumBg/Num` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 225 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 226 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/AddBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 227 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/GoldNumBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 228 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/GoldNumBg/Num` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 229 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 230 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/AddBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 231 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/GoldNumBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 232 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/GoldNumBg/Num` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 233 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 234 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/AddBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 235 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/GoldNumBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 236 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/GoldNumBg/Num` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 237 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 238 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/AddBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 239 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/GoldNumBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 240 | `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/GoldNumBg/Num` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 241 | `csd_RoleCharacterPage/Panel_12/Synthesis` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 242 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 243 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/EquipIconBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 244 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/EquipIconBg/DataEquip` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 245 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/EquipIconBg/EquipNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 246 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/NameBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 247 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/NameBg/EquipName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 248 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 249 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/EquipIconBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 250 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/EquipIconBg/DataEquip` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 251 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/EquipIconBg/EquipNum` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 252 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/NameBg` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 253 | `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/NameBg/EquipName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 254 | `csd_RoleCharacterPage/Panel_12/Synthesis/DescribeBase` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 255 | `csd_RoleCharacterPage/Panel_12/Synthesis/DescribeBase/DataText` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 256 | `csd_RoleCharacterPage/Panel_12/Synthesis/FromTo` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 257 | `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 258 | `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_1/SynthesisText` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 259 | `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_2` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 260 | `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_2/SynthesisText` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 261 | `csd_RoleCharacterPage/Panel_12/Synthesis/Title` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 262 | `csd_RoleCharacterPage/Panel_12/Synthesis/Title/TitleL` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 263 | `csd_RoleCharacterPage/Panel_12/Synthesis/Title/TitleName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 264 | `csd_RoleCharacterPage/Panel_12/Synthesis/Title/TitleR` | 是 | CocosNodeMetadata, CanvasRenderer, Image |

## 节点明细

### 1. `csd_RoleCharacterPage`

| 字段 | 当前值 |
|---|---|
| 名称 | `csd_RoleCharacterPage` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(1334, 750)` |
| Offset Min / Max | `(0, 0) / (1334, 750)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer"; Class Name="cc.Node"; Tag=156; Action Tag=0; Local Z Order=0 |
| `CocosUiBinding` | Source="csd/RoleLayer.csb"; Nodes=Generic |

**人工调整入口：** 布局改 `Rect Transform`。

### 2. `csd_RoleCharacterPage/Panel_12`

| 字段 | 当前值 |
|---|---|
| 名称 | `Panel_12` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(667, 375)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(667, 375) / (667, 375)` |
| Local Position | `(667, 375, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12"; Class Name="cc.Node"; Tag=1362; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 3. `csd_RoleCharacterPage/Panel_12/Bg`

| 字段 | 当前值 |
|---|---|
| 名称 | `Bg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(-536.901, -318.565)` |
| Size Delta | `(1060, 630)` |
| Offset Min / Max | `(-536.901, -318.565) / (523.1, 311.435)` |
| Local Position | `(-536.901, -318.565, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Bg"; Class Name="ccui.Layout"; Tag=608; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 4. `csd_RoleCharacterPage/Panel_12/Bg/bg1_4`

| 字段 | 当前值 |
|---|---|
| 名称 | `bg1_4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(8, 36)` |
| Size Delta | `(1009.968, 560.007)` |
| Offset Min / Max | `(8, 36) / (1017.968, 596.007)` |
| Local Position | `(8, 36, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Bg/bg1_4"; Class Name="ccui.ImageView"; Tag=613; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_loginPlist/ui_bg_huawen__c55db28696fb__b19_19_19_19.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 5. `csd_RoleCharacterPage/Panel_12/Line1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Line1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(15.606, -1.4)` |
| Size Delta | `(5, 423.601)` |
| Offset Min / Max | `(13.106, -213.201) / (18.106, 210.4)` |
| Local Position | `(15.606, -1.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Line1"; Class Name="ccui.ImageView"; Tag=128; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_loginPlist/ui_shuxian__414f822e5acc__b1_20_1_20.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 6. `csd_RoleCharacterPage/Panel_12/PetEquipResolve`

| 字段 | 当前值 |
|---|---|
| 名称 | `PetEquipResolve` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(-505, -285)` |
| Size Delta | `(510, 550)` |
| Offset Min / Max | `(-505, -285) / (5, 265)` |
| Local Position | `(-505, -285, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie"; Class Name="ccui.Layout"; Tag=1549; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 7. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg`

| 字段 | 当前值 |
|---|---|
| 名称 | `Bg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(255, 365.79)` |
| Size Delta | `(250, 250)` |
| Offset Min / Max | `(130, 240.79) / (380, 490.79)` |
| Local Position | `(255, 365.79, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg"; Class Name="ccui.ImageView"; Tag=1643; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_mainPlist/ui_shenjiang_shengxing_tuteng__6081fd60ac1c.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 8. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Base1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Base1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(250, 250)` |
| Offset Min / Max | `(0, 0) / (250, 250)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Base1"; Class Name="ccui.ImageView"; Tag=1554; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/res_UI_ui_juese_ui_juese_bg__1d9f179d3afc.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 9. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Base2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Base2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(174, 174)` |
| Offset Min / Max | `(38, 38) / (212, 212)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Base2"; Class Name="ccui.ImageView"; Tag=1644; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_fuliPlist/ui_fuli_baijin_jiangli_bg__b551ba7cf9ad.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 10. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Base2/Image`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(87, 87)` |
| Size Delta | `(100, 100)` |
| Offset Min / Max | `(37, 37) / (137, 137)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Base2/Image"; Class Name="ccui.ImageView"; Tag=1645; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_mainPlist/ui_shenjiang_shengxing_tuteng__6081fd60ac1c.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(0.302, 0.302, 0.302, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 11. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(392, 149)` |
| Size Delta | `(294, 126)` |
| Offset Min / Max | `(98, 149) / (392, 275)` |
| Local Position | `(267, 24, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_1"; Class Name="ccui.ImageView"; Tag=1567; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yunwen_00__0cea29631494.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 12. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(147, 26)` |
| Size Delta | `(294, 126)` |
| Offset Min / Max | `(-147, 26) / (147, 152)` |
| Local Position | `(22, -99, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_2"; Class Name="ccui.ImageView"; Tag=1646; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yunwen_00__0cea29631494.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 13. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(416, 22)` |
| Size Delta | `(152, 62)` |
| Offset Min / Max | `(264, 22) / (416, 84)` |
| Local Position | `(291, -103, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_3"; Class Name="ccui.ImageView"; Tag=1648; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yun_02__a8c6dc511fda.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 14. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Image_4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(-17, 197)` |
| Size Delta | `(134, 52)` |
| Offset Min / Max | `(-151, 197) / (-17, 249)` |
| Local Position | `(-142, 72, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_4"; Class Name="ccui.ImageView"; Tag=1649; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yun_01__ffddf5068efc.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 15. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(123.425, 120.652)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(123.425, 120.652) / (123.425, 120.652)` |
| Local Position | `(-1.575, -4.348, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_1"; Class Name="cc.ParticleSystemQuad"; Tag=1764; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 16. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_2"; Class Name="cc.ParticleSystemQuad"; Tag=1765; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 17. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_3"; Class Name="cc.ParticleSystemQuad"; Tag=1766; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 18. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `9` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_4"; Class Name="cc.ParticleSystemQuad"; Tag=1767; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 19. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_5`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `10` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_5"; Class Name="cc.ParticleSystemQuad"; Tag=1768; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 20. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Bg/Particle_6`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_6` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `11` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_6"; Class Name="cc.ParticleSystemQuad"; Tag=1769; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 21. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Btn`

| 字段 | 当前值 |
|---|---|
| 名称 | `Btn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(357, 85)` |
| Size Delta | `(164, 57)` |
| Offset Min / Max | `(275, 56.5) / (439, 113.5)` |
| Local Position | `(357, 85, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Btn"; Class Name="ccui.Button"; Tag=1563; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/btn_2__e675ad693e65__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/PetEquipResolve/Btn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 22. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Btn/Text`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(82, 28.5)` |
| Size Delta | `(120, 34)` |
| Offset Min / Max | `(22, 11.5) / (142, 45.5)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Btn/Text"; Class Name="ccui.Text"; Tag=1564; Action Tag=0; Local Z Order=0 |
| `Text` | Text="一键炼化"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=34; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 23. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Button_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(445, 510)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(420, 485) / (470, 535)` |
| Local Position | `(445, 510, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Button_1"; Class Name="ccui.Button"; Tag=6170; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_shenqi_tips__fff02c93fa80.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/PetEquipResolve/Button_1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 24. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `QiannengBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 85)` |
| Size Delta | `(150, 30)` |
| Offset Min / Max | `(90, 70) / (240, 100)` |
| Local Position | `(90, 85, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg"; Class Name="ccui.ImageView"; Tag=1758; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_bg_bangyuan__b3a369967af3__b9_9_9_9.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 25. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg/Icon`

| 字段 | 当前值 |
|---|---|
| 名称 | `Icon` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 15)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(-25, -10) / (25, 40)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg/Icon"; Class Name="ccui.ImageView"; Tag=1760; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_shenjiang_shenhun__b21cc36d4c55.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 26. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg/Text_135`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text_135` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(-21.589, 14.858)` |
| Size Delta | `(40, 21)` |
| Offset Min / Max | `(-61.589, 4.358) / (-21.589, 25.358)` |
| Local Position | `(-21.589, -0.142, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg/Text_135"; Class Name="ccui.Text"; Tag=1762; Action Tag=0; Local Z Order=0 |
| `Text` | Text="拥有"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 27. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/QiannengBg/Value`

| 字段 | 当前值 |
|---|---|
| 名称 | `Value` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(30, 15)` |
| Size Delta | `(85, 21)` |
| Offset Min / Max | `(30, 4.5) / (115, 25.5)` |
| Local Position | `(30, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg/Value"; Class Name="ccui.Text"; Tag=1759; Action Tag=0; Local Z Order=0 |
| `Text` | Text="12345678"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 28. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `RewardBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(255, 196)` |
| Size Delta | `(470, 150)` |
| Offset Min / Max | `(20, 121) / (490, 271)` |
| Local Position | `(255, 196, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg"; Class Name="ccui.ImageView"; Tag=1561; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_bg__64a1f700c5db__b9_9_9_9.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 29. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/Image_Bg`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_Bg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(235, 75)` |
| Size Delta | `(425, 169)` |
| Offset Min / Max | `(22.5, -9.5) / (447.5, 159.5)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg/Image_Bg"; Class Name="ccui.ImageView"; Tag=1763; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_duanzao_shan__b1991684e587.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0.298) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 30. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List`

| 字段 | 当前值 |
|---|---|
| 名称 | `List` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(10, 75)` |
| Size Delta | `(450, 88)` |
| Offset Min / Max | `(10, 31) / (460, 119)` |
| Local Position | `(-225, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg/List"; Class Name="ccui.ListView"; Tag=1654; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |
| `RectMask2D` | Rect 裁剪区域 |
| `ScrollRect` | Content=csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List/__CocosScrollContentDriver; Viewport=csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List; Horizontal=True; Vertical=False; Inertia=True; Deceleration=0.135 |
| `CocosUiScrollProxy` | Scroll Rect=List; Content Driver=__CocosScrollContentDriver; Source Csb="csd/FenjieLayer.csb"; Source Node Path="Layer/Panel/Fenjie/RewardBg/List"; Source Class Name="ccui.ListView"; Source Direction=2; Source Viewport Size=(450, 88); Source Inner Size=(450, 300); Source Initial Position=(0, -212); Source Min Boundary=(0, -212); Source Max Boundary=(0, 0); Source Bounce Enabled=True; Source Inertia Enabled=True; Local Position Changed=Generic |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性；裁剪改 Mask/RectMask2D，确认子节点未越界。

### 31. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List/IconBg_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBg_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, -44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg/List/IconBg_1"; Class Name="ccui.Button"; Tag=1650; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_zuoqi_icon__8b9171c75fa7__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List/IconBg_1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 32. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/RewardBg/List/__CocosScrollContentDriver`

| 字段 | 当前值 |
|---|---|
| 名称 | `__CocosScrollContentDriver` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, -212)` |
| Size Delta | `(450, 300)` |
| Offset Min / Max | `(0, -212) / (450, 88)` |
| Local Position | `(0, -256, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|

**人工调整入口：** 布局改 `Rect Transform`。

### 33. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title`

| 字段 | 当前值 |
|---|---|
| 名称 | `Title` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(250, 510)` |
| Size Delta | `(328, 50)` |
| Offset Min / Max | `(86, 485) / (414, 535)` |
| Local Position | `(250, 510, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title"; Class Name="ccui.ImageView"; Tag=1550; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_title_bg__bd6d9b2869f6.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 34. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title/TitleL`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleL` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(40, 25)` |
| Size Delta | `(30, 46)` |
| Offset Min / Max | `(25, 2) / (55, 48)` |
| Local Position | `(-124, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title/TitleL"; Class Name="ccui.ImageView"; Tag=1552; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiantou__e2525606a57b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 35. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title/TitleName`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(160, 25)` |
| Size Delta | `(96, 26)` |
| Offset Min / Max | `(112, 12) / (208, 38)` |
| Local Position | `(-4, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title/TitleName"; Class Name="ccui.Text"; Tag=1551; Action Tag=0; Local Z Order=0 |
| `Text` | Text="分解炼化"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 36. `csd_RoleCharacterPage/Panel_12/PetEquipResolve/Title/TitleR`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleR` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(300, 25)` |
| Size Delta | `(30, 46)` |
| Offset Min / Max | `(285, 2) / (315, 48)` |
| Local Position | `(136, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title/TitleR"; Class Name="ccui.ImageView"; Tag=1553; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiantou__e2525606a57b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 37. `csd_RoleCharacterPage/Panel_12/RoleAttribute`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleAttribute` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(15, -255)` |
| Size Delta | `(460, 510)` |
| Offset Min / Max | `(15, -255) / (475, 255)` |
| Local Position | `(15, -255, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute"; Class Name="ccui.Layout"; Tag=196; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 38. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(8, 320)` |
| Size Delta | `(450, 200)` |
| Offset Min / Max | `(8, 320) / (458, 520)` |
| Local Position | `(8, 320, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1"; Class Name="ccui.Layout"; Tag=197; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 39. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/Career`

| 字段 | 当前值 |
|---|---|
| 名称 | `Career` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(90, 110)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(90, 110) / (150, 131)` |
| Local Position | `(90, 110, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1.106, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/Career"; Class Name="ccui.Text"; Tag=513; Action Tag=0; Local Z Order=0 |
| `Text` | Text="职业："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 40. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/CareerName`

| 字段 | 当前值 |
|---|---|
| 名称 | `CareerName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(150, 110)` |
| Size Delta | `(130, 22)` |
| Offset Min / Max | `(150, 110) / (280, 132)` |
| Local Position | `(150, 110, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/CareerName"; Class Name="ccui.Text"; Tag=514; Action Tag=0; Local Z Order=0 |
| `Text` | Text="镇国"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=22; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 41. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/GuildName`

| 字段 | 当前值 |
|---|---|
| 名称 | `GuildName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(345, 110)` |
| Size Delta | `(130, 22)` |
| Offset Min / Max | `(345, 110) / (475, 132)` |
| Local Position | `(345, 110, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/GuildName"; Class Name="ccui.Text"; Tag=203; Action Tag=0; Local Z Order=0 |
| `Text` | Text="无"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=22; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 42. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/IDNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `IDNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(130, 150)` |
| Size Delta | `(153.575, 20)` |
| Offset Min / Max | `(130, 150) / (283.575, 170)` |
| Local Position | `(130, 150, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/IDNum"; Class Name="ccui.Text"; Tag=205; Action Tag=0; Local Z Order=0 |
| `Text` | Text="-"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=20; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 43. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/LevelBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `LevelBtn` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `11` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(400, 150)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(400, 150) / (430, 180)` |
| Local Position | `(400, 150, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/LevelBtn"; Class Name="ccui.Button"; Tag=210; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_tishi__86f621a4c5c7.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/LevelBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 44. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleCareer`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleCareer` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(45, 140)` |
| Size Delta | `(60, 60)` |
| Offset Min / Max | `(15, 110) / (75, 170)` |
| Local Position | `(45, 140, 0)` |
| Local Rotation | `(0, 0, 315)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleCareer"; Class Name="ccui.ImageView"; Tag=144; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_loginPlist/ui_zhiye_xuanzhong__36d951caf2f0.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 45. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleEXP` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `10` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(25, 25)` |
| Size Delta | `(40, 21)` |
| Offset Min / Max | `(25, 25) / (65, 46)` |
| Local Position | `(25, 25, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1.106, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP"; Class Name="ccui.Text"; Tag=208; Action Tag=0; Local Z Order=0 |
| `Text` | Text="经验"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 46. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBar`

| 字段 | 当前值 |
|---|---|
| 名称 | `ExpBar` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(51, 4)` |
| Size Delta | `(358, 18)` |
| Offset Min / Max | `(51, 4) / (409, 22)` |
| Local Position | `(51, 4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBar"; Class Name="ccui.LoadingBar"; Tag=209; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_jingyan__cc542ba70789.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 47. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `ExpBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(50, 3)` |
| Size Delta | `(360, 20)` |
| Offset Min / Max | `(50, 3) / (410, 23)` |
| Local Position | `(50, 3, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBg"; Class Name="ccui.ImageView"; Tag=146; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_juese_xuetiao_di__4bddd908dee2__b5_5_5_5.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 48. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `ExpNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(50.313, 3.944)` |
| Size Delta | `(360, 17)` |
| Offset Min / Max | `(50.313, 3.944) / (410.313, 20.944)` |
| Local Position | `(50.313, 3.944, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpNum"; Class Name="ccui.Text"; Tag=151; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0/-"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=17; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 49. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleGuild`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleGuild` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(285, 110)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(285, 110) / (345, 131)` |
| Local Position | `(285, 110, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1.106, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleGuild"; Class Name="ccui.Text"; Tag=202; Action Tag=0; Local Z Order=0 |
| `Text` | Text="帮派："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 50. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleID`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleID` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(90, 150)` |
| Size Delta | `(41, 21)` |
| Offset Min / Max | `(90, 150) / (131, 171)` |
| Local Position | `(90, 150, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1.106, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleID"; Class Name="ccui.Text"; Tag=204; Action Tag=0; Local Z Order=0 |
| `Text` | Text="ID："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 51. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLevel`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleLevel` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(285, 150)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(285, 150) / (345, 171)` |
| Local Position | `(285, 150, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1.106, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleLevel"; Class Name="ccui.Text"; Tag=198; Action Tag=0; Local Z Order=0 |
| `Text` | Text="等级："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 52. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLevelNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleLevelNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(341.999, 150)` |
| Size Delta | `(32, 21)` |
| Offset Min / Max | `(341.999, 150) / (373.999, 171)` |
| Local Position | `(341.999, 150, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleLevelNum"; Class Name="ccui.Text"; Tag=199; Action Tag=0; Local Z Order=0 |
| `Text` | Text="10"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 53. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleLife` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `9` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(25, 60)` |
| Size Delta | `(40, 21)` |
| Offset Min / Max | `(25, 60) / (65, 81)` |
| Local Position | `(25, 60, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1.106, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleLife"; Class Name="ccui.Text"; Tag=206; Action Tag=0; Local Z Order=0 |
| `Text` | Text="生命"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 54. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBar`

| 字段 | 当前值 |
|---|---|
| 名称 | `LifeBar` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(51, 4)` |
| Size Delta | `(358, 18)` |
| Offset Min / Max | `(51, 4) / (409, 22)` |
| Local Position | `(51, 4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBar"; Class Name="ccui.LoadingBar"; Tag=207; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_xuetiao__19c307ac09bb.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0.988) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 55. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `LifeBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(50, 3)` |
| Size Delta | `(360, 20)` |
| Offset Min / Max | `(50, 3) / (410, 23)` |
| Local Position | `(50, 3, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBg"; Class Name="ccui.ImageView"; Tag=145; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_juese_xuetiao_di__4bddd908dee2__b5_5_5_5.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 56. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `LifeNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(50.313, 4.407)` |
| Size Delta | `(360, 17)` |
| Offset Min / Max | `(50.313, 4.407) / (410.313, 21.407)` |
| Local Position | `(50.313, 4.407, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeNum"; Class Name="ccui.Text"; Tag=149; Action Tag=0; Local Z Order=0 |
| `Text` | Text="-/38325"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=17; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 57. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(8, 0)` |
| Size Delta | `(450, 300)` |
| Offset Min / Max | `(8, 0) / (458, 300)` |
| Local Position | `(8, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2"; Class Name="ccui.Layout"; Tag=211; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 58. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `AdvancBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(10, 22.349)` |
| Size Delta | `(430, 237.651)` |
| Offset Min / Max | `(10, 22.349) / (440, 260)` |
| Local Position | `(10, 22.349, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg"; Class Name="ccui.Layout"; Tag=227; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_shuju_kuang__8ec85aaeeb4c.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 59. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute1` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 231.4)` |
| Size Delta | `(100, 21)` |
| Offset Min / Max | `(29, 220.9) / (129, 241.9)` |
| Local Position | `(129, 231.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute1"; Class Name="ccui.Text"; Tag=228; Action Tag=0; Local Z Order=0 |
| `Text` | Text="连击伤害："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 60. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute1/AttributeNum1`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(90, 0) / (142, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute1/AttributeNum1"; Class Name="ccui.Text"; Tag=229; Action Tag=0; Local Z Order=0 |
| `Text` | Text="1%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 61. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute10`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute10` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `9` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 117)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 106.5) / (301, 127.5)` |
| Local Position | `(301, 117, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute10"; Class Name="ccui.Text"; Tag=246; Action Tag=0; Local Z Order=0 |
| `Text` | Text="减伤："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 62. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute10/AttributeNum10`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum10` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute10/AttributeNum10"; Class Name="ccui.Text"; Tag=247; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 63. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute11`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute11` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `10` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 88.4)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(69, 77.9) / (129, 98.9)` |
| Local Position | `(129, 88.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute11"; Class Name="ccui.Text"; Tag=248; Action Tag=0; Local Z Order=0 |
| `Text` | Text="反震："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 64. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute11/AttributeNum11`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum11` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute11/AttributeNum11"; Class Name="ccui.Text"; Tag=249; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 65. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute12`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute12` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `11` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 88.4)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 77.9) / (301, 98.9)` |
| Local Position | `(301, 88.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute12"; Class Name="ccui.Text"; Tag=250; Action Tag=0; Local Z Order=0 |
| `Text` | Text="减伤："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 66. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute12/AttributeNum12`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum12` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute12/AttributeNum12"; Class Name="ccui.Text"; Tag=251; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 67. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute13`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute13` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `12` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 59.8)` |
| Size Delta | `(100, 21)` |
| Offset Min / Max | `(29, 49.3) / (129, 70.3)` |
| Local Position | `(129, 59.8, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute13"; Class Name="ccui.Text"; Tag=252; Action Tag=0; Local Z Order=0 |
| `Text` | Text="暴击伤害："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 68. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute13/AttributeNum13`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum13` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(90, 0) / (142, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute13/AttributeNum13"; Class Name="ccui.Text"; Tag=253; Action Tag=0; Local Z Order=0 |
| `Text` | Text="2.14%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 69. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute14`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute14` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `13` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 59.8)` |
| Size Delta | `(100, 21)` |
| Offset Min / Max | `(201, 49.3) / (301, 70.3)` |
| Local Position | `(301, 59.8, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute14"; Class Name="ccui.Text"; Tag=254; Action Tag=0; Local Z Order=0 |
| `Text` | Text="反击伤害："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 70. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute14/AttributeNum14`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum14` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(90, 0) / (142, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute14/AttributeNum14"; Class Name="ccui.Text"; Tag=255; Action Tag=0; Local Z Order=0 |
| `Text` | Text="4%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 71. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute15`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute15` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `14` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 31.2)` |
| Size Delta | `(100, 21)` |
| Offset Min / Max | `(29, 20.7) / (129, 41.7)` |
| Local Position | `(129, 31.2, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute15"; Class Name="ccui.Text"; Tag=256; Action Tag=0; Local Z Order=0 |
| `Text` | Text="连击伤害："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 72. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute15/AttributeNum15`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum15` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(90, 0) / (142, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute15/AttributeNum15"; Class Name="ccui.Text"; Tag=257; Action Tag=0; Local Z Order=0 |
| `Text` | Text="4.29%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 73. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute16`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute16` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `15` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 31.2)` |
| Size Delta | `(100, 21)` |
| Offset Min / Max | `(201, 20.7) / (301, 41.7)` |
| Local Position | `(301, 31.2, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute16"; Class Name="ccui.Text"; Tag=258; Action Tag=0; Local Z Order=0 |
| `Text` | Text="反震伤害："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 74. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute16/AttributeNum16`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum16` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(90, 0) / (142, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute16/AttributeNum16"; Class Name="ccui.Text"; Tag=259; Action Tag=0; Local Z Order=0 |
| `Text` | Text="12345"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 75. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute2` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 231.4)` |
| Size Delta | `(100, 21)` |
| Offset Min / Max | `(201, 220.9) / (301, 241.9)` |
| Local Position | `(301, 231.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute2"; Class Name="ccui.Text"; Tag=230; Action Tag=0; Local Z Order=0 |
| `Text` | Text="暴击伤害："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 76. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute2/AttributeNum2`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(90, 0) / (142, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute2/AttributeNum2"; Class Name="ccui.Text"; Tag=231; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 77. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute3` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 202.8)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(69, 192.3) / (129, 213.3)` |
| Local Position | `(129, 202.8, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute3"; Class Name="ccui.Text"; Tag=232; Action Tag=0; Local Z Order=0 |
| `Text` | Text="暴击："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 78. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute3/AttributeNum3`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute3/AttributeNum3"; Class Name="ccui.Text"; Tag=233; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 79. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute4` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 202.8)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 192.3) / (301, 213.3)` |
| Local Position | `(301, 202.8, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute4"; Class Name="ccui.Text"; Tag=234; Action Tag=0; Local Z Order=0 |
| `Text` | Text="韧性："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 80. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute4/AttributeNum4`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute4/AttributeNum4"; Class Name="ccui.Text"; Tag=235; Action Tag=0; Local Z Order=0 |
| `Text` | Text="150%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 81. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute5`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute5` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 174.2)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(69, 163.7) / (129, 184.7)` |
| Local Position | `(129, 174.2, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute5"; Class Name="ccui.Text"; Tag=236; Action Tag=0; Local Z Order=0 |
| `Text` | Text="连击："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 82. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute5/AttributeNum5`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute5/AttributeNum5"; Class Name="ccui.Text"; Tag=237; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 83. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute6`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute6` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 174.2)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 163.7) / (301, 184.7)` |
| Local Position | `(301, 174.2, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute6"; Class Name="ccui.Text"; Tag=238; Action Tag=0; Local Z Order=0 |
| `Text` | Text="招架："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 84. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute6/AttributeNum6`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum6` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute6/AttributeNum6"; Class Name="ccui.Text"; Tag=239; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 85. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute7`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute7` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 145.6)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(69, 135.1) / (129, 156.1)` |
| Local Position | `(129, 145.6, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute7"; Class Name="ccui.Text"; Tag=240; Action Tag=0; Local Z Order=0 |
| `Text` | Text="反击："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 86. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute7/AttributeNum7`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum7` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute7/AttributeNum7"; Class Name="ccui.Text"; Tag=241; Action Tag=0; Local Z Order=0 |
| `Text` | Text="4%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 87. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute8`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute8` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 145.6)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 135.1) / (301, 156.1)` |
| Local Position | `(301, 145.6, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute8"; Class Name="ccui.Text"; Tag=242; Action Tag=0; Local Z Order=0 |
| `Text` | Text="格挡："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 88. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute8/AttributeNum8`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum8` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute8/AttributeNum8"; Class Name="ccui.Text"; Tag=243; Action Tag=0; Local Z Order=0 |
| `Text` | Text="1%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 89. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute9`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute9` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(129, 117)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(69, 106.5) / (129, 127.5)` |
| Local Position | `(129, 117, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute9"; Class Name="ccui.Text"; Tag=244; Action Tag=0; Local Z Order=0 |
| `Text` | Text="反伤："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 90. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute9/AttributeNum9`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum9` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute9/AttributeNum9"; Class Name="ccui.Text"; Tag=245; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0%"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 91. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AdvancBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(190, 257)` |
| Size Delta | `(148, 38)` |
| Offset Min / Max | `(190, 257) / (338, 295)` |
| Local Position | `(190, 257, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBtn"; Class Name="ccui.Button"; Tag=226; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_shuju_btn_common__501331fb5891.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn; PersistentEvents=0 |
| `ProjectXStandaloneAcceptanceBotAction` | Action Id="select_original_role_advanced_attributes"; Button=AdvancBtn |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 92. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn/BtnName1`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnName1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 18)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(35, 7.5) / (115, 28.5)` |
| Local Position | `(75, 18, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBtn/BtnName1"; Class Name="ccui.Text"; Tag=339; Action Tag=0; Local Z Order=0 |
| `Text` | Text="进阶属性"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 93. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AdvancBtn/BtnName2`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnName2` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 18)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(35, 7.5) / (115, 28.5)` |
| Local Position | `(75, 18, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AdvancBtn/BtnName2"; Class Name="ccui.Text"; Tag=337; Action Tag=0; Local Z Order=0 |
| `Text` | Text="进阶属性"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 94. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AttributeBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(395.719, 263.159)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(395.719, 263.159) / (425.719, 293.159)` |
| Local Position | `(395.719, 263.159, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/AttributeBtn"; Class Name="ccui.Button"; Tag=260; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_tishi__86f621a4c5c7__b15_11_14_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/AttributeBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 95. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `BaseBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(10, 0)` |
| Size Delta | `(430, 260)` |
| Offset Min / Max | `(10, 0) / (440, 260)` |
| Local Position | `(10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg"; Class Name="ccui.Layout"; Tag=213; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 96. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(107.5, 231.4)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(47.5, 220.9) / (107.5, 241.9)` |
| Local Position | `(107.5, 231.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute1"; Class Name="ccui.Text"; Tag=214; Action Tag=0; Local Z Order=0 |
| `Text` | Text="物攻："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 97. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute1/AttributeNum1`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute1/AttributeNum1"; Class Name="ccui.Text"; Tag=215; Action Tag=0; Local Z Order=0 |
| `Text` | Text="5473"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 98. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 231.4)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 220.9) / (301, 241.9)` |
| Local Position | `(301, 231.4, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute2"; Class Name="ccui.Text"; Tag=216; Action Tag=0; Local Z Order=0 |
| `Text` | Text="物防："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 99. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute2/AttributeNum2`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute2/AttributeNum2"; Class Name="ccui.Text"; Tag=217; Action Tag=0; Local Z Order=0 |
| `Text` | Text="1927"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 100. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(107.5, 195)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(47.5, 184.5) / (107.5, 205.5)` |
| Local Position | `(107.5, 195, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute3"; Class Name="ccui.Text"; Tag=218; Action Tag=0; Local Z Order=0 |
| `Text` | Text="法防："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 101. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute3/AttributeNum3`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute3/AttributeNum3"; Class Name="ccui.Text"; Tag=219; Action Tag=0; Local Z Order=0 |
| `Text` | Text="1427"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 102. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 195)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 184.5) / (301, 205.5)` |
| Local Position | `(301, 195, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute4"; Class Name="ccui.Text"; Tag=220; Action Tag=0; Local Z Order=0 |
| `Text` | Text="生命："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 103. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute4/AttributeNum4`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute4/AttributeNum4"; Class Name="ccui.Text"; Tag=221; Action Tag=0; Local Z Order=0 |
| `Text` | Text="38325"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 104. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute5`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(107.5, 158.6)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(47.5, 148.1) / (107.5, 169.1)` |
| Local Position | `(107.5, 158.6, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute5"; Class Name="ccui.Text"; Tag=222; Action Tag=0; Local Z Order=0 |
| `Text` | Text="速度："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 105. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute5/AttributeNum5`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute5/AttributeNum5"; Class Name="ccui.Text"; Tag=223; Action Tag=0; Local Z Order=0 |
| `Text` | Text="52"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 106. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute6`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute6` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 158.6)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 148.1) / (301, 169.1)` |
| Local Position | `(301, 158.6, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute6"; Class Name="ccui.Text"; Tag=224; Action Tag=0; Local Z Order=0 |
| `Text` | Text="命中："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 107. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute6/AttributeNum6`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum6` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute6/AttributeNum6"; Class Name="ccui.Text"; Tag=225; Action Tag=0; Local Z Order=0 |
| `Text` | Text="30"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 108. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute7`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute7` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(107.5, 122.2)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(47.5, 111.7) / (107.5, 132.7)` |
| Local Position | `(107.5, 122.2, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute7"; Class Name="ccui.Text"; Tag=178; Action Tag=0; Local Z Order=0 |
| `Text` | Text="闪避："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 109. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute7/AttributeNum7`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum7` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute7/AttributeNum7"; Class Name="ccui.Text"; Tag=179; Action Tag=0; Local Z Order=0 |
| `Text` | Text="155"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 110. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute8`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute8` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(301, 122.2)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(241, 111.7) / (301, 132.7)` |
| Local Position | `(301, 122.2, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute8"; Class Name="ccui.Text"; Tag=180; Action Tag=0; Local Z Order=0 |
| `Text` | Text="暴击："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 111. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute8/AttributeNum8`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum8` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute8/AttributeNum8"; Class Name="ccui.Text"; Tag=181; Action Tag=0; Local Z Order=0 |
| `Text` | Text="897"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 112. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute9`

| 字段 | 当前值 |
|---|---|
| 名称 | `Attribute9` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(107.5, 85.8)` |
| Size Delta | `(60, 21)` |
| Offset Min / Max | `(47.5, 75.3) / (107.5, 96.3)` |
| Local Position | `(107.5, 85.8, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute9"; Class Name="ccui.Text"; Tag=182; Action Tag=0; Local Z Order=0 |
| `Text` | Text="抗暴："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 113. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute9/AttributeNum9`

| 字段 | 当前值 |
|---|---|
| 名称 | `AttributeNum9` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(50, 10.5)` |
| Size Delta | `(52, 21)` |
| Offset Min / Max | `(50, 0) / (102, 21)` |
| Local Position | `(-10, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute9/AttributeNum9"; Class Name="ccui.Text"; Tag=183; Action Tag=0; Local Z Order=0 |
| `Text` | Text="22"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 114. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `BasicBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 257)` |
| Size Delta | `(148, 38)` |
| Offset Min / Max | `(20, 257) / (168, 295)` |
| Local Position | `(20, 257, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BasicBtn"; Class Name="ccui.Button"; Tag=212; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_shuju_btn_common__501331fb5891.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=False; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn; PersistentEvents=0 |
| `ProjectXStandaloneAcceptanceBotAction` | Action Id="select_original_role_basic_attributes"; Button=BasicBtn |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 115. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn/BtnName1`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnName1` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 18)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(35, 7.5) / (115, 28.5)` |
| Local Position | `(75, 18, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BasicBtn/BtnName1"; Class Name="ccui.Text"; Tag=338; Action Tag=0; Local Z Order=0 |
| `Text` | Text="基础属性"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 116. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Attribute2/BasicBtn/BtnName2`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnName2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 18)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(35, 7.5) / (115, 28.5)` |
| Local Position | `(75, 18, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleAttribute/Attribute2/BasicBtn/BtnName2"; Class Name="ccui.Text"; Tag=336; Action Tag=0; Local Z Order=0 |
| `Text` | Text="基础属性"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 117. `csd_RoleCharacterPage/Panel_12/RoleAttribute/Line2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Line2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(238.574, 316.935)` |
| Size Delta | `(5, 420.953)` |
| Offset Min / Max | `(236.074, 106.459) / (241.074, 527.412)` |
| Local Position | `(238.574, 316.935, 0)` |
| Local Rotation | `(0, 0, 270)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Line2"; Class Name="ccui.ImageView"; Tag=147; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_loginPlist/ui_shuxian__414f822e5acc__b1_20_1_20.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 118. `csd_RoleCharacterPage/Panel_12/RoleBag`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleBag` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(8, -227.298)` |
| Size Delta | `(460, 492.298)` |
| Offset Min / Max | `(8, -227.298) / (468, 265)` |
| Local Position | `(8, -227.298, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag"; Class Name="ccui.Layout"; Tag=10755; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 119. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport`

| 字段 | 当前值 |
|---|---|
| 名称 | `BagViewport` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(24, 66)` |
| Size Delta | `(435, 404)` |
| Offset Min / Max | `(24, 66) / (459, 470)` |
| Local Position | `(24, 66, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BagCheck/BagCheck"; Class Name="ccui.Layout"; Tag=10757; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |
| `RectMask2D` | Rect 裁剪区域 |
| `ScrollRect` | Content=csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime; Viewport=csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport; Horizontal=False; Vertical=True; Inertia=False; Deceleration=0.135 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性；裁剪改 Mask/RectMask2D，确认子节点未越界。

### 120. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterBagRows_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 1) / (1, 1)` |
| Pivot | `(0.5, 1)` |
| Anchored Position | `(-1.923, 0)` |
| Size Delta | `(-13.819, 3395)` |
| Offset Min / Max | `(4.986, -3395) / (-8.833, 0)` |
| Local Position | `(215.577, 404, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `GridLayoutGroup` | Padding=0,0,0,0; Alignment=UpperLeft; CellSize=(80, 80); Spacing=(5, 5); Constraint=FixedColumnCount/5 |

**人工调整入口：** 布局改 `Rect Transform`。

### 121. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1`

| 字段 | 当前值 |
|---|---|
| 名称 | `BagIcon1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(-210.591, -3395, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row/BagIcon1"; Class Name="ccui.Button"; Tag=10759; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_zuoqi_icon__8b9171c75fa7__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1; PersistentEvents=0 |
| `ProjectXStandaloneAcceptanceBotAction` | Action Id="open_original_role_bag_item_info"; Button=BagIcon1 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 122. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/CloseIcon`

| 字段 | 当前值 |
|---|---|
| 名称 | `CloseIcon` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(12, 15)` |
| Size Delta | `(64, 54)` |
| Offset Min / Max | `(12, 15) / (76, 69)` |
| Local Position | `(12, 15, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row/BagIcon1/CloseIcon"; Class Name="ccui.ImageView"; Tag=10762; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_suo__c00e88ca684d.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 123. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/MainCharacterBagCount_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterBagCount_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0.45, 0) / (1, 0.4)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Text` | Text=""; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=18; Align=LowerRight; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 124. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/MainCharacterBagIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterBagIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-16, -16)` |
| Offset Min / Max | `(8, 8) / (-8, -8)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip22205.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 125. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/MainCharacterBagQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterBagQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 126. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/SelectIcon`

| 字段 | 当前值 |
|---|---|
| 名称 | `SelectIcon` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row/BagIcon1/SelectIcon"; Class Name="ccui.ImageView"; Tag=10760; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_xuanzhong__b9561fdbf904.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 127. `csd_RoleCharacterPage/Panel_12/RoleBag/BagViewport/MainCharacterBagRows_Runtime/BagIcon1/UnlockIcon`

| 字段 | 当前值 |
|---|---|
| 名称 | `UnlockIcon` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row/BagIcon1/UnlockIcon"; Class Name="ccui.ImageView"; Tag=10761; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_shijian__3a44e8a29645.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(0, 0, 0, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 128. `csd_RoleCharacterPage/Panel_12/RoleBag/Bg`

| 字段 | 当前值 |
|---|---|
| 名称 | `Bg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(13, 0)` |
| Size Delta | `(455, 490)` |
| Offset Min / Max | `(13, 0) / (468, 490)` |
| Local Position | `(13, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/Bg"; Class Name="ccui.ImageView"; Tag=3165; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_zuoqi_shuju_kuang__f259fed61bfd__b20_20_20_20.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 129. `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnCheck` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(24, 13.5)` |
| Size Delta | `(430, 54)` |
| Offset Min / Max | `(24, 13.5) / (454, 67.5)` |
| Local Position | `(24, 13.5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BtnCheck"; Class Name="ccui.Layout"; Tag=10792; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 130. `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/ArrangeBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `ArrangeBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(351.089, 23)` |
| Size Delta | `(130, 50)` |
| Offset Min / Max | `(286.089, -2) / (416.089, 48)` |
| Local Position | `(351.089, 23, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BtnCheck/ArrangeBtn"; Class Name="ccui.Button"; Tag=10795; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/btn_2__e675ad693e65__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/ArrangeBtn; PersistentEvents=0 |
| `ProjectXStandaloneAcceptanceBotAction` | Action Id="arrange_original_role_bag"; Button=ArrangeBtn |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 131. `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/ArrangeBtn/BtnName`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(65, 25)` |
| Size Delta | `(44, 26)` |
| Offset Min / Max | `(43, 12) / (87, 38)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BtnCheck/ArrangeBtn/BtnName"; Class Name="ccui.Text"; Tag=10796; Action Tag=0; Local Z Order=0 |
| `Text` | Text="整理"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 132. `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/DiscardBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `DiscardBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(94.26, 23)` |
| Size Delta | `(130, 50)` |
| Offset Min / Max | `(29.26, -2) / (159.26, 48)` |
| Local Position | `(94.26, 23, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BtnCheck/DiscardBtn"; Class Name="ccui.Button"; Tag=10793; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/btn_2__e675ad693e65__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/DiscardBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 133. `csd_RoleCharacterPage/Panel_12/RoleBag/BtnCheck/DiscardBtn/BtnName`

| 字段 | 当前值 |
|---|---|
| 名称 | `BtnName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(65, 25)` |
| Size Delta | `(44, 26)` |
| Offset Min / Max | `(43, 12) / (87, 38)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/BtnCheck/DiscardBtn/BtnName"; Class Name="ccui.Text"; Tag=10794; Action Tag=0; Local Z Order=0 |
| `Text` | Text="丢弃"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 134. `csd_RoleCharacterPage/Panel_12/RoleEquip`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleEquip` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(-510, -285)` |
| Size Delta | `(525, 550)` |
| Offset Min / Max | `(-510, -285) / (15, 265)` |
| Local Position | `(-510, -285, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip"; Class Name="ccui.Layout"; Tag=262; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 135. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(420, 440)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(420, 440) / (508, 528)` |
| Local Position | `(420, 440, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon1"; Class Name="ccui.Button"; Tag=271; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1; PersistentEvents=0 |
| `ProjectXStandaloneAcceptanceBotAction` | Action Id="open_original_role_equipped_item_info"; Button=EquipIcon1 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 136. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon1/IconBase"; Class Name="ccui.ImageView"; Tag=280; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_toukui__726d37555a4e.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 137. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip21205.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 138. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon1/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 139. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon10`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon10` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `9` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(290, 440)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(290, 440) / (378, 528)` |
| Local Position | `(290, 440, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon10"; Class Name="ccui.Button"; Tag=281; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon10; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 140. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon10/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(90, 90)` |
| Offset Min / Max | `(0, 0) / (90, 90)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon10/IconBase"; Class Name="ccui.ImageView"; Tag=432; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_yifu__794e138ff9e0.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 141. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(420, 330)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(420, 330) / (508, 418)` |
| Local Position | `(420, 330, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon2"; Class Name="ccui.Button"; Tag=273; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 142. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(90, 90)` |
| Offset Min / Max | `(0, 0) / (90, 90)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon2/IconBase"; Class Name="ccui.ImageView"; Tag=274; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_yifu__794e138ff9e0.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 143. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip21305.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 144. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon2/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 145. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(420, 220)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(420, 220) / (508, 308)` |
| Local Position | `(420, 220, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon3"; Class Name="ccui.Button"; Tag=275; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 146. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon3/IconBase"; Class Name="ccui.ImageView"; Tag=266; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_yaodai__c681b74706e3.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 147. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip20405.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 148. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon3/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 149. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(420, 110)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(420, 110) / (508, 198)` |
| Local Position | `(420, 110, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon4"; Class Name="ccui.Button"; Tag=277; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 150. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon4/IconBase"; Class Name="ccui.ImageView"; Tag=278; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_shoes__5f2cac62160c.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 151. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip20505.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 152. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon4/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 153. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 440)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(20, 440) / (108, 528)` |
| Local Position | `(20, 440, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon5"; Class Name="ccui.Button"; Tag=263; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 154. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon5/IconBase"; Class Name="ccui.ImageView"; Tag=264; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_wuqi__b54b3ef7e8f8.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 155. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip205.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 156. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon5/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 157. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon6` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 330)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(20, 330) / (108, 418)` |
| Local Position | `(20, 330, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon6"; Class Name="ccui.Button"; Tag=265; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 158. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon6/IconBase"; Class Name="ccui.ImageView"; Tag=272; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_xianglian__1ba531bed1b6.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 159. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip371.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 160. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon6/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 161. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon7` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 220)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(20, 220) / (108, 308)` |
| Local Position | `(20, 220, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon7"; Class Name="ccui.Button"; Tag=267; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 162. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon7/IconBase"; Class Name="ccui.ImageView"; Tag=270; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_jiezhi__053700981510.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 163. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip309.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 164. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon7/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 165. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon8` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 110)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(20, 110) / (108, 198)` |
| Local Position | `(20, 110, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon8"; Class Name="ccui.Button"; Tag=269; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 166. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon8/IconBase"; Class Name="ccui.ImageView"; Tag=268; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_hushou__6cb9a0310c20.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 167. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8/MainCharacterEquipmentIcon_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterEquipmentIcon_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(-14, -14)` |
| Offset Min / Max | `(7, 7) / (-7, -7)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons/equip20705.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 168. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon8/MainCharacterQualityFrame_Runtime`

| 字段 | 当前值 |
|---|---|
| 名称 | `MainCharacterQualityFrame_Runtime` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (1, 1)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(0, 0) / (0, 0)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_08__5eaec7deb444.png; Type=Simple; PreserveAspect=True; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 169. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon9`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIcon9` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(155, 440)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(155, 440) / (243, 528)` |
| Local Position | `(155, 440, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon9"; Class Name="ccui.Button"; Tag=279; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_juese_icon_bg__c278885eaf2f__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon9; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 170. `csd_RoleCharacterPage/Panel_12/RoleEquip/EquipIcon9/IconBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/EquipIcon9/IconBase"; Class Name="ccui.ImageView"; Tag=431; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_icon_jiezhi__053700981510.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 171. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns`

| 字段 | 当前值 |
|---|---|
| 名称 | `OtherBtns` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `11` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(25, 47)` |
| Size Delta | `(480, 60)` |
| Offset Min / Max | `(25, 47) / (505, 107)` |
| Local Position | `(25, 47, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns"; Class Name="ccui.Layout"; Tag=288; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 172. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(150, 30)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(125, 5) / (175, 55)` |
| Local Position | `(150, 30, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns/Button1"; Class Name="ccui.Button"; Tag=289; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_01__55920c7f8751__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 173. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button2` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(245, 30)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(220, 5) / (270, 55)` |
| Local Position | `(245, 30, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns/Button2"; Class Name="ccui.Button"; Tag=290; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_02__5947daa288b5__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button2; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 174. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button3` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(242.047, 30)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(217.047, 5) / (267.047, 55)` |
| Local Position | `(242.047, 30, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns/Button3"; Class Name="ccui.Button"; Tag=291; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_03__0abcb75ffbdb__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button3; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 175. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(330, 30)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(305, 5) / (355, 55)` |
| Local Position | `(330, 30, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns/Button4"; Class Name="ccui.Button"; Tag=292; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_04__2701a0befebb__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button4; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 176. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button5`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button5` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(367.048, 30)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(342.048, 5) / (392.048, 55)` |
| Local Position | `(367.048, 30, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns/Button5"; Class Name="ccui.Button"; Tag=293; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_05__9d5e7887ba3c__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button5; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 177. `csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button6`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button6` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(240, 30)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(215, 5) / (265, 55)` |
| Local Position | `(240, 30, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/OtherBtns/Button6"; Class Name="ccui.Button"; Tag=913; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_06__4cf019f053b3__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/OtherBtns/Button6; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 178. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role`

| 字段 | 当前值 |
|---|---|
| 名称 | `Role` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `10` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(266.287, 281.399)` |
| Size Delta | `(300, 300)` |
| Offset Min / Max | `(116.287, 131.399) / (416.287, 431.399)` |
| Local Position | `(266.287, 281.399, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role"; Class Name="ccui.ImageView"; Tag=283; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_bg__ecb517719613.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 179. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(150, 60)` |
| Size Delta | `(170, 82)` |
| Offset Min / Max | `(65, 19) / (235, 101)` |
| Local Position | `(0, -90, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role/RoleBase"; Class Name="ccui.ImageView"; Tag=284; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_dizuo__a88bb9219246.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 180. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleName`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(33, 220)` |
| Size Delta | `(30, 156)` |
| Offset Min / Max | `(18, 142) / (48, 298)` |
| Local Position | `(-117, 70, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role/RoleName"; Class Name="ccui.ImageView"; Tag=286; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_name_bg__65f994df0638.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 181. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleName/Name`

| 字段 | 当前值 |
|---|---|
| 名称 | `Name` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(15.107, 80.096)` |
| Size Delta | `(20, 113)` |
| Offset Min / Max | `(5.107, 23.596) / (25.107, 136.596)` |
| Local Position | `(0.107, 2.096, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role/RoleName/Name"; Class Name="ccui.Text"; Tag=287; Action Tag=0; Local Z Order=0 |
| `Text` | Text="Player"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=20; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 182. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/RoleNode`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleNode` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(150, 90)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(150, 90) / (150, 90)` |
| Local Position | `(0, -60, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1.3, 1.3, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role/RoleNode"; Class Name="cc.Node"; Tag=872; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 183. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/btn_gaiming`

| 字段 | 当前值 |
|---|---|
| 名称 | `btn_gaiming` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(33, 107.798)` |
| Size Delta | `(60, 60)` |
| Offset Min / Max | `(3, 77.798) / (63, 137.798)` |
| Local Position | `(-117, -42.202, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.8, 0.8, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role/btn_gaiming"; Class Name="ccui.Button"; Tag=1793; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_bangpaiPlist/ui_bangpai_bianji__d7fe5281be55__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/RoleEquip/Role/btn_gaiming; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 184. `csd_RoleCharacterPage/Panel_12/RoleEquip/Role/btn_gaiming/Text`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(30, 30)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(30, 30) / (30, 30)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/Role/btn_gaiming/Text"; Class Name="ccui.Text"; Tag=1794; Action Tag=0; Local Z Order=0 |
| `Text` | Text=""; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=12; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |
| `ContentSizeFitter` | Horizontal Fit=Preferred Size; Vertical Fit=Preferred Size |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 185. `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower`

| 字段 | 当前值 |
|---|---|
| 名称 | `RolePower` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `12` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(160, 90)` |
| Size Delta | `(250, 100)` |
| Offset Min / Max | `(160, 90) / (410, 190)` |
| Local Position | `(160, 90, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/RolePower"; Class Name="ccui.Layout"; Tag=294; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 186. `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower/RolePower`

| 字段 | 当前值 |
|---|---|
| 名称 | `RolePower` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(23.775, 49.684)` |
| Size Delta | `(70, 70)` |
| Offset Min / Max | `(-11.225, 14.684) / (58.775, 84.684)` |
| Local Position | `(23.775, 49.684, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/RolePower/RolePower"; Class Name="ccui.ImageView"; Tag=297; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_zhanli__f346dace9804.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 187. `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower/RolePowerBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `RolePowerBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(128, 50)` |
| Size Delta | `(188, 40)` |
| Offset Min / Max | `(34, 30) / (222, 70)` |
| Local Position | `(128, 50, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/RolePower/RolePowerBase"; Class Name="ccui.ImageView"; Tag=295; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_zhanli_di__05b49d096708.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 188. `csd_RoleCharacterPage/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `PowerNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 20)` |
| Size Delta | `(100, 25)` |
| Offset Min / Max | `(25, 7.5) / (125, 32.5)` |
| Local Position | `(-19, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum"; Class Name="ccui.Text"; Tag=296; Action Tag=0; Local Z Order=0 |
| `Text` | Text="10006"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=25; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 189. `csd_RoleCharacterPage/Panel_12/RoleResolve`

| 字段 | 当前值 |
|---|---|
| 名称 | `RoleResolve` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(-505, -285)` |
| Size Delta | `(510, 550)` |
| Offset Min / Max | `(-505, -285) / (5, 265)` |
| Local Position | `(-505, -285, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie"; Class Name="ccui.Layout"; Tag=1549; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 190. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg`

| 字段 | 当前值 |
|---|---|
| 名称 | `Bg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(255, 365.79)` |
| Size Delta | `(250, 250)` |
| Offset Min / Max | `(130, 240.79) / (380, 490.79)` |
| Local Position | `(255, 365.79, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg"; Class Name="ccui.ImageView"; Tag=1643; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_mainPlist/ui_shenjiang_shengxing_tuteng__6081fd60ac1c.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 191. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Base1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Base1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(250, 250)` |
| Offset Min / Max | `(0, 0) / (250, 250)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Base1"; Class Name="ccui.ImageView"; Tag=1554; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/res_UI_ui_juese_ui_juese_bg__1d9f179d3afc.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 192. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Base2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Base2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(174, 174)` |
| Offset Min / Max | `(38, 38) / (212, 212)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Base2"; Class Name="ccui.ImageView"; Tag=1644; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_fuliPlist/ui_fuli_baijin_jiangli_bg__b551ba7cf9ad.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 193. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Base2/Image`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(87, 87)` |
| Size Delta | `(100, 100)` |
| Offset Min / Max | `(37, 37) / (137, 137)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Base2/Image"; Class Name="ccui.ImageView"; Tag=1645; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_mainPlist/ui_shenjiang_shengxing_tuteng__6081fd60ac1c.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(0.302, 0.302, 0.302, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 194. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(392, 149)` |
| Size Delta | `(294, 126)` |
| Offset Min / Max | `(98, 149) / (392, 275)` |
| Local Position | `(267, 24, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_1"; Class Name="ccui.ImageView"; Tag=1567; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yunwen_00__0cea29631494.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 195. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(147, 26)` |
| Size Delta | `(294, 126)` |
| Offset Min / Max | `(-147, 26) / (147, 152)` |
| Local Position | `(22, -99, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_2"; Class Name="ccui.ImageView"; Tag=1646; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yunwen_00__0cea29631494.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 196. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(416, 22)` |
| Size Delta | `(152, 62)` |
| Offset Min / Max | `(264, 22) / (416, 84)` |
| Local Position | `(291, -103, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_3"; Class Name="ccui.ImageView"; Tag=1648; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yun_02__a8c6dc511fda.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 197. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Image_4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(-17, 197)` |
| Size Delta | `(134, 52)` |
| Offset Min / Max | `(-151, 197) / (-17, 249)` |
| Local Position | `(-142, 72, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Image_4"; Class Name="ccui.ImageView"; Tag=1649; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yun_01__ffddf5068efc.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 198. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(123.425, 120.652)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(123.425, 120.652) / (123.425, 120.652)` |
| Local Position | `(-1.575, -4.348, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_1"; Class Name="cc.ParticleSystemQuad"; Tag=1764; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 199. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_2"; Class Name="cc.ParticleSystemQuad"; Tag=1765; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 200. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_3"; Class Name="cc.ParticleSystemQuad"; Tag=1766; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 201. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `9` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_4"; Class Name="cc.ParticleSystemQuad"; Tag=1767; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 202. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_5`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `10` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_5"; Class Name="cc.ParticleSystemQuad"; Tag=1768; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 203. `csd_RoleCharacterPage/Panel_12/RoleResolve/Bg/Particle_6`

| 字段 | 当前值 |
|---|---|
| 名称 | `Particle_6` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `11` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(125, 125)` |
| Size Delta | `(0, 0)` |
| Offset Min / Max | `(125, 125) / (125, 125)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(0.01, 0.01, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Bg/Particle_6"; Class Name="cc.ParticleSystemQuad"; Tag=1769; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 204. `csd_RoleCharacterPage/Panel_12/RoleResolve/Btn`

| 字段 | 当前值 |
|---|---|
| 名称 | `Btn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(357, 85)` |
| Size Delta | `(164, 57)` |
| Offset Min / Max | `(275, 56.5) / (439, 113.5)` |
| Local Position | `(357, 85, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Btn"; Class Name="ccui.Button"; Tag=1563; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/btn_2__e675ad693e65__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/RoleResolve/Btn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 205. `csd_RoleCharacterPage/Panel_12/RoleResolve/Btn/Text`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(82, 28.5)` |
| Size Delta | `(120, 34)` |
| Offset Min / Max | `(22, 11.5) / (142, 45.5)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Btn/Text"; Class Name="ccui.Text"; Tag=1564; Action Tag=0; Local Z Order=0 |
| `Text` | Text="一键炼化"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=34; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 206. `csd_RoleCharacterPage/Panel_12/RoleResolve/Button_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Button_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(445, 510)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(420, 485) / (470, 535)` |
| Local Position | `(445, 510, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Button_1"; Class Name="ccui.Button"; Tag=6170; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_shenqi_tips__fff02c93fa80.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/RoleResolve/Button_1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 207. `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `QiannengBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(90, 85)` |
| Size Delta | `(150, 30)` |
| Offset Min / Max | `(90, 70) / (240, 100)` |
| Local Position | `(90, 85, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg"; Class Name="ccui.ImageView"; Tag=1758; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_bg_bangyuan__b3a369967af3__b9_9_9_9.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 208. `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg/Icon`

| 字段 | 当前值 |
|---|---|
| 名称 | `Icon` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(0, 15)` |
| Size Delta | `(50, 50)` |
| Offset Min / Max | `(-25, -10) / (25, 40)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg/Icon"; Class Name="ccui.ImageView"; Tag=1760; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_shenjiang_shenhun__b21cc36d4c55.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 209. `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg/Text_135`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text_135` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0.5)` |
| Anchored Position | `(-21.589, 14.858)` |
| Size Delta | `(40, 21)` |
| Offset Min / Max | `(-61.589, 4.358) / (-21.589, 25.358)` |
| Local Position | `(-21.589, -0.142, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg/Text_135"; Class Name="ccui.Text"; Tag=1762; Action Tag=0; Local Z Order=0 |
| `Text` | Text="拥有"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 210. `csd_RoleCharacterPage/Panel_12/RoleResolve/QiannengBg/Value`

| 字段 | 当前值 |
|---|---|
| 名称 | `Value` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(30, 15)` |
| Size Delta | `(85, 21)` |
| Offset Min / Max | `(30, 4.5) / (115, 25.5)` |
| Local Position | `(30, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/QiannengBg/Value"; Class Name="ccui.Text"; Tag=1759; Action Tag=0; Local Z Order=0 |
| `Text` | Text="12345678"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 211. `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `RewardBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(255, 196)` |
| Size Delta | `(470, 150)` |
| Offset Min / Max | `(20, 121) / (490, 271)` |
| Local Position | `(255, 196, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg"; Class Name="ccui.ImageView"; Tag=1561; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_bg__64a1f700c5db__b9_9_9_9.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 212. `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/Image_Bg`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_Bg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(235, 75)` |
| Size Delta | `(425, 169)` |
| Offset Min / Max | `(22.5, -9.5) / (447.5, 159.5)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg/Image_Bg"; Class Name="ccui.ImageView"; Tag=1763; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_duanzao_shan__b1991684e587.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0.298) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 213. `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List`

| 字段 | 当前值 |
|---|---|
| 名称 | `List` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(10, 75)` |
| Size Delta | `(450, 88)` |
| Offset Min / Max | `(10, 31) / (460, 119)` |
| Local Position | `(-225, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg/List"; Class Name="ccui.ListView"; Tag=1654; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |
| `RectMask2D` | Rect 裁剪区域 |
| `ScrollRect` | Content=csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List/__CocosScrollContentDriver; Viewport=csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List; Horizontal=True; Vertical=False; Inertia=True; Deceleration=0.135 |
| `CocosUiScrollProxy` | Scroll Rect=List; Content Driver=__CocosScrollContentDriver; Source Csb="csd/FenjieLayer.csb"; Source Node Path="Layer/Panel/Fenjie/RewardBg/List"; Source Class Name="ccui.ListView"; Source Direction=2; Source Viewport Size=(450, 88); Source Inner Size=(450, 300); Source Initial Position=(0, -212); Source Min Boundary=(0, -212); Source Max Boundary=(0, 0); Source Bounce Enabled=True; Source Inertia Enabled=True; Local Position Changed=Generic |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性；裁剪改 Mask/RectMask2D，确认子节点未越界。

### 214. `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List/IconBg_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `IconBg_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(0, 0) / (88, 88)` |
| Local Position | `(0, -44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/RewardBg/List/IconBg_1"; Class Name="ccui.Button"; Tag=1650; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_zuoqi_icon__8b9171c75fa7__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List/IconBg_1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 215. `csd_RoleCharacterPage/Panel_12/RoleResolve/RewardBg/List/__CocosScrollContentDriver`

| 字段 | 当前值 |
|---|---|
| 名称 | `__CocosScrollContentDriver` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, -212)` |
| Size Delta | `(450, 300)` |
| Offset Min / Max | `(0, -212) / (450, 88)` |
| Local Position | `(0, -256, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|

**人工调整入口：** 布局改 `Rect Transform`。

### 216. `csd_RoleCharacterPage/Panel_12/RoleResolve/Title`

| 字段 | 当前值 |
|---|---|
| 名称 | `Title` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(250, 510)` |
| Size Delta | `(328, 50)` |
| Offset Min / Max | `(86, 485) / (414, 535)` |
| Local Position | `(250, 510, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title"; Class Name="ccui.ImageView"; Tag=1550; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_title_bg__bd6d9b2869f6.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 217. `csd_RoleCharacterPage/Panel_12/RoleResolve/Title/TitleL`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleL` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(40, 25)` |
| Size Delta | `(30, 46)` |
| Offset Min / Max | `(25, 2) / (55, 48)` |
| Local Position | `(-124, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title/TitleL"; Class Name="ccui.ImageView"; Tag=1552; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiantou__e2525606a57b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 218. `csd_RoleCharacterPage/Panel_12/RoleResolve/Title/TitleName`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(160, 25)` |
| Size Delta | `(96, 26)` |
| Offset Min / Max | `(112, 12) / (208, 38)` |
| Local Position | `(-4, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title/TitleName"; Class Name="ccui.Text"; Tag=1551; Action Tag=0; Local Z Order=0 |
| `Text` | Text="分解炼化"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 219. `csd_RoleCharacterPage/Panel_12/RoleResolve/Title/TitleR`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleR` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(300, 25)` |
| Size Delta | `(30, 46)` |
| Offset Min / Max | `(285, 2) / (315, 48)` |
| Local Position | `(136, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel/Fenjie/Title/TitleR"; Class Name="ccui.ImageView"; Tag=1553; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiantou__e2525606a57b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 220. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar`

| 字段 | 当前值 |
|---|---|
| 名称 | `SharedCurrencyBar` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(-507, -282)` |
| Size Delta | `(982, 45)` |
| Offset Min / Max | `(-507, -282) / (475, -237)` |
| Local Position | `(-507, -282, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck"; Class Name="ccui.Layout"; Tag=10779; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 221. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldIcon1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 1) / (0, 1)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, -40)` |
| Size Delta | `(40, 40)` |
| Offset Min / Max | `(0, -40) / (40, 0)` |
| Local Position | `(0, 5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon1"; Class Name="ccui.ImageView"; Tag=10780; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_jinbi__7c76793a49e3.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 222. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/AddBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AddBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(150, 6)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(150, 6) / (180, 36)` |
| Local Position | `(150, 6, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon1/AddBtn"; Class Name="ccui.Button"; Tag=10783; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiahao__22de3788aedd.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/AddBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 223. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/GoldNumBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldNumBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(40, 5.34)` |
| Size Delta | `(100, 30)` |
| Offset Min / Max | `(40, 5.34) / (140, 35.34)` |
| Local Position | `(40, 5.34, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon1/GoldNumBg"; Class Name="ccui.Layout"; Tag=10781; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 224. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon1/GoldNumBg/Num`

| 字段 | 当前值 |
|---|---|
| 名称 | `Num` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(0, 14)` |
| Size Delta | `(120, 24)` |
| Offset Min / Max | `(0, 2) / (120, 26)` |
| Local Position | `(0, 14, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon1/GoldNumBg/Num"; Class Name="ccui.Text"; Tag=10782; Action Tag=0; Local Z Order=0 |
| `Text` | Text="10000000"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=24; Align=MiddleLeft; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 225. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldIcon2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 1) / (0, 1)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(200, -40)` |
| Size Delta | `(40, 40)` |
| Offset Min / Max | `(200, -40) / (240, 0)` |
| Local Position | `(200, 5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon2"; Class Name="ccui.ImageView"; Tag=10784; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_bangyuan__4b93e75b340d.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 226. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/AddBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AddBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(150, 6.193)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(150, 6.193) / (180, 36.193)` |
| Local Position | `(150, 6.193, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon2/AddBtn"; Class Name="ccui.Button"; Tag=10787; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiahao__22de3788aedd.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/AddBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 227. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/GoldNumBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldNumBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(40, 21.8)` |
| Size Delta | `(100, 30)` |
| Offset Min / Max | `(40, 6.8) / (140, 36.8)` |
| Local Position | `(40, 21.8, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon2/GoldNumBg"; Class Name="ccui.Layout"; Tag=10785; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 228. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon2/GoldNumBg/Num`

| 字段 | 当前值 |
|---|---|
| 名称 | `Num` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(0, 15)` |
| Size Delta | `(100, 24)` |
| Offset Min / Max | `(0, 3) / (100, 27)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon2/GoldNumBg/Num"; Class Name="ccui.Text"; Tag=10786; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=24; Align=MiddleLeft; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 229. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldIcon3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 1) / (0, 1)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(388.8, -40)` |
| Size Delta | `(40, 40)` |
| Offset Min / Max | `(388.8, -40) / (428.8, 0)` |
| Local Position | `(388.8, 5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon3"; Class Name="ccui.ImageView"; Tag=10788; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_yuanbao__4042a4fe0962.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 230. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/AddBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AddBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(150, 6.727)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(150, 6.727) / (180, 36.727)` |
| Local Position | `(150, 6.727, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon3/AddBtn"; Class Name="ccui.Button"; Tag=10791; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiahao__22de3788aedd.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/AddBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 231. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/GoldNumBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldNumBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(40, 7)` |
| Size Delta | `(100, 30)` |
| Offset Min / Max | `(40, 7) / (140, 37)` |
| Local Position | `(40, 7, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon3/GoldNumBg"; Class Name="ccui.Layout"; Tag=10789; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 232. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon3/GoldNumBg/Num`

| 字段 | 当前值 |
|---|---|
| 名称 | `Num` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(1.703, 14.148)` |
| Size Delta | `(100, 24)` |
| Offset Min / Max | `(1.703, 2.148) / (101.703, 26.148)` |
| Local Position | `(1.703, 14.148, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon3/GoldNumBg/Num"; Class Name="ccui.Text"; Tag=10790; Action Tag=0; Local Z Order=0 |
| `Text` | Text="0"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=24; Align=MiddleLeft; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 233. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldIcon4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 1) / (0, 1)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(583.2, -40)` |
| Size Delta | `(40, 40)` |
| Offset Min / Max | `(583.2, -40) / (623.2, 0)` |
| Local Position | `(583.2, 5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon4"; Class Name="ccui.ImageView"; Tag=3166; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_shenjiang_shenhun__b21cc36d4c55.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 234. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/AddBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AddBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(150, 21)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(150, 6) / (180, 36)` |
| Local Position | `(150, 21, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon4/AddBtn"; Class Name="ccui.Button"; Tag=3169; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiahao__22de3788aedd.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/AddBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 235. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/GoldNumBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldNumBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(40, 21)` |
| Size Delta | `(100, 30)` |
| Offset Min / Max | `(40, 6) / (140, 36)` |
| Local Position | `(40, 21, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon4/GoldNumBg"; Class Name="ccui.Layout"; Tag=3167; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 236. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon4/GoldNumBg/Num`

| 字段 | 当前值 |
|---|---|
| 名称 | `Num` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(1.703, 14.148)` |
| Size Delta | `(100, 24)` |
| Offset Min / Max | `(1.703, 2.148) / (101.703, 26.148)` |
| Local Position | `(1.703, -0.852, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon4/GoldNumBg/Num"; Class Name="ccui.Text"; Tag=3168; Action Tag=0; Local Z Order=0 |
| `Text` | Text="99999"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=24; Align=MiddleLeft; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 237. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldIcon5` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 1) / (0, 1)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(787.6, -40)` |
| Size Delta | `(40, 40)` |
| Offset Min / Max | `(787.6, -40) / (827.6, 0)` |
| Local Position | `(787.6, 5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon5"; Class Name="ccui.ImageView"; Tag=3170; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_icon_jifen__72a25ce931ba.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 238. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/AddBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `AddBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(150, 21)` |
| Size Delta | `(30, 30)` |
| Offset Min / Max | `(150, 6) / (180, 36)` |
| Local Position | `(150, 21, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon5/AddBtn"; Class Name="ccui.Button"; Tag=3173; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiahao__22de3788aedd.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/AddBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 239. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/GoldNumBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `GoldNumBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(40, 21)` |
| Size Delta | `(100, 30)` |
| Offset Min / Max | `(40, 6) / (140, 36)` |
| Local Position | `(40, 21, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon5/GoldNumBg"; Class Name="ccui.Layout"; Tag=3171; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 240. `csd_RoleCharacterPage/Panel_12/SharedCurrencyBar/GoldIcon5/GoldNumBg/Num`

| 字段 | 当前值 |
|---|---|
| 名称 | `Num` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(1.703, 14.148)` |
| Size Delta | `(100, 24)` |
| Offset Min / Max | `(1.703, 2.148) / (101.703, 26.148)` |
| Local Position | `(1.703, -0.852, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/RoleBag/GoldCheck/GoldIcon5/GoldNumBg/Num"; Class Name="ccui.Text"; Tag=3172; Action Tag=0; Local Z Order=0 |
| `Text` | Text="-"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=24; Align=MiddleLeft; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 241. `csd_RoleCharacterPage/Panel_12/Synthesis`

| 字段 | 当前值 |
|---|---|
| 名称 | `Synthesis` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(-505, 264.999)` |
| Size Delta | `(510, 505)` |
| Offset Min / Max | `(-505, -240.001) / (5, 264.999)` |
| Local Position | `(-505, 264.999, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis"; Class Name="ccui.Layout"; Tag=384; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 242. `csd_RoleCharacterPage/Panel_12/Synthesis/Base1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Base1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 220)` |
| Size Delta | `(200, 200)` |
| Offset Min / Max | `(20, 220) / (220, 420)` |
| Local Position | `(20, -285, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base1"; Class Name="ccui.ImageView"; Tag=530; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_bg__ecb517719613.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 243. `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/EquipIconBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIconBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(55, 65)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(55, 65) / (143, 153)` |
| Local Position | `(55, 65, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base1/EquipIconBg"; Class Name="ccui.ImageView"; Tag=534; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_zuoqi_icon__8b9171c75fa7.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 244. `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/EquipIconBg/DataEquip`

| 字段 | 当前值 |
|---|---|
| 名称 | `DataEquip` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(44, 44)` |
| Size Delta | `(77, 77)` |
| Offset Min / Max | `(5.5, 5.5) / (82.5, 82.5)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base1/EquipIconBg/DataEquip"; Class Name="ccui.ImageView"; Tag=3444; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Direct/ImageFile__d786f22dd7e1.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 245. `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/EquipIconBg/EquipNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(88, 3)` |
| Size Delta | `(50, 23)` |
| Offset Min / Max | `(38, 3) / (88, 26)` |
| Local Position | `(88, 3, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base1/EquipIconBg/EquipNum"; Class Name="ccui.Text"; Tag=535; Action Tag=0; Local Z Order=0 |
| `Text` | Text="10/90"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=23; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 246. `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/NameBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `NameBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 50)` |
| Size Delta | `(30, 156)` |
| Offset Min / Max | `(20, 50) / (50, 206)` |
| Local Position | `(20, 50, 0)` |
| Local Rotation | `(0, 0, 270)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base1/NameBg"; Class Name="ccui.ImageView"; Tag=834; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_name_bg__65f994df0638.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 247. `csd_RoleCharacterPage/Panel_12/Synthesis/Base1/NameBg/EquipName`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(16.573, 80.418)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(-23.427, 69.918) / (56.573, 90.918)` |
| Local Position | `(16.573, 80.418, 0)` |
| Local Rotation | `(0, 0, 90)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base1/NameBg/EquipName"; Class Name="ccui.Text"; Tag=845; Action Tag=0; Local Z Order=0 |
| `Text` | Text="道具名称"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 248. `csd_RoleCharacterPage/Panel_12/Synthesis/Base2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Base2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(280, 220)` |
| Size Delta | `(200, 200)` |
| Offset Min / Max | `(280, 220) / (480, 420)` |
| Local Position | `(280, -285, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base2"; Class Name="ccui.ImageView"; Tag=48; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_juese_bg__ecb517719613.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 249. `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/EquipIconBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipIconBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(55, 65)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(55, 65) / (143, 153)` |
| Local Position | `(55, 65, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base2/EquipIconBg"; Class Name="ccui.ImageView"; Tag=49; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_zuoqi_icon__8b9171c75fa7.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 250. `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/EquipIconBg/DataEquip`

| 字段 | 当前值 |
|---|---|
| 名称 | `DataEquip` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(44, 44)` |
| Size Delta | `(77, 77)` |
| Offset Min / Max | `(5.5, 5.5) / (82.5, 82.5)` |
| Local Position | `(44, 44, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base2/EquipIconBg/DataEquip"; Class Name="ccui.ImageView"; Tag=3445; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Direct/ImageFile__d786f22dd7e1.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 251. `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/EquipIconBg/EquipNum`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipNum` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(1, 0)` |
| Anchored Position | `(88, 3)` |
| Size Delta | `(50, 23)` |
| Offset Min / Max | `(38, 3) / (88, 26)` |
| Local Position | `(88, 3, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base2/EquipIconBg/EquipNum"; Class Name="ccui.Text"; Tag=51; Action Tag=0; Local Z Order=0 |
| `Text` | Text="10/90"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=23; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 252. `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/NameBg`

| 字段 | 当前值 |
|---|---|
| 名称 | `NameBg` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 50)` |
| Size Delta | `(30, 156)` |
| Offset Min / Max | `(20, 50) / (50, 206)` |
| Local Position | `(20, 50, 0)` |
| Local Rotation | `(0, 0, 270)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base2/NameBg"; Class Name="ccui.ImageView"; Tag=52; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_juese_name_bg__65f994df0638.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 253. `csd_RoleCharacterPage/Panel_12/Synthesis/Base2/NameBg/EquipName`

| 字段 | 当前值 |
|---|---|
| 名称 | `EquipName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(16.573, 80.418)` |
| Size Delta | `(108, 21)` |
| Offset Min / Max | `(-37.427, 69.918) / (70.573, 90.918)` |
| Local Position | `(16.573, 80.418, 0)` |
| Local Rotation | `(0, 0, 90)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Base2/NameBg/EquipName"; Class Name="ccui.Text"; Tag=53; Action Tag=0; Local Z Order=0 |
| `Text` | Text="1级强化宝石"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 254. `csd_RoleCharacterPage/Panel_12/Synthesis/DescribeBase`

| 字段 | 当前值 |
|---|---|
| 名称 | `DescribeBase` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(20, 70)` |
| Size Delta | `(470, 150)` |
| Offset Min / Max | `(20, 70) / (490, 220)` |
| Local Position | `(20, -435, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/DescribeBase"; Class Name="ccui.ImageView"; Tag=540; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_juesePlist/ui_fenxiang_bg__64a1f700c5db__b9_9_9_9.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 255. `csd_RoleCharacterPage/Panel_12/Synthesis/DescribeBase/DataText`

| 字段 | 当前值 |
|---|---|
| 名称 | `DataText` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(10, 140)` |
| Size Delta | `(450, 130)` |
| Offset Min / Max | `(10, 10) / (460, 140)` |
| Local Position | `(10, 140, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/DescribeBase/DataText"; Class Name="ccui.Text"; Tag=541; Action Tag=0; Local Z Order=0 |
| `Text` | Text="文字内容\n文字内容文字内容"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=130; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 256. `csd_RoleCharacterPage/Panel_12/Synthesis/FromTo`

| 字段 | 当前值 |
|---|---|
| 名称 | `FromTo` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(206.501, 300)` |
| Size Delta | `(90, 54)` |
| Offset Min / Max | `(206.501, 300) / (296.501, 354)` |
| Local Position | `(206.501, -205, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/FromTo"; Class Name="ccui.ImageView"; Tag=532; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_zuoqi_jiantou__c75295112fd6.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 257. `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `SynthesisBtn_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(136, 30)` |
| Size Delta | `(150, 50)` |
| Offset Min / Max | `(61, 5) / (211, 55)` |
| Local Position | `(136, -475, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/SynthesisBtn_1"; Class Name="ccui.Button"; Tag=827; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/btn_2__e675ad693e65__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 258. `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_1/SynthesisText`

| 字段 | 当前值 |
|---|---|
| 名称 | `SynthesisText` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 25)` |
| Size Delta | `(44, 26)` |
| Offset Min / Max | `(53, 12) / (97, 38)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/SynthesisBtn_1/SynthesisText"; Class Name="ccui.Text"; Tag=828; Action Tag=0; Local Z Order=0 |
| `Text` | Text="合成"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 259. `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `SynthesisBtn_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(370, 30)` |
| Size Delta | `(150, 50)` |
| Offset Min / Max | `(295, 5) / (445, 55)` |
| Local Position | `(370, -475, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/SynthesisBtn_2"; Class Name="ccui.Button"; Tag=831; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/btn_2__e675ad693e65__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_2; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 260. `csd_RoleCharacterPage/Panel_12/Synthesis/SynthesisBtn_2/SynthesisText`

| 字段 | 当前值 |
|---|---|
| 名称 | `SynthesisText` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(75, 25)` |
| Size Delta | `(88, 26)` |
| Offset Min / Max | `(31, 12) / (119, 38)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/SynthesisBtn_2/SynthesisText"; Class Name="ccui.Text"; Tag=832; Action Tag=0; Local Z Order=0 |
| `Text` | Text="全部合成"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 261. `csd_RoleCharacterPage/Panel_12/Synthesis/Title`

| 字段 | 当前值 |
|---|---|
| 名称 | `Title` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(250, 465)` |
| Size Delta | `(328, 50)` |
| Offset Min / Max | `(86, 440) / (414, 490)` |
| Local Position | `(250, -40, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Title"; Class Name="ccui.ImageView"; Tag=852; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_title_bg__bd6d9b2869f6.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 262. `csd_RoleCharacterPage/Panel_12/Synthesis/Title/TitleL`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleL` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(40, 25)` |
| Size Delta | `(30, 46)` |
| Offset Min / Max | `(25, 2) / (55, 48)` |
| Local Position | `(-124, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Title/TitleL"; Class Name="ccui.ImageView"; Tag=853; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiantou__e2525606a57b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 263. `csd_RoleCharacterPage/Panel_12/Synthesis/Title/TitleName`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(160, 25)` |
| Size Delta | `(96, 26)` |
| Offset Min / Max | `(112, 12) / (208, 38)` |
| Local Position | `(-4, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Title/TitleName"; Class Name="ccui.Text"; Tag=528; Action Tag=0; Local Z Order=0 |
| `Text` | Text="合成预览"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(0.439, 0.231, 0.2, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 264. `csd_RoleCharacterPage/Panel_12/Synthesis/Title/TitleR`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleR` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(300, 25)` |
| Size Delta | `(30, 46)` |
| Offset Min / Max | `(285, 2) / (315, 48)` |
| Local Position | `(136, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_12/Synthesis/Title/TitleR"; Class Name="ccui.ImageView"; Tag=854; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_hecheng_jiantou__e2525606a57b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。
