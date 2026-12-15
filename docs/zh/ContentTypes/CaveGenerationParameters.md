---
lang: zh
title: "CaveGenerationParameters"
---

# CaveGenerationParameters
<sup>相关文件： [[Shared:CaveGenerationParametersFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/CaveGenerationParametersFile.cs) [[Shared:CaveGenerationParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/Levels/CaveGenerationParams.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 是



## 子元素 {#child-elements}
- `wall`
- `walledge`
- `overridecommonness`


## 属性 {#attributes}

| 属性                  | 类型  | 默认值 | 描述                                                              |
| --------------------- | ----- | ------ | ----------------------------------------------------------------- |
| Commonness            | float | 1.0    |                                                                   |
| MinWidth              | int   | 8000   |                                                                   |
| MaxWidth              | int   | 10000  |                                                                   |
| MinHeight             | int   | 8000   |                                                                   |
| MaxHeight             | int   | 10000  |                                                                   |
| MinBranchCount        | int   | 2      | 洞穴中隧道分支的最小数量。                                        |
| MaxBranchCount        | int   | 4      | 洞穴中隧道分支的最大数量。                                        |
| LevelObjectAmount     | int   | 50     | 洞穴中关卡对象的总数。                                            |
| DestructibleWallRatio | float | 0.1    | 洞穴中有多大比例的空白格子应转换为可破坏的墙壁？例如，0.1 = 10%。 |



