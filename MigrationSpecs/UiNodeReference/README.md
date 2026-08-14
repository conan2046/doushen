# ProjectX UI 节点调整索引

> 按界面迁移，不一次性生成全部资料。迁移前在 Project 窗口选中目标 Prefab，再运行 Unity 菜单 `ProjectX/Documentation/Generate Selected Cocos UI Node Markdown`。

## 使用规则

1. 每个界面迁移前生成该界面文档，并随迁移审计交用户确认。
2. 用户负责视觉细化；Codex 处理用户无法完成的调试和明确指定的操作。
3. Prefab 结构或关键节点属性变化后，只重生成对应界面文档。
4. `GeneratedPrefabs/CocosUi` 可能被重新导入覆盖；重导入前先保护用户人工改动。
5. 默认仅做目标界面的模块级验证；除非用户在当前任务明确要求，否则不运行 696 截图验收。

## 已准备界面

- [csd_ItemInfoLayer](Interfaces/csd_ItemInfoLayer.md)：33 个节点
- [csd_RoleCharacterPage](Interfaces/csd_RoleCharacterPage.md)：264 个节点
