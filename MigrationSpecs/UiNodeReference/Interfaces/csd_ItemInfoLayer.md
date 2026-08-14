# csd_ItemInfoLayer 节点调整文档

> 自动生成的当前 Prefab 结构快照。用于人工细化定位，不代表业务行为已验证。

## 基本信息

- Unity Prefab：`Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_ItemInfoLayer.prefab`
- Cocos 来源：`Generated/CocosUi/Dumps/ui_dump_csd_ItemInfoLayer_csb.json`
- Prefab GUID：`f7a1d505079ebe742a72e36eef0a116c`
- 节点数：**33**

## 调整注意

- 优先改目标节点，不重排无关子节点；动态生成、滚动和业务数据节点在行为未证明前保持冻结。
- 修改图片时同时检查 `Image Type`、九宫格 Border、颜色和 Raycast Target。
- 修改文字时同时检查字体、字号、对齐、行距、溢出和本地化长度。
- 修改交互区时检查 Button/Toggle/ScrollRect 与 EventSystem，避免透明节点拦截点击。
- 此目录可能被 Cocos UI 重新导入覆盖；人工细化前建议保留独立提交。

## 节点快速索引

| # | 完整路径 | 激活 | 组件 |
|---:|---|:---:|---|
| 1 | `csd_ItemInfoLayer` | 是 | CocosNodeMetadata, CocosUiBinding |
| 2 | `csd_ItemInfoLayer/Panel` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 3 | `csd_ItemInfoLayer/Panel_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 4 | `csd_ItemInfoLayer/Panel_1/Panel_1_0` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 5 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView` | 是 | CocosNodeMetadata, CanvasRenderer, Image, RectMask2D, ScrollRect, CocosUiScrollProxy |
| 6 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView/__CocosScrollContentDriver` | 是 |  |
| 7 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 8 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView2` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 9 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView2/List` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 10 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView2/Text` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 11 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView_0` | 否 | CocosNodeMetadata, CanvasRenderer, Image, RectMask2D, ScrollRect, CocosUiScrollProxy |
| 12 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView_0/__CocosScrollContentDriver` | 是 |  |
| 13 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_1` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 14 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_2` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 15 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_3` | 否 | CocosNodeMetadata, CanvasRenderer, Image |
| 16 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_3/Text` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 17 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_4` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 18 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Line` | 是 | CocosNodeMetadata, CanvasRenderer, Image |
| 19 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/SystemBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 20 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/SystemBtn/Name` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 21 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2` | 是 | CocosNodeMetadata |
| 22 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/DescribeText` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 23 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/DescribeText` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 24 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/TitleName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 25 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/TitleName` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 26 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_3` | 是 | CocosNodeMetadata |
| 27 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_3/DescribeText` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 28 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/closeBtn` | 是 | CocosNodeMetadata, CanvasRenderer, Image, Button |
| 29 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/infoListView` | 是 | CocosNodeMetadata, CanvasRenderer, Image, RectMask2D, ScrollRect, CocosUiScrollProxy |
| 30 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/infoListView/__CocosScrollContentDriver` | 是 |  |
| 31 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/nameLabel` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 32 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/powerLabel` | 是 | CocosNodeMetadata, CanvasRenderer, Text |
| 33 | `csd_ItemInfoLayer/Panel_1/Panel_1_0/typeLabel` | 否 | CocosNodeMetadata, CanvasRenderer, Text |

## 节点明细

### 1. `csd_ItemInfoLayer`

| 字段 | 当前值 |
|---|---|
| 名称 | `csd_ItemInfoLayer` |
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
| `CocosNodeMetadata` | Path="Layer"; Class Name="cc.Node"; Tag=580; Action Tag=0; Local Z Order=0 |
| `CocosUiBinding` | Source="csd/ItemInfoLayer.csb"; Nodes=Generic |

**人工调整入口：** 布局改 `Rect Transform`。

### 2. `csd_ItemInfoLayer/Panel`

