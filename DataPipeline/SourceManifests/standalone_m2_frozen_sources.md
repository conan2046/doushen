# Unity 单机版 M2 冻结来源清单

生成时间：`2026-08-13T14:17:54+08:00`

> 外部目录全部只读；清单只记录明确授权的输入，不复制业务数据。

| 来源 | 权威类型 | 文件数 | 内容 SHA-256 |
|---|---|---:|---|
| `client/ProjectX/src` | `source_truth_read_only` | 538 | `0D32589751F7F72957CA320F2680BA2CEA9E772B9B9CCB9AB035D5AE4AF1693B` |
| `client/ProjectX/frameworks/runtime-src/Classes` | `source_truth_read_only` | 178 | `F5B1AD12F70754819A296D9A38303F5843E3B7FC9AA86881666BA0AD93FA15A8` |
| `server/src` | `protocol_evidence_read_only` | 116 | `F305A4DBD576BB5C18975F34112C64F4F9B51A1CEE0C32D92A371E17C5816BC5` |
| `concept/data/excel` | `legacy_authoring_read_only` | 176 | `72E5519C01750674E95491A745F86EBAC2DE2B4DD82F7408FA6CFCB4928B04E0` |
| `server/config/xml` | `legacy_runtime_read_only` | 76 | `15DBF7EA4857CBF0039DEC3EA1926DC4C4D2B438473EDF8A93D26460039DF42A` |
| `client/ProjectX/res/ConfigData` | `legacy_runtime_read_only` | 89 | `5266451BC97DA1690B2194FFBB6865223872113732033FC91A503A979078DE79` |
| `client/ProjectX/res/JsonData` | `legacy_runtime_read_only` | 22 | `A2381B491FA0BD6C0A5DE07DDAA23E1919CFF6907F7657FEDE6ACEE58D9397C4` |
| `steam_game/data` | `frozen_workbuddy_snapshot` | 39 | `AC3EAC268055C013EBA6CB1F8824B3A38A08409F1E89D55B68D3BF26EDC57DE8` |

## 边界

- `client/ProjectX`、`server`、`concept`、`deploy`、`steam_game` 均不写入。
- `steam_game/game`、输出目录、日志、缓存与服务端凭据目录不进入清单。
- DAT 只登记 SHA；没有样本等价解码器前禁止规范化或发布。
- 后续报告必须绑定本清单各来源内容 SHA，不得复用旧批次运行结论。

严格失败：`0`
