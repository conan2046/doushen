# Cocos UI Migration Asset Scan

## Summary

| Item | Count |
|---|---:|
| resRoot | D:\xuancai\Project-kapai\client\ProjectX\res |
| whitelist |  |
| whitelistModules | 0 |
| whitelistCsb | 5 |
| csb | 232 |
| plistAtlases | 27 |
| atlasFrames | 1094 |
| png | 3244 |
| selectedFound | 5 |
| selectedMissing | 0 |
| csbWithMissingImages | 6 |

## Selected CSB

| CSB | Images | Missing | Plists | Nodes Preview |
|---|---:|---:|---:|---:|
| `csd/BagLayer.csb` | 36 | 0 | 2 | 89 |
| `csd/BattleLayer.csb` | 9 | 0 | 5 | 43 |
| `csd/CommonPageLayer.csb` | 5 | 0 | 2 | 16 |
| `csd/DrawCardsLayer.csb` | 23 | 0 | 5 | 72 |
| `csd/zhuangbeiyangcheng/zhuangbeiyangcheng.csb` | 25 | 1 | 7 | 117 |

## Missing Images

| CSB | Image |
|---|---|
| `csd/guanqiaxiangxiLayer.csb` | `jiang.png` |
| `csd/guanqiaxiangxiLayer.csb` | `zhujue.png` |
| `csd/GuildfoundLayer.csb` | `Default/SliderNode_Disable.png` |
| `csd/GuildNewsLayer.csb` | `Default/SliderNode_Disable.png` |
| `csd/saodangLayer.csb` | `zhujue.png` |
| `csd/ScoreRankLayer.csb` | `res/UI/ui_common/ui_juese_title.png` |
| `csd/zhuangbeiyangcheng/zhuangbeiyangcheng.csb` | `res/UI/shiyitu/zhuangbeiqianghua.png` |

## Next

- Use Cocos runtime dump for exact node transforms.
- Use atlas frame metadata here for Unity Sprite slicing.
- Treat rotated and trimmed atlas frames as high-risk visual checks.
