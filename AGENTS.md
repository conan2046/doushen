# Project-kapai Unity 项目级工具授权与执行规则

## 默认授权

- 为完成本项目的开发、诊断和验收，Codex 可直接使用当前可用的 Unity MCP、Unity Editor 自动化、PowerShell、Git 只读命令、文件检索、编译、测试、日志读取、Console 检查、截图、哈希计算及本地 Player 启停工具，无需逐次向用户确认。
- 可直接执行项目内的代码和资源修改、Unity 资源刷新、场景/Prefab 构建、Play Mode 验证、固定路径非 Development Player 构建，以及 Standalone Acceptance Bot 验收。
- 遇到常规工具失败时，应先自行检查源码、日志、进程、端口、Unity 状态和替代执行路径并继续处理；只有真实终止性阻塞才向用户提问。
- Unity MCP 用于编辑器内开发、场景检查和快速 UI 验证；独立 Player Bot 用于验证真实 EventSystem/Button 链路、跨进程存档 SHA、snapshot/restore、residual-zero 和无编辑器依赖。两者互补，不得用 MCP 结果冒充独立 Player 验收。

## 仍需遵守的边界

- `steam_game` 冻结：禁止读取、启动或修改。
- `client/ProjectX` 只读；迁移必须先核对原 Cocos 源码、CSB/CSD/Prefab 和资源，不得凭空设计替代界面或伪造业务数据。
- 保留无关工作区修改，尤其是 `game/kapai/Assets/Settings/UniversalRP.asset`。
- 删除或覆盖用户数据、修改冻结目录、向外部系统发送信息等不可逆或越界动作，不因本文件自动获得授权。
- Git 提交、合并、推送仅在用户明确要求时执行；已明确要求的同一批交付可直接完成，无需重复确认。
- 若宿主环境强制弹出权限审批，属于平台安全机制；Codex 不额外重复询问同一事项。

## UI 与验收防伪门禁

- 正式 UI 实现前必须记录原客户端 Lua、CSB/CSD/Prefab、资源路径及 SHA；缺少来源证据时保持冻结，不得自创界面补位。
- 自动化必须点击正式场景中的真实 Unity `EventSystem` / `Button`，禁止建立测试专用业务面板或直接调用业务方法冒充 UI 操作。
- MCP 截图只作为编辑器内证据；最终交付必须包含独立 Player 报告、截图、跨进程校验、状态恢复及残留为零证明。

## 回归范围规则

- 日常功能纵切只执行模块级回归：只构建当前正式场景/Prefab，只截图当前模块及必要的状态边界；默认保留 1 张主状态截图，只有布局随分辨率变化或关键状态产生可见差异时才增加对应截图。
- `ProjectX/Cocos UI Importer V2/Run Automated Acceptance` 会对 232 个 Prefab 生成三分辨率共 696 张截图，不属于普通业务功能验收。仅在以下情况执行：Cocos UI 导入器/映射/全局资源规则发生变化、全量重新导入、版本里程碑，或用户明确要求全量回归。
- 单个功能修改即使位于 Cocos 导入 Prefab 的运行场景中，也不得因此默认触发 696 张全量截图。先用 Source Gate 验证原 Prefab 未被改写，再用功能控制器的独立场景/Player 报告和模块截图验收运行行为。
- 全量回归报告不得替代模块级业务断言；模块级验收也不得宣称覆盖全部 Cocos UI。
