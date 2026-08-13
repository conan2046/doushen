# Unity 单机数据流水线

本目录是 Unity 单机版的数据治理入口。M2 已发布首个由冻结 Lua 字面构造链提取的 `standalone.login_defaults`；未复制原业务表、未执行旧 EXE，Unity 运行时不直接依赖 `client`、`server` 或冻结的 `steam_game`。

## 固定目录

```text
unity_game/DataPipeline/
  Authoring/             # 门禁批准后导入的 Unity-owned 可编辑源表；M2 首批无需手填源表
  SourceManifests/       # 来源路径、来源 SHA、导入批次和授权范围
  Schemas/               # 表字段、类型、主键、外键、枚举和版本规则
  Profiles/              # standalone-dev / acceptance / release 的产物集合
  Tools/                 # 解析、规范化、校验、构建和发布工具
  Validation/            # 跨表校验、覆盖白名单、兼容差异规则
  Catalogs/              # 稳定表 ID、逻辑名、版本、内容 SHA
unity_game/.local/DataPipeline/
  staging/               # 可删除的中间 JSON、诊断和差异；不进 Unity Assets
unity_game/game/kapai/Assets/StreamingAssets/ProjectX/Data/
  <profile>/             # 仅发布通过门禁的运行时 JSON 与 catalog.json
unity_game/Generated/DataPipeline/
  <build-id>/            # 构建清单、差异、验证报告、来源/产物 SHA
```

## 规划结论

- Excel 保留为策划可编辑源格式；Unity 运行时统一消费 UTF-8 JSON，不把 XML 或 DAT 继续设为新的权威格式。
- XML、旧 JSON、DAT 都是兼容输入。DAT 必须有经过样本对照的解码器后才能迁移，禁止仅改扩展名或手填替代数据。
- `steam_game/data` 是已冻结的迁移快照，不是 Unity 长期依赖。每次扫描只记录路径、大小、SHA 和差异。
- 运行时数据通过 `StreamingAssets/ProjectX/Data/<profile>` 发布；C# 负责目录、catalog、版本和错误隔离，Lua 只通过受控数据服务读取逻辑表 ID。
- 表名不直接作为代码契约。稳定契约写入 `Catalogs`，允许未来更换物理文件名和生成格式而不改业务 Lua。

## 四段式门禁

1. `snapshot`：只读扫描外部源，生成来源 manifest 和 SHA 差异。
2. `normalize`：Excel/XML/JSON/DAT 适配器输出规范化 JSON 到 `.local/DataPipeline/staging`。
3. `validate`：执行 schema、主键唯一、引用完整、枚举、数值范围、跨表和样本等价校验。
4. `publish`：只有验证为零失败才原子发布运行时 JSON、`catalog.json` 和构建报告。

任何门禁失败均不得覆盖上一份已验收运行时数据。

## 当前可执行盘点

```powershell
python unity_game/ImporterV2/tools/build_standalone_dependency_inventory.py `
  --workspace D:\xuancai\Project-kapai `
  --strict
```

输出位于 `unity_game/Generated/StandalonePreparation`。该命令不执行旧打表程序，也不写入源项目。
