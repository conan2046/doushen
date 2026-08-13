# Tools

工具按单一职责拆分：`snapshot`、`normalize_excel`、`normalize_xml`、`decode_dat`、`validate`、`publish`。所有入口支持 `--strict`、明确输入/输出目录和机器可读报告。

M2 冻结来源快照：

```powershell
python unity_game/DataPipeline/Tools/snapshot_frozen_sources.py `
  --workspace D:\xuancai\Project-kapai `
  --strict
```

该入口只读显式 allowlist，输出到 `DataPipeline/SourceManifests`；不会扫描服务端凭据、`steam_game/game`、构建输出、缓存或日志。

旧 `xl2dat.exe`、`xl2json.exe` 仅作为带 SHA 的历史工具证据，不直接接入 Unity 自动构建。

M2 首批流水线：

```powershell
python unity_game/DataPipeline/Tools/normalize_login_defaults.py --workspace D:\xuancai\Project-kapai --strict
python unity_game/DataPipeline/Tools/validate_profile.py --workspace D:\xuancai\Project-kapai --strict
python unity_game/DataPipeline/Tools/publish_profile.py --workspace D:\xuancai\Project-kapai --strict
```

登录默认值由冻结 `LGameLogic.lua` 的唯一字面构造链提取，不手填数据。发布采用内容寻址文件并最后原子替换 catalog。

独立 Player 两阶段验收（必须先在 Unity 执行 Build-only 菜单 `ProjectX/Standalone Data/Build M2 Player Acceptance`）：

```powershell
python unity_game/DataPipeline/Tools/run_player_acceptance.py `
  --workspace D:\xuancai\Project-kapai `
  --strict
```

该入口顺序启动两个不同 Player 进程：A 保存后退出，B 重启读取、核对相同存档 SHA、恢复测试前档案并确认临时/备份残留为零。构建、Player 日志和截图只存 `.local`；提交报告绑定 EXE、Assembly-CSharp、xLua、catalog、Lua/C# 源码、存档前后 SHA。
