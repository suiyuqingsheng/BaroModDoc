---
lang: zh
title: "MapGenerationParameters"
---

# MapGenerationParameters
<sup>相关文件： [[Shared:MapGenerationParametersFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/MapGenerationParametersFile.cs) [[Shared:MapGenerationParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/Map/MapGenerationParams.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 否



## 子元素 {#child-elements}
- `radiationparams`


## 属性 {#attributes}

| 属性                                      | 类型  | 默认值  | 描述                                                                                                                                                       |
| ----------------------------------------- | ----- | ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| DifficultyZones                           | int   | 6       |                                                                                                                                                            |
| Width                                     | int   | 8000    |                                                                                                                                                            |
| Height                                    | int   | 500     |                                                                                                                                                            |
| SmallLevelConnectionLength                | float | 20      | 长度小于或等于此值的连接会生成最小可能的关卡（使用关卡生成参数中的 MinWidth 参数）。                                                                       |
| LargeLevelConnectionLength                | float | 200     | 长度大于或等于此值的连接会生成最大可能的关卡（使用关卡生成参数中的 MaxWidth 参数）。                                                                       |
| VoronoiSiteInterval                       | Point | "20,20" | 沃罗诺伊站点彼此之间的放置距离。站点决定沃罗诺伊图形的形状。地点放置在沃罗诺伊单元的顶点处。（减小此值会使站点数量以及地图复杂度呈指数增长——调整时请小心） |
| VoronoiSiteVariance                       | Point | "5,5"   |                                                                                                                                                            |
| MinConnectionDistance                     | float | 10      | 小于此值的连接会被移除。                                                                                                                                   |
| MinLocationDistance                       | float | 5       | 与另一地点的距离小于此值的地点会被移除。                                                                                                                   |
| ConnectionIndicatorIterationMultiplier    | float | 0.1     | 地点之间 UI 指示线所使用的 ConnectionIterationMultiplier。                                                                                                 |
| ConnectionIndicatorDisplacementMultiplier | float | 0.1     | 地点之间 UI 指示线所使用的 ConnectionDisplacementMultiplier。                                                                                              |



