# M3 背包/装备 G1 三端协议矩阵

- 状态：`passed_with_versioned_standalone_adapter`
- 协议：`319 / PET_EQUIP_OPERATE / MGS_PETEQUIP_BAG`
- 源码静态审计：`PASS`
- JSON SHA-256：`8B59D74B74280E2B26AF2D3ACB5410BEE26F2CD07C32D4672FC2C786186BD547`

## 终止性不一致

1. `op=2/3`：客户端写 `petId:u16 + equipUid:u32`；原服务读取 `formationPos:u8 + equipUid:u32`。首个字段宽度和语义均不一致，`uid` 随后错位 1 字节。
2. `op=1`：分页头一致，但单条装备记录不一致。客户端读取 `star/stoneLevel/locked + 两组属性`；原服务构建 `formationPos/name/strongLevel + baseAttr + 四组强化属性`。

## 门禁结论

三端历史版本无法逐字节闭合；差异继续作为审计证据保留。经用户授权补齐单机模块后，Unity 单机版采用显式合同 `projectx.standalone.pet-equipment.v1`：请求身份沿用当前客户端 `heroId:u16`，列表记录沿用当前客户端 reader；旧服务端格式不进入单机运行时。合法英雄、装备、部位和套装仍来自原服务 XML，允许进入 G2-G6。
