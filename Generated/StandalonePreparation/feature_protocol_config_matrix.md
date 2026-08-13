# 单机迁移功能—协议—配置静态依赖矩阵

生成时间：`2026-08-13T13:08:18+08:00`

> 仅表示源码静态引用，不等于运行时必经路径。未解析项保持未解析；未执行旧打表程序，未读取凭据内容。

## 覆盖摘要

| 项目 | 数量 |
|---|---:|
| View 一级功能 | 46 |
| 前端 Lua 协议常量 | 145 |
| 前端发送方法 | 517 |
| 前端接收注册 | 127 |
| 服务端协议定义 | 267 |
| 服务端主分发注册 | 171 |
| 服务端 XML 文件 | 76 |
| 源 Excel 文件 | 176 |
| 前端 DAT / JSON | 89 / 22 |
| steam_game 数据快照 JSON / DAT | 36 / 3 |

## 功能矩阵

| 功能 | Lua | 协议 ID（静态） | 配置表 | 未解析发送/配置入口 |
|---|---:|---|---|---|
| Activity | 34 | 12, 15, 160, 195, 198, 199, 209, 213, 217, 222 …(+13) | item_template.dat | - |
| Arena | 4 | 161, 239, 29 | - | - |
| Artifact | 3 | 307 | arrt_type.dat, shenqi_config.dat, shenqi_peiyang.dat | GetSingleAttrPower |
| Background | 2 | - | - | - |
| BangPai | 19 | 110, 248, 29, 43, 54, 56, 80 | Function_Level.dat, bang_pai_keji.dat, bang_pai_skill.dat | getIsCanEnough, getLVMaxByType |
| BangPaiZone | 9 | 110 | - | - |
| Battle | 6 | 145, 22, 50 | buff_client.dat, hit_monster.dat, pet_basic_config.dat, role_basic_config.dat, skill_basic.dat, zhenfa_config.dat, zhenfa_level.dat | GetFuctionCondition, GetHeroSkillDesc, isModuleDefaultShow |
| Chat | 6 | 122, 221, 26, 29, 43, 47 | - | isModuleDefaultShow |
| Common | 24 | 15, 17, 245, 319, 320, 54 | LoginBg.dat, equip_star.dat, mount_config.dat, pet_basic_config.dat, pet_equip.dat, pet_equip_qianghua.dat, role_basic_config.dat, shenqi_config.dat, suit.dat, title_config.dat …(+1) | GetHeroSkillDesc, GetSingleAttrPower, getCangBaoTuPosData |
| DailySign | 1 | 199 | - | - |
| FirstAward | 7 | 190, 214 | die_warning.dat | - |
| Forge | 6 | 65 | equip_cuilian_attr.dat, equip_qianghua.dat, equip_shengjie.dat, equip_xilian.dat, item_template.dat, role_basic_config.dat | GetSingleAttrPower |
| FuBenMap | 8 | 320 | pet_basic_config.dat | - |
| Global | 2 | - | - | - |
| Guide | 3 | 331 | guide_client.dat | - |
| ImproveUI | 10 | 128, 145, 15, 161, 17, 190, 199, 209, 219, 221 …(+10) | doushen_config.dat, equip_cuilian_attr.dat, equip_qianghua.dat, equip_shengjie.dat, jingjie_config.dat, mount_config.dat, pet_born_skill_LvUp.dat, pet_skill_LvUp.dat, pet_skill_add.dat, pet_xiulian.dat …(+3) | GetPetLevelUpPill |
| Instances | 5 | 190, 243, 29 | - | - |
| Interact | 4 | 13, 20 | - | - |
| JingJie | 2 | 306 | jingjie_config.dat | GetSingleAttrPower |
| KaPaiPet | 11 | 24 | item_template.dat | GetHeroSkillDesc |
| Login | 6 | 1002, 1003, 1501, 1502 | - | - |
| LuckyDraw | 9 | 224 | guide_client.dat, hecheng.dat, pet_basic_config.dat, pet_draw_config.dat, skill_basic.dat | - |
| Mail | 1 | 128, 42 | pet_equip.dat | - |
| Main | 7 | 12, 204, 256, 29, 54 | guide_client.dat | isModuleDefaultShow |
| Monopoly | 3 | 204, 213 | - | - |
| Mount | 4 | 185 | item_template.dat, mount_config.dat, mount_qianghua.dat | GetSingleAttrPower |
| OtherRole | 6 | - | arrt_type.dat, mount_config.dat, mount_qianghua.dat, shenqi_config.dat, shenqi_peiyang.dat, wing_config.dat | GetHeroLevelUpExp, GetSingleAttrPower |
| Pet | 15 | 24, 319, 48 | arrt_type.dat, equip_star.dat, guide_client.dat, hecheng.dat, item_template.dat, monster_boss_basic.dat, pet_basic_config.dat, pet_born_skill_LvUp.dat, pet_equip.dat, pet_equip_qianghua.dat …(+11) | GetAttrPower, GetHeroSkillDesc, GetPetFinalAttrAddValue, GetSingleAttrPower, GetSkillAttrDesc |
| PreView | 4 | 331 | Function_Level.dat, NovicePreview.dat, pet_basic_config.dat | - |
| Rank | 4 | 193, 314, 51 | pet_basic_config.dat | - |
| Recharge | 2 | 222, 46 | - | GetAttrPower |
| Role | 8 | 105, 106, 15, 192, 200, 24, 249, 319, 47 | equip_star.dat, hecheng.dat, pet_equip_qianghua.dat, role_basic_config.dat, suit.dat, title_config.dat | GetAttrPower, GetHeroLevelUpExp, GetMedalAttrValue, GetMedalColorIdx |
| Setting | 2 | 195, 88 | - | - |
| Shop | 17 | 13, 221, 222, 80 | pet_equip.dat | - |
| Skill | 1 | 130, 212 | role_skill_LvUp.dat | GetHeroSkillDesc |
| Social | 11 | 121, 122, 123, 13, 248, 26, 29, 314, 42, 43 …(+2) | guide_client.dat | - |
| StageGoal | 3 | 223, 332 | doushen_config.dat, guide_client.dat, mission_config.dat | - |
| Team | 10 | 29, 43, 48 | item_template.dat, pet_basic_config.dat, role_basic_config.dat, team_fabu.dat, zhenfa_config.dat, zhenfa_level.dat | - |
| tmp | 8 | 24 | - | - |
| Tower | 3 | 214, 29 | tongtiantower.dat, zhenfa_config.dat | - |
| Vip | 4 | 220, 46 | guizu_config.dat | - |
| Welfare | 10 | 199, 219, 220, 222, 52 | LoginReward.dat, guide_client.dat | GetMyCardInfo |
| WelfareActivity | 17 | 222, 46 | item_template.dat, wing_config.dat | - |
| Wing | 3 | 180 | arrt_type.dat, wing_config.dat, wing_qianghua.dat | GetNextWingDevelopStar |
| WorldMap | 3 | 195 | - | - |
| ZhengBa | 6 | 255 | - | - |

## 使用边界

- JSON/配置字段间接索引、动态协议名、C++ 内部 `op` 分支及 Lua 动态调用需要后续逐功能运行证据补齐。
- `steam_game/data` 仅作为扫描时快照，不作为 Unity 的长期数据源，也不会被 Unity 构建直接引用。
- 完整逐文件 SHA、协议常量、接收处理器、服务端分发和表消费者见同目录 JSON。
