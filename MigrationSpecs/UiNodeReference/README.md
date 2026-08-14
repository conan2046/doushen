# ProjectX UI 节点调整索引

> 按界面迁移，不一次性生成全部资料。迁移前在 Unity Project 窗口选中目标 Prefab，再运行菜单 `ProjectX/Documentation/Generate Selected Cocos UI Node Markdown`。

## 固定流程

1. 每个界面迁移前生成该界面文档，并随迁移审计交用户确认。
2. 文档逐节点记录完整路径、激活状态、RectTransform、组件、资源、交互配置和人工调整入口。
3. 用户负责视觉细化；Codex 处理用户无法完成的调试和明确指定的操作。
4. Prefab 结构或关键节点属性变化后，只重生成对应界面文档。
5. `GeneratedPrefabs/CocosUi` 可能被重新导入覆盖；重导入前必须保护用户人工改动。
6. 默认仅做目标界面的模块级验证；除非用户在当前任务明确要求，否则不运行 696 截图验收。

## 已准备界面

当前无已生成界面文档；在下一个界面迁移前按上述流程生成。
