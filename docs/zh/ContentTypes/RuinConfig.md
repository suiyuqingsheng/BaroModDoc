---
lang: zh
title: "RuinConfig"
---

# RuinConfig
<sup>相关文件： [[Shared:RuinConfigFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/RuinConfigFile.cs) [[Shared:RuinGenerationParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/Levels/Ruins/RuinGenerationParams.cs) [[Shared:OutpostGenerationParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/Outposts/OutpostGenerationParams.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 是



## 子元素 {#child-elements}
- `modulecount`
- `npcs`


## 属性 {#attributes}

| 属性                          | 类型       | 默认值 | 描述                                                                                               |
| ----------------------------- | ---------- | ------ | -------------------------------------------------------------------------------------------------- |
| IsMissionReady                | bool       | true   | 这些参数是否设计用于任务所针对的外星遗迹。如果为 false，当存在任何针对遗迹的任务时会忽略这些参数。 |
| ForceToEndLocationIndex       | int        | -1     | 此类前哨站是否应被强制放置在战役地图末尾的地点？0 = 第一个最终关卡，1 = 第二个最终关卡，依此类推。 |
| PreferredDifficulty           | int        | -1     | 此值越接近当前关卡难度，选择这些生成参数的概率就越高。默认为 -1，表示使用当前难度。                |
| TotalModuleCount              | int        | 10     | 前哨站中模块的总数。                                                                               |
| AppendToReachTotalModuleCount | bool       | true   | 生成器是否应向前哨站追加通用（模块标志为 "none"）模块以达到模块总数。                              |
| MinHallwayLength              | float      | 200    | 模块之间走廊的最小长度。如果为 0，生成器会在假设不会使任何模块重叠的前提下将模块直接紧贴放置。     |
| AlwaysGenerateHallways        | bool       | true   | 即使在模块可以无重叠地直接紧贴放置的情况下，是否也总是在模块之间生成最小走廊长度的走廊？           |
| AlwaysDestructible            | bool       | false  | 无论服务器是否允许破坏前哨站，此前哨站是否应始终可破坏？                                           |
| AlwaysRewireable              | bool       | false  | 无论服务器是否允许重新接线，此前哨站是否应始终可重新接线？                                         |
| AllowStealing                 | bool       | false  | 是否应始终允许从此前哨站偷窃？                                                                     |
| SpawnCrewInsideOutpost        | bool       | true   | 船员是否应在前哨站内部出生（否则他们将在潜艇中出生）。                                             |
| LockUnusedDoors               | bool       | true   | 未与其他模块连接的前哨站模块边缘处的门是否应锁上？                                                 |
| RemoveUnusedGaps              | bool       | true   | 未与其他模块连接的前哨站模块边缘处的缺口是否应移除？                                               |
| DrawBehindSubs                | bool       | false  | 整个前哨站是否应渲染在潜艇后方？仅当潜艇打算进入前哨站内部时才将其设为 true。                      |
| MinWaterPercentage            | float      | 0      | 前哨站船体中的最小水量。                                                                           |
| MaxWaterPercentage            | float      | 0      | 前哨站船体中的最大水量。                                                                           |
| ReplaceInRadiation            | string     | ""     | 当此前哨站受到严重辐射时应使用的前哨站生成参数的标识符。                                           |
| AlwaysShowStructuresOnSonar   | bool       | false  | 默认情况下，声呐仅从外部显示潜艇/前哨站的轮廓。如果希望单独看到每个结构，请启用此项。              |
| OutpostTag                    | Identifier | ""     | 如果设置，将使用带有此标签的完全预制前哨站，而不是生成前哨站。                                     |



