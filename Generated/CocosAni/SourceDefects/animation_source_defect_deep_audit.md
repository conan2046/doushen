# Cocos ANI 源缺陷深度审计

- 原始缺陷记录：244
- 唯一问题簇：242
- 当前 C++ 不会选中的旧坐骑武器 ANI：240
- 无 PNG、无直接引用的技能 ANI：1
- 活跃拼写错配记录：3（唯一活跃断链 1 条）
- 坐骑规范兄弟 ANI/PNG 在源与 Unity 均完整：240/240
- 未分类：0
- 错误：0

## 结论

1. 240 条 Ride/* 缺 PNG 记录属于非 _d_ 的旧坐骑武器 ANI。Cocos ModelAni..cpp:1416-1424 当前只构造 _d_ 路径；对应规范 _d_ ANI/PNG 在源目录和 Unity 中均完整，因此冻结，不生成别名。
2. Skill/skill_5_h_l.ani 没有同名 PNG，也没有字面引用；技能路径存在动态构造，只标记为业务冻结风险，禁止猜测贴图。
3. res2/fx/jieshourenwu 是唯一已证实的活跃断链：Lua/PNG 为 jieshou...，ANI 为 jishou...。应在源侧统一命名后再迁移，Unity 不制造兼容别名。

## 输出

- JSON：animation_source_defect_deep_audit.json
- CSV：animation_source_defect_deep_audit.csv
