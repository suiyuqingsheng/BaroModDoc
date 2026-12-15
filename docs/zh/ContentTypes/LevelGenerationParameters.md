---
lang: zh
title: "LevelGenerationParameters"
---

# LevelGenerationParameters
<sup>相关文件： [[Shared:LevelGenerationParametersFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/LevelGenerationParametersFile.cs) [[Shared:LevelGenerationParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/Levels/LevelGenerationParams.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 否



## 子元素 {#child-elements}
- `background`
- `backgroundtop`
- `wall`
- `walledge`
- `destructiblewall`
- `destructiblewalledge`
- `walldestroyed`
- `waterparticles`


## 属性 {#attributes}

| 属性                                | 类型                | 默认值             | 描述                                                                                                                                                                                 |
| ----------------------------------- | ------------------- | ------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 类型                                | LevelData.LevelType | LocationConnection |                                                                                                                                                                                      |
| IsPvPLevel                          | bool                | false              | 如果给定关卡仅用于 PvP 模式                                                                                                                                                          |
| Commonness                          | float               | 100                | 如果给定生物群系中某个关卡有多个可用的关卡生成参数，则它们的常见度决定了其中某一个被选中的可能性。                                                                                   |
| TransitionFromPreviousBiome         | bool                | false              | 如果该关卡是从上一个生物群系到当前生物群系的过渡。                                                                                                                                   |
| MinLevelDifficulty                  | float               | 0                  | 关卡难度必须高于或等于此值，这些参数才会被选中用于该关卡。                                                                                                                           |
| MaxLevelDifficulty                  | float               | 100                | 关卡难度必须低于或等于此值，这些参数才会被选中用于该关卡。                                                                                                                           |
| StartPosition                       | Vector2             | "0,0"              | 关卡的起始位置（相对于关卡大小。0,0 = 左上角，1,1 = 右下角）                                                                                                                         |
| EndPosition                         | Vector2             | "1,0"              | 关卡的结束位置（相对于关卡大小。0,0 = 左上角，1,1 = 右下角）                                                                                                                         |
| ForceOutpostPosition                | Vector2             | "0,0"              | 前哨站的位置（相对于关卡大小。0,0 = 左上角，1,1 = 右下角）。如果设为 0,0，前哨站会自动放置在合适的位置。                                                                             |
| CreateHoleNextToEnd                 | bool                | true               | 终点前哨站旁边的墙上是否应该有一个洞（可用于避免玩家从主路径墙壁的错误一侧接近前哨站时不得不原路折返）。                                                                             |
| BottomHoleProbability               | float               | 0.4                | 从地图底部移除墙壁单元格的概率。值为 0 会产生完全封闭的隧道，值为 1 则会使关卡的整个底部完全开放。                                                                                   |
| MinWidth                            | int                 | 100000             |                                                                                                                                                                                      |
| MaxWidth                            | int                 | 100000             |                                                                                                                                                                                      |
| Height                              | int                 | 50000              |                                                                                                                                                                                      |
| InitialDepthMin                     | int                 | 80000              | 关卡顶部的最小深度（100 对应 1 米）。                                                                                                                                                |
| InitialDepthMax                     | int                 | 80000              | 关卡顶部的最大深度（100 对应 1 米）。                                                                                                                                                |
| NoLevelGeometry                     | bool                | false              | 如果启用，关卡中不会生成任何墙壁。可用于例如仅由预制前哨站组成的关卡。                                                                                                               |
| VoronoiSiteInterval                 | Point               | "3000, 3000"       | 沃罗诺伊（Voronoi）站点彼此之间的放置距离。站点决定了用于生成关卡墙壁的沃罗诺伊图形的形状。（减小此值会导致站点数量以及关卡复杂度呈指数级增加——调整时请小心）                        |
| VoronoiSiteVariance                 | Point               | "700,700"          | 在每个轴上对沃罗诺伊站点位置施加的随机变化量。较小的值会产生大致呈矩形的关卡墙壁。值越大，形状就越不规则。                                                                           |
| CellSubdivisionLength               | int                 | 5000               | 单个墙壁单元格的边缘会被细分为此大小的边。可与圆角值结合使用，使单元格更加圆润。较小的值会让单元格看起来更平滑，但随着渲染和物理计算中使用的多边形数量增加，关卡的性能开销也会增大。 |
| CellRoundingAmount                  | float               | 0.5                | 单个墙壁单元格的圆角程度。注意单元格的最终形状还会受到 CellSubdivisionLength 参数的影响。                                                                                            |
| CellIrregularity                    | float               | 0.1                | 对单元格边缘施加的随机方差量。注意单元格的最终形状还会受到 CellSubdivisionLength 参数的影响。                                                                                        |
| MinTunnelRadius                     | int                 | 6500               | 穿过关卡的主隧道的最小宽度（以像素为单位）。如果潜艇大于此值，关卡编辑器可以自动增大该宽度。                                                                                         |
| SideTunnelCount                     | Point               | "0,1"              | 关卡中侧隧道的数量（最小值,最大值）。                                                                                                                                                |
| SideTunnelVariance                  | float               | 0.5                | 侧隧道可以“之”字形弯折的程度。0 = 完全笔直的隧道，1 = 可以从关卡顶部一直延伸到最底部。                                                                                               |
| MinSideTunnelRadius                 | Point               | "2000,6000"        | 侧隧道的最小宽度（以像素为单位）。与主隧道不同，它不会根据潜艇的大小进行调整。                                                                                                       |
| MainPathNodeIntervalRange           | Point               | "5000, 10000"      | 用于生成穿过关卡的主路径的节点之间的距离（最小值，最大值）。值越大，生成的路径越直。                                                                                                 |
| MainPathVariance                    | float               | 0.5                | 侧隧道可以“之”字形弯折的程度。0 = 完全笔直的隧道，1 = 可以从关卡顶部一直延伸到最底部。                                                                                               |
| LevelObjectAmount                   | int                 | 1000               | 关卡中关卡对象（植被、通风口等）的总数。                                                                                                                                             |
| BackgroundCreatureAmount            | int                 | 80                 | 装饰性背景生物的总数。                                                                                                                                                               |
| CaveCount                           | int                 | 5                  | 沿主路径放置的洞穴数量。                                                                                                                                                             |
| ItemCount                           | int                 | 100                | 关卡中关卡资源的最大数量。                                                                                                                                                           |
| ResourceIntervalRange               | Point               | "19200,38400"      | 路径上两个资源生成点之间的最小和最大距离。                                                                                                                                           |
| CaveResourceIntervalRange           | Point               | "9600,19200"       | 洞穴路径上两个资源生成点之间的最小和最大距离。                                                                                                                                       |
| ResourceClusterSizeRange            | Point               | "3,6"              | 单个簇中资源的最小和最大数量。除此之外，资源的常见度也会影响簇的大小。较不常见的资源会以较小的簇生成。                                                                               |
| ResourceSpawnChance                 | float               | 0.3                | 路径上的资源生成点含有资源的可能性。                                                                                                                                                 |
| CaveResourceSpawnChance             | float               | 1                  | 洞穴路径上的资源生成点含有资源的可能性。                                                                                                                                             |
| FloatingIceChunkCount               | int                 | 0                  | 关卡中漂浮的可破坏冰块数量。                                                                                                                                                         |
| IslandCount                         | int                 | 0                  | 关卡中岛屿（沿主路径的静态墙壁块）的数量。                                                                                                                                           |
| IceSpireCount                       | int                 | 0                  | 关卡中冰柱的数量。                                                                                                                                                                   |
| CreateHoleToAbyss                   | bool                | true               | 生成器是否应强制在关卡底部生成一个洞，以确保存在通往深渊的路径。                                                                                                                     |
| AbyssIslandCount                    | int                 | 5                  | 关卡中深渊岛屿的数量。                                                                                                                                                               |
| AbyssIslandSizeMin                  | Point               | "4000,7000"        |                                                                                                                                                                                      |
| AbyssIslandSizeMax                  | Point               | "8000,10000"       |                                                                                                                                                                                      |
| AbyssIslandCaveProbability          | float               | 0.5                | 深渊岛屿拥有洞穴的概率。无论此设置如何，至少有一个岛屿中总是存在洞穴。                                                                                                               |
| AbyssResourceClustersMin            | int                 | 10                 | 深渊中资源簇的最小数量（实际数量根据关卡难度在最小值和最大值之间选取）                                                                                                               |
| AbyssResourceClustersMax            | int                 | 40                 | 深渊中资源簇的最大数量（实际数量根据关卡难度在最小值和最大值之间选取）                                                                                                               |
| SeaFloorDepth                       | int                 | -300000            | 海床放置在关卡下方多远处。                                                                                                                                                           |
| SeaFloorVariance                    | int                 | 1000               | 海床深度的方差。较小的值会产生更平滑的海床。                                                                                                                                         |
| MountainCountMin                    | int                 | 0                  | 海床上山的最小数量。                                                                                                                                                                 |
| MountainCountMax                    | int                 | 0                  | 海床上山的最大数量。                                                                                                                                                                 |
| MountainHeightMin                   | int                 | 1000               | 海床上山的最小高度。                                                                                                                                                                 |
| MountainHeightMax                   | int                 | 5000               | 海床上山的最大高度。                                                                                                                                                                 |
| RuinCount                           | int                 | 1                  | 关卡中异星遗迹的数量。如果同时定义了 MinRuinCount 和 MaxRuinCount，则忽略此项。                                                                                                      |
| MinRuinCount                        | int                 | 0                  | 关卡中异星遗迹的最小数量。                                                                                                                                                           |
| MaxRuinCount                        | int                 | 0                  | 关卡中异星遗迹的最大数量。                                                                                                                                                           |
| RuinSpawnProbability                | float               | 1                  | 在关卡中生成遗迹的概率。如果关卡可以有多个遗迹，则会对每个遗迹分别计算该概率。                                                                                                       |
| MinWreckCount                       | int                 | 1                  | 关卡中残骸的最小数量。注意此值不能高于残骸预制体（潜艇）的数量。                                                                                                                     |
| MaxWreckCount                       | int                 | 1                  | 关卡中残骸的最大数量。注意此值不能高于残骸预制体（潜艇）的数量。                                                                                                                     |
| MinCorpseCount                      | int                 | 1                  | 每个残骸中尸体的最小数量。                                                                                                                                                           |
| MaxCorpseCount                      | int                 | 5                  | 每个残骸中尸体的最大数量。                                                                                                                                                           |
| HuskProbability                     | float               | 0                  | 被设置为以尸体形式生成的角色改为生成人类 husk 的可能性有多大？以每个角色 0 到 1 的比例表示。                                                                                         |
| ThalamusProbability                 | float               | 0                  | 残骸中栖息着 Thalamus 的可能性有多大。以每个残骸 0 到 1 的比例表示。                                                                                                                 |
| WreckHullFloodingChance             | float               | 0.5                | 残骸内部船体的水位被随机设置的可能性。                                                                                                                                               |
| WreckFloodingHullMinWaterPercentage | float               | 0.1                | 残骸中随机进水船体的最小水百分比。                                                                                                                                                   |
| WreckFloodingHullMaxWaterPercentage | float               | 1                  | 残骸中随机进水船体的最小水百分比。                                                                                                                                                   |
| ForceBeaconStation                  | string              | ""                 | 在此类关卡中是否应始终生成信标站？                                                                                                                                                   |
| WaterParticleScale                  | float               | 1                  | 水粒子纹理的缩放比例。                                                                                                                                                               |
| WaterParticleVelocity               | Vector2             | "0,10"             | 水粒子纹理滚动的速度。                                                                                                                                                               |
| WallTextureSize                     | float               | 2048               | 关卡墙壁纹理的大小。                                                                                                                                                                 |
| WallEdgeTextureWidth                | float               | 2048               |                                                                                                                                                                                      |
| FlashInterval                       | Vector2             | "0,0"              | 关卡中闪电状闪光的间隔。                                                                                                                                                             |
| FlashColor                          | Color               | "0,0,0,0"          | 关卡中闪电状闪光的颜色。                                                                                                                                                             |
| WallEdgeExpandOutwardsAmount        | float               | 120                | 关卡墙壁的边缘纹理凸出到单元格实际“物理”边缘之外的距离。                                                                                                                             |
| WallEdgeExpandInwardsAmount         | float               | 1000               | 边缘纹理向关卡墙壁内部继续延伸的距离。                                                                                                                                               |
| WallTextureExpandInwardsAmount      | float               | 1000               | 墙壁纹理在渐变为黑色之前向墙壁内部延伸的深度。                                                                                                                                       |
| AmbientLightColor                   | Color               | "27,30,36"         |                                                                                                                                                                                      |
| BackgroundTextureColor              | Color               | "20,40,50"         |                                                                                                                                                                                      |
| BackgroundColor                     | Color               | "20,40,50"         |                                                                                                                                                                                      |
| WallColor                           | Color               | "255,255,255"      |                                                                                                                                                                                      |
| WaterParticleColor                  | Color               | "255,255,255"      |                                                                                                                                                                                      |
| PlayNoiseLoopInOutpostLevel         | bool                | false              | 如果该关卡是前哨站关卡，是否应播放该生物群系的“环境噪声”。                                                                                                                           |
| WaterAmbienceVolume                 | float               | 1                  |                                                                                                                                                                                      |



