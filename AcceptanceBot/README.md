# ProjectX Standalone Acceptance Bot

Unity 单机版统一功能操作验收基础。Bot 在固定路径的非 Development Player 中运行，Lua 描述串行步骤，C# 只通过语义 Action ID 驱动真实 Unity `Button` / `EventSystem` 回调，并记录状态前后 SHA。

边界：

- `client/ProjectX/src/Logic/SelfTestBot.lua` 与 `modules_coverage.lua` 仅作只读设计证据，不导入、不执行。
- 默认 `safe`；禁止占位 ID、空包、安全失败或直接改最终状态冒充 UI 操作。
- 每个会改变本地状态的模块必须提供快照、恢复与残留为 0 的断言。
- Player 日志、截图、夹具备份只写 `.local/AcceptanceBot`；仓库只保留 JSON 报告。
- Bot Player 使用固定 `.local/Builds/standalone-dev-m3-bot` 路径与非 Development 的 `StrictMode` 构建，不启用 PlayerConnection，也不需要 Windows 防火墙网络权限。
- 普通功能只执行当前模块的正式 UI 截图与行为回归；`ProjectX/Cocos UI Importer V2/Run Automated Acceptance` 仅用于导入器/全局资源规则变更、全量重导、里程碑或用户明确要求，禁止把 696 张全量截图作为每个功能的默认门禁。任何情况下都禁止 `Build And Run` 覆盖正式绑定。

静态门禁：

```powershell
python AcceptanceBot/Tools/audit_standalone_acceptance_bot.py --workspace D:\xuancai\Project-kapai --strict
```

Player 门禁：

1. Unity 执行 Build-only 菜单 `ProjectX/Standalone Acceptance Bot/Build M3 Player Bot`。
2. 执行：

```powershell
python AcceptanceBot/Tools/run_standalone_acceptance_bot.py --workspace D:\xuancai\Project-kapai --strict
```
