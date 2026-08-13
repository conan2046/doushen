# Tools

未来工具按单一职责拆分：`snapshot`、`normalize_excel`、`normalize_xml`、`decode_dat`、`validate`、`publish`。所有入口支持 `--strict`、明确输入/输出目录和机器可读报告。

旧 `xl2dat.exe`、`xl2json.exe` 仅作为带 SHA 的历史工具证据，不直接接入 Unity 自动构建。