| 字段 | 当前值 |
|---|---|
| 名称 | `Panel` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(667, 375)` |
| Size Delta | `(1334, 750)` |
| Offset Min / Max | `(0, 0) / (1334, 750)` |
| Local Position | `(667, 375, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel"; Class Name="ccui.Layout"; Tag=270; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 3. `csd_ItemInfoLayer/Panel_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Panel_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(667, 375)` |
| Size Delta | `(1334, 750)` |
| Offset Min / Max | `(0, 0) / (1334, 750)` |
| Local Position | `(667, 375, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1"; Class Name="ccui.Layout"; Tag=4638; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 4. `csd_ItemInfoLayer/Panel_1/Panel_1_0`

| 字段 | 当前值 |
|---|---|
| 名称 | `Panel_1_0` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(490.59, 135.78)` |
| Size Delta | `(350, 500)` |
| Offset Min / Max | `(490.59, 135.78) / (840.59, 635.78)` |
| Local Position | `(-176.41, -239.22, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0"; Class Name="ccui.Layout"; Tag=582; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 5. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView`

| 字段 | 当前值 |
|---|---|
| 名称 | `Btn_ListView` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `12` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(358, 500)` |
| Size Delta | `(160, 400)` |
| Offset Min / Max | `(358, 100) / (518, 500)` |
| Local Position | `(358, 500, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Btn_ListView"; Class Name="ccui.ListView"; Tag=192; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0.001) |
| `RectMask2D` | Rect 裁剪区域 |
| `ScrollRect` | Content=csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView/__CocosScrollContentDriver; Viewport=csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView; Horizontal=False; Vertical=True; Inertia=True; Deceleration=0.135 |
| `CocosUiScrollProxy` | Scroll Rect=Btn_ListView; Content Driver=__CocosScrollContentDriver; Source Csb="csd/ItemInfoLayer.csb"; Source Node Path="Layer/Panel_1/Panel_1_0/Btn_ListView"; Source Class Name="ccui.ListView"; Source Direction=1; Source Viewport Size=(160, 400); Source Inner Size=(200, 400); Source Initial Position=(0, 0); Source Min Boundary=(-40, 0); Source Max Boundary=(0, 0); Source Bounce Enabled=False; Source Inertia Enabled=True; Local Position Changed=Generic |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性；裁剪改 Mask/RectMask2D，确认子节点未越界。

### 6. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView/__CocosScrollContentDriver`

| 字段 | 当前值 |
|---|---|
| 名称 | `__CocosScrollContentDriver` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(200, 400)` |
| Offset Min / Max | `(0, 0) / (200, 400)` |
| Local Position | `(0, -400, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|

**人工调整入口：** 布局改 `Rect Transform`。

### 7. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1`

| 字段 | 当前值 |
|---|---|
| 名称 | `commonBtn1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(80, 375)` |
| Size Delta | `(160, 50)` |
| Offset Min / Max | `(0, 350) / (160, 400)` |
| Local Position | `(80, -25, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1"; Class Name="ccui.Button"; Tag=741; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_loginPlist/ui_btn_fuwuqi_common__ae083286e67d__b15_11_15_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 8. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Btn_ListView2` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `14` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(358, 500)` |
| Size Delta | `(350, 350)` |
| Offset Min / Max | `(358, 150) / (708, 500)` |
| Local Position | `(358, 500, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Btn_ListView2"; Class Name="ccui.Layout"; Tag=2793; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 9. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView2/List`

| 字段 | 当前值 |
|---|---|
| 名称 | `List` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(175, 155)` |
| Size Delta | `(300, 260)` |
| Offset Min / Max | `(25, 25) / (325, 285)` |
| Local Position | `(175, -195, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Btn_ListView2/List"; Class Name="ccui.Layout"; Tag=2795; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 10. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView2/Text`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(35, 322)` |
| Size Delta | `(72, 26)` |
| Offset Min / Max | `(35, 309) / (107, 335)` |
| Local Position | `(35, -28, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Btn_ListView2/Text"; Class Name="ccui.Text"; Tag=2794; Action Tag=0; Local Z Order=0 |
| `Text` | Text="来源："; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 11. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView_0`

| 字段 | 当前值 |
|---|---|
| 名称 | `Btn_ListView_0` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `13` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(358, -7)` |
| Size Delta | `(160, 52.274)` |
| Offset Min / Max | `(358, -7) / (518, 45.274)` |
| Local Position | `(358, -7, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Btn_ListView_0"; Class Name="ccui.ListView"; Tag=791; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 0.001) |
| `RectMask2D` | Rect 裁剪区域 |
| `ScrollRect` | Content=csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView_0/__CocosScrollContentDriver; Viewport=csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView_0; Horizontal=False; Vertical=True; Inertia=True; Deceleration=0.135 |
| `CocosUiScrollProxy` | Scroll Rect=Btn_ListView_0; Content Driver=__CocosScrollContentDriver; Source Csb="csd/ItemInfoLayer.csb"; Source Node Path="Layer/Panel_1/Panel_1_0/Btn_ListView_0"; Source Class Name="ccui.ListView"; Source Direction=1; Source Viewport Size=(160, 52.274); Source Inner Size=(200, 300); Source Initial Position=(0, -247.726); Source Min Boundary=(-40, -247.726); Source Max Boundary=(0, 0); Source Bounce Enabled=False; Source Inertia Enabled=True; Local Position Changed=Generic |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性；裁剪改 Mask/RectMask2D，确认子节点未越界。

### 12. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Btn_ListView_0/__CocosScrollContentDriver`

| 字段 | 当前值 |
|---|---|
| 名称 | `__CocosScrollContentDriver` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, -247.726)` |
| Size Delta | `(200, 300)` |
| Offset Min / Max | `(0, -247.726) / (200, 52.274)` |
| Local Position | `(0, -247.726, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|

**人工调整入口：** 布局改 `Rect Transform`。

### 13. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_1`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_1` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(-4, 500)` |
| Size Delta | `(358, 507)` |
| Offset Min / Max | `(-4, -7) / (354, 500)` |
| Local Position | `(-4, 500, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Image_1"; Class Name="ccui.ImageView"; Tag=583; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_mainPlist/ui_shenjiang_tips__88b1aa9c6fc0__b13_13_13_13.png; Type=Sliced; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 14. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(60, 440)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(16, 396) / (104, 484)` |
| Local Position | `(60, 440, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Image_2"; Class Name="ccui.ImageView"; Tag=584; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_zuoqi_icon__8b9171c75fa7.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 15. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_3` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(-3, 500)` |
| Size Delta | `(47.6, 51.125)` |
| Offset Min / Max | `(-3, 448.875) / (44.6, 500)` |
| Local Position | `(-3, 500, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Image_3"; Class Name="ccui.ImageView"; Tag=239; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_yeqian_01__bf37d1ac3e16.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 16. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_3/Text`

| 字段 | 当前值 |
|---|---|
| 名称 | `Text` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(19.04, 34.254)` |
| Size Delta | `(42, 16)` |
| Offset Min / Max | `(-1.96, 26.254) / (40.04, 42.254)` |
| Local Position | `(19.04, -16.871, 0)` |
| Local Rotation | `(0, 0, 47)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Image_3/Text"; Class Name="ccui.Text"; Tag=1725; Action Tag=0; Local Z Order=0 |
| `Text` | Text="穿戴中"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=16; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 17. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Image_4`

| 字段 | 当前值 |
|---|---|
| 名称 | `Image_4` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(60, 440)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(16, 396) / (104, 484)` |
| Local Position | `(60, 440, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Image_4"; Class Name="ccui.ImageView"; Tag=4607; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_juesePlist/ui_jineng_kuang__d33671d0de62.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 18. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Line`

| 字段 | 当前值 |
|---|---|
| 名称 | `Line` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `8` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(532.893, -668.286)` |
| Size Delta | `(320, 2)` |
| Offset Min / Max | `(372.893, -669.286) / (692.893, -667.286)` |
| Local Position | `(532.893, -668.286, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Line"; Class Name="ccui.ImageView"; Tag=1122; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_jingjichang_zhanbao_bian__90290ebc807b.png; Type=Simple; PreserveAspect=False; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）。

### 19. `csd_ItemInfoLayer/Panel_1/Panel_1_0/SystemBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `SystemBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `15` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(2277.232, -935.456)` |
| Size Delta | `(88, 88)` |
| Offset Min / Max | `(2233.232, -979.456) / (2321.232, -891.456)` |
| Local Position | `(2277.232, -935.456, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/SystemBtn"; Class Name="ccui.Button"; Tag=2796; Action Tag=0; Local Z Order=1 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Direct/Button_Normal__aeb6894ea059.png; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=ColorTint; Target=csd_ItemInfoLayer/Panel_1/Panel_1_0/SystemBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 20. `csd_ItemInfoLayer/Panel_1/Panel_1_0/SystemBtn/Name`

| 字段 | 当前值 |
|---|---|
| 名称 | `Name` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(44, 10)` |
| Size Delta | `(88, 26)` |
| Offset Min / Max | `(0, -3) / (88, 23)` |
| Local Position | `(0, -34, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/SystemBtn/Name"; Class Name="ccui.Text"; Tag=2797; Action Tag=0; Local Z Order=0 |
| `Text` | Text="玩法名称"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=26; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 21. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2`

| 字段 | 当前值 |
|---|---|
| 名称 | `Type_2` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `11` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(1999.582, -746.429)` |
| Size Delta | `(300, 180)` |
| Offset Min / Max | `(1999.582, -746.429) / (2299.582, -566.429)` |
| Local Position | `(1999.582, -746.429, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_2"; Class Name="ccui.Layout"; Tag=242; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 22. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/DescribeText`

| 字段 | 当前值 |
|---|---|
| 名称 | `DescribeText` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `1` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(5, 107)` |
| Size Delta | `(64, 17)` |
| Offset Min / Max | `(5, 90) / (69, 107)` |
| Local Position | `(5, 107, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_2/DescribeText"; Class Name="ccui.Text"; Tag=244; Action Tag=0; Local Z Order=0 |
| `Text` | Text="属性数值"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=17; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 23. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/DescribeText`

| 字段 | 当前值 |
|---|---|
| 名称 | `DescribeText` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `3` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(170, 107)` |
| Size Delta | `(64, 17)` |
| Offset Min / Max | `(170, 90) / (234, 107)` |
| Local Position | `(170, 107, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_2/DescribeText#2"; Class Name="ccui.Text"; Tag=246; Action Tag=0; Local Z Order=0 |
| `Text` | Text="属性数值"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=17; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 24. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/TitleName`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(5, 137)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(5, 116) / (85, 137)` |
| Local Position | `(5, 137, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_2/TitleName"; Class Name="ccui.Text"; Tag=243; Action Tag=0; Local Z Order=0 |
| `Text` | Text="属性名称"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 25. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_2/TitleName`

| 字段 | 当前值 |
|---|---|
| 名称 | `TitleName` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `2` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(170, 137)` |
| Size Delta | `(80, 21)` |
| Offset Min / Max | `(170, 116) / (250, 137)` |
| Local Position | `(170, 137, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_2/TitleName#2"; Class Name="ccui.Text"; Tag=245; Action Tag=0; Local Z Order=0 |
| `Text` | Text="属性名称"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=21; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 26. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_3`

| 字段 | 当前值 |
|---|---|
| 名称 | `Type_3` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `10` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(1999.582, -771.427)` |
| Size Delta | `(300, 50)` |
| Offset Min / Max | `(1999.582, -771.427) / (2299.582, -721.427)` |
| Local Position | `(1999.582, -771.427, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_3"; Class Name="ccui.Layout"; Tag=247; Action Tag=0; Local Z Order=0 |

**人工调整入口：** 布局改 `Rect Transform`。

### 27. `csd_ItemInfoLayer/Panel_1/Panel_1_0/Type_3/DescribeText`

| 字段 | 当前值 |
|---|---|
| 名称 | `DescribeText` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 1)` |
| Anchored Position | `(7, 37)` |
| Size Delta | `(128, 17)` |
| Offset Min / Max | `(7, 20) / (135, 37)` |
| Local Position | `(7, 37, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/Type_3/DescribeText"; Class Name="ccui.Text"; Tag=249; Action Tag=0; Local Z Order=0 |
| `Text` | Text="道具方面来源描述"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=17; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 28. `csd_ItemInfoLayer/Panel_1/Panel_1_0/closeBtn`

| 字段 | 当前值 |
|---|---|
| 名称 | `closeBtn` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `9` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0.5, 0.5)` |
| Anchored Position | `(321.563, 474)` |
| Size Delta | `(60, 60)` |
| Offset Min / Max | `(291.563, 444) / (351.563, 504)` |
| Local Position | `(321.563, 474, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/closeBtn"; Class Name="ccui.Button"; Tag=589; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_loginPlist/ui_fuwuqi_tanchuang_close__21a9f347aca9__b8_11_8_11.png; Type=Sliced; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 1) |
| `Button` | Interactable=True; Transition=SpriteSwap; Target=csd_ItemInfoLayer/Panel_1/Panel_1_0/closeBtn; PersistentEvents=0 |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；交互改 `Selectable` 并做 EventSystem 局部验证。

### 29. `csd_ItemInfoLayer/Panel_1/Panel_1_0/infoListView`

| 字段 | 当前值 |
|---|---|
| 名称 | `infoListView` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `7` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(21.446, 0)` |
| Size Delta | `(315, 380)` |
| Offset Min / Max | `(21.446, 0) / (336.446, 380)` |
| Local Position | `(21.446, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/infoListView"; Class Name="ccui.ListView"; Tag=4844; Action Tag=0; Local Z Order=0 |
| `Image` | Sprite=None; Type=Simple; PreserveAspect=False; Raycast=True; Color=RGBA(1, 1, 1, 0.001) |
| `RectMask2D` | Rect 裁剪区域 |
| `ScrollRect` | Content=csd_ItemInfoLayer/Panel_1/Panel_1_0/infoListView/__CocosScrollContentDriver; Viewport=csd_ItemInfoLayer/Panel_1/Panel_1_0/infoListView; Horizontal=False; Vertical=True; Inertia=True; Deceleration=0.135 |
| `CocosUiScrollProxy` | Scroll Rect=infoListView; Content Driver=__CocosScrollContentDriver; Source Csb="csd/ItemInfoLayer.csb"; Source Node Path="Layer/Panel_1/Panel_1_0/infoListView"; Source Class Name="ccui.ListView"; Source Direction=1; Source Viewport Size=(315, 380); Source Inner Size=(315, 380); Source Initial Position=(0, 0); Source Min Boundary=(0, 0); Source Max Boundary=(0, 0); Source Bounce Enabled=True; Source Inertia Enabled=True; Local Position Changed=Generic |

**人工调整入口：** 布局改 `Rect Transform`；图片改 `Image`（Sprite/Type/Color）；滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性；裁剪改 Mask/RectMask2D，确认子节点未越界。

### 30. `csd_ItemInfoLayer/Panel_1/Panel_1_0/infoListView/__CocosScrollContentDriver`

| 字段 | 当前值 |
|---|---|
| 名称 | `__CocosScrollContentDriver` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `0` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0)` |
| Anchored Position | `(0, 0)` |
| Size Delta | `(315, 380)` |
| Offset Min / Max | `(0, 0) / (315, 380)` |
| Local Position | `(0, 0, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|

**人工调整入口：** 布局改 `Rect Transform`。

### 31. `csd_ItemInfoLayer/Panel_1/Panel_1_0/nameLabel`

| 字段 | 当前值 |
|---|---|
| 名称 | `nameLabel` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `4` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(110, 464)` |
| Size Delta | `(150, 28)` |
| Offset Min / Max | `(110, 450) / (260, 478)` |
| Local Position | `(110, 464, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/nameLabel"; Class Name="ccui.Text"; Tag=586; Action Tag=0; Local Z Order=0 |
| `Text` | Text="+7金背大砍刀"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=28; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 32. `csd_ItemInfoLayer/Panel_1/Panel_1_0/powerLabel`

| 字段 | 当前值 |
|---|---|
| 名称 | `powerLabel` |
| Active | `True` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `6` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(113.325, 418.5)` |
| Size Delta | `(179, 28)` |
| Offset Min / Max | `(113.325, 404.5) / (292.325, 432.5)` |
| Local Position | `(113.325, 418.5, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/powerLabel"; Class Name="ccui.Text"; Tag=588; Action Tag=0; Local Z Order=0 |
| `Text` | Text="战力值：99999"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=28; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。

### 33. `csd_ItemInfoLayer/Panel_1/Panel_1_0/typeLabel`

| 字段 | 当前值 |
|---|---|
| 名称 | `typeLabel` |
| Active | `False` |
| Layer / Tag | `Default / Untagged` |
| 同级序号 | `5` |
| Anchor Min / Max | `(0, 0) / (0, 0)` |
| Pivot | `(0, 0.5)` |
| Anchored Position | `(120, 417.621)` |
| Size Delta | `(36, 22)` |
| Offset Min / Max | `(120, 406.621) / (156, 428.621)` |
| Local Position | `(120, 417.621, 0)` |
| Local Rotation | `(0, 0, 0)` |
| Local Scale | `(1, 1, 1)` |

#### 组件

| 组件 | 关键属性 |
|---|---|
| `CocosNodeMetadata` | Path="Layer/Panel_1/Panel_1_0/typeLabel"; Class Name="ccui.Text"; Tag=587; Action Tag=0; Local Z Order=0 |
| `Text` | Text="装备"; Font=Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF; Size=22; Align=MiddleCenter; Overflow=Wrap/Truncate; Raycast=False; Color=RGBA(1, 1, 1, 1) |

**人工调整入口：** 布局改 `Rect Transform`；文字改文本组件（字体/字号/对齐/溢出）。
