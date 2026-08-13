# Cocos 原生 Scale9 节点证据报告

- 采集日期：2026-08-11
- 原生客户端：`client/ProjectX/simulator/win32/ProjectX.exe`
- 原生设计分辨率：`1334x750`
- 目标：Unity `SCALE9_BORDER_COMPRESSED` 剩余 58 个节点
- 覆盖：17 个 CSB、58/58 节点找到、58/58 原生 `scale9_enabled=true`、缺失 0

## 证据产物

- `NativeLayout_01_BattleLayer_1334x750.png` 至 `NativeLayout_17_zhengba_3_1334x750.png`：17 张原生 Cocos 自动渲染图，黄色矩形标记目标节点。
- `NativeScale9_NodeEvidence.jsonl`：58 条节点级结构化记录，含 CSB、节点路径、尺寸、世界坐标、缩放、可见性、Scale9 状态与 CapInsets。
- `NativeScale9_AutoCapture.log`：17/17 原生截图成功回调及落盘路径。
- `Native_00_UImain_Level80_1334x750.png`：80 级真实主界面运行态。
- `Native_01_Ranking_Level80_1334x750.png`：80 级真实排行榜运行态。
- `Native_02_AutoCaptureComplete_17of17_1334x750.png`：官方窗口控制下的 17/17 自动采集完成态。

## Unity 对照结论

- Unity 验收中的 `58/58` 条 `SCALE9_BORDER_COMPRESSED` 均能按 `source + nodePath` 唯一匹配原生节点。
- Unity 警告记录的目标尺寸与原生 Cocos 节点内容尺寸一致 `58/58`，尺寸差异 0。
- Unity 全量导入校验中 Scale9 类型与 Border 仍为源数据匹配 `2731/2731`。
- 结论：当前 58 条不是迁移参数丢失，而是原 CSB 在相同节点、相同尺寸下本来就存在的 Border 压缩。应保持源布局，不改成 Simple、不重设 Border；后续可将这 58 条从“待修警告”改为“有原生证据的源布局信息”。

## Unity 最终回归

- 验收时间：`2026-08-11T20:25:07`
- 精确重分类：`SOURCE_AUTHORED_SCALE9_COMPRESSION=58`，残留 `SCALE9_BORDER_COMPRESSED=0`。
- 三分辨率全量结果：Prefab `232/232`、节点 `12177/12177`、资源 `1980/1980`、截图 `696/696`。
- 最终错误 `0`、待修警告 `0`、信息 `1321`；没有修改任何图片、Border、渲染模式、节点尺寸或业务数据。
- 验收报告 SHA-256：`8C175FE0D6E2C480012EE966AF90B0A74B43856971885D5EC1E54136B50AB71F`。

## 判定边界

- 本批证据证明原始 CSB 的静态布局、目标节点存在性及原生 Scale9 参数，不等同于业务状态验收。
- 已有单机数据的界面使用真实运行截图补充；可见但暂无数据的界面按“单机化未完成”记录，不判迁移失败，不注入假业务数据。
- 地图巡逻/地图运行问题按用户要求排除；80 级主界面仍隐藏的功能视为主动废弃并排除。
- 本轮未读取、启动或修改 `steam_game`，未接 Lua 业务、协议、服务器、存档或地图切换。

## 环境恢复

- 临时 CSB 诊断入口、请求文件、状态文件及自动采集 Lua 已删除。
- Cocos 模拟器窗口尺寸已恢复 `1280x720`。
- 测试角色等级覆盖保留为 80，供后续原生界面核对。
