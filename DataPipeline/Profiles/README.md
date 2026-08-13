# Profiles

- `standalone-dev`：本地单机开发需要的完整已迁移表。
- `acceptance`：独立验收场景的最小确定性表集，不含伪造业务数据。
- `release`：通过全量验证并冻结 SHA 的发布表集。

Profile 只选择已登记逻辑表 ID，不复制另一套源表。

