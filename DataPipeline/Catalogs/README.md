# Catalogs

Catalog 提供稳定逻辑表 ID到运行时文件、schema 版本、记录数、内容 SHA-256 的映射。Lua/C# 业务只请求逻辑表 ID，不硬编码 Excel/XML/DAT/JSON 的物理来源路径。

运行时发布使用内容寻址文件，并最后原子替换 `catalog.json`；验证或发布失败不得改变当前激活 catalog。
