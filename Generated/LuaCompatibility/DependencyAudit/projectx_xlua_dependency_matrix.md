# xLua Cocos Lua 依赖矩阵

生成时间：`2026-08-13T12:41:37+08:00`

## 汇总

| 项 | 数量 |
|---|---:|
| Lua 文件 | 538 |
| 字面 require 边 | 291 |
| 动态 require | 46 |
| 未解析字面 require | 7 |
| cc/ccui API 种类 | 1099 |
| 协议引用种类 | 925 |
| 配置访问引用种类 | 240 |
| 配置路径引用种类 | 108 |
| C++ 导出模块 | 45 |

## 启动顺序

`main.lua`：`config` → `cocos.init` → `View.LogoScene`

`LCommonRequire.lua` 延迟数组：98 项。

## 首个无业务数据界面

- 模块：`View.WelfareActivity.ReceiveTiliUI`
- 源文件：`View/WelfareActivity/ReceiveTiliUI.lua`
- 源 SHA-256：`EEFBD13B20E25EB77282DD24B1809BF2272CCF2AA17CC07C444CFE9029CC7143`
- CSB：`csd/tililingquLayer.csb`
- 字面 require：`0`
- 动态 require：`0`
- 冻结：协议、服务器、存档、地图切换、业务状态、真实列表数据。

## 高频 Cocos API

| API | 次数 |
|---|---:|
| `method:getChildByName` | 6410 |
| `method:setVisible` | 3525 |
| `cc.p` | 882 |
| `method:addClickEventListener` | 832 |
| `method:addChild` | 561 |
| `method:registerScriptHandler` | 520 |
| `method:setPosition` | 448 |
| `method:setTouchEnabled` | 397 |
| `method:setContentSize` | 318 |
| `method:getChildByTag` | 307 |
| `method:clone` | 301 |
| `ccui.Helper:doLayout` | 231 |
| `cc.CSLoader:createNode` | 223 |
| `method:removeFromParent` | 191 |
| `cc.c3b` | 156 |
| `ccui.TextureResType.localType` | 150 |
| `cc.Sequence:create` | 148 |
| `cc.CallFunc:create` | 146 |
| `cc.size` | 104 |
| `cc.DelayTime:create` | 101 |
| `ccui.TextureResType.plistType` | 84 |
| `method:setSwallowTouches` | 84 |
| `cc.TableViewCell:new` | 80 |
| `cc.MoveTo:create` | 75 |
| `method:setScale` | 75 |
| `cc.SCROLLVIEW_DIRECTION_VERTICAL` | 55 |
| `cc.TABLECELL_SIZE_FOR_INDEX` | 54 |
| `cc.TABLECELL_SIZE_AT_INDEX` | 54 |
| `cc.NUMBER_OF_CELLS_IN_TABLEVIEW` | 54 |
| `cc.TABLEVIEW_FILL_TOPDOWN` | 53 |
