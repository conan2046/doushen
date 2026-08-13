# 旧表链路静态盘点

生成时间：`2026-08-13T14:17:56+08:00`

> 按文件 basename 做精确同名关联；后缀、别名或内容语义相似均不自动合并。旧 EXE 未执行。

## 物理产物

| 位置 | 文件数 |
|---|---:|
| 源 Excel | 176 |
| 服务端 XML | 76 |
| 前端 DAT | 89 |
| 前端 JSON | 22 |
| steam_game JSON 快照 | 36 |
| steam_game DAT 快照 | 3 |

## 精确同名链路覆盖

| 链路 | 表键数 |
|---|---:|
| Excel → 服务端 XML | 76 |
| Excel → 前端 DAT | 76 |
| Excel → 前端 JSON | 22 |
| 前端 DAT → steam_game DAT 快照 | 3 |
| 前端 JSON → steam_game JSON 快照 | 4 |

## 历史工具证据

| 文件 | SHA-256 |
|---|---|
| `concept/data/excel/转表工具/xl2dat.exe` | `7387707150F8B91178D2C05B4AF8A919809FF7407AD0D34A0DEF698C40C54081` |
| `concept/data/excel/转表工具/xl2json.exe` | `2025C0EBA42548B888819B34E78C4A2DA25FFD64820FD7251F0CE6F0EB4EAE15` |
| `concept/data/excel/json转表/xl2json.exe` | `2025C0EBA42548B888819B34E78C4A2DA25FFD64820FD7251F0CE6F0EB4EAE15` |
| `steam_game/tools/excel_to_json.py` | `9824F96534D7D43CF4A87D0323C0936DD40B4E1BBF0AAD522A45E24365448ACD` |

## 结论

- 旧链路同时存在 Excel→XML、Excel→DAT、Excel→JSON，多套目录不是一个可直接复用的统一发布源。
- Unity 新链路应保留 Excel 的编辑便利，但以 schema 校验后的 JSON + catalog 为唯一运行时发布物。
- DAT 与仍在变化的 steam_game 数据只能作为带 SHA 的兼容输入/快照，不能成为 Unity 的直接长期依赖。
- 逐表来源、消费者路径和文件 SHA 见 `table_pipeline_inventory.json`。
