---
lang: zh
title: "LevelObjectPrefabs"
---

# LevelObjectPrefabs
<sup>相关文件： [[Shared:LevelObjectPrefabsFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/LevelObjectPrefabsFile.cs) [[Shared:LevelObjectPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/Levels/LevelObjects/LevelObjectPrefab.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 是



## 属性 {#attributes}

| 属性                      | 类型         | 默认值            | 描述                                                                                                                                                                            |
| ------------------------- | ------------ | ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| MinSize                   | float        | 1                 |                                                                                                                                                                                 |
| MaxSize                   | float        | 1                 |                                                                                                                                                                                 |
| Alignment                 | Alignment    | -                 | 该对象可以在墙的哪些侧面生成。                                                                                                                                                  |
| SpawnPos                  | SpawnPosType | Wall              |                                                                                                                                                                                 |
| MaxCount                  | int          | 10000             | 每个关卡中该特定对象的最大数量。                                                                                                                                                |
| DepthRange                | Vector2      | "0.0,1.0"         | 对象的精灵深度（最小值，最大值）。值为 0 或更小时，对象渲染在墙的前方；值大于 0 时，对象渲染在墙的后方并带有视差效果。                                                          |
| FadeOutDepth              | float        | 3000              | 对象距离摄像机越远，就越会淡出为关卡背景色。此值是对象达到“最大程度”淡出时的深度。                                                                                              |
| ClusteringAmount          | float        | 0                 | 预制体形成聚簇的倾向。用作柏林噪声值的指数，这些噪声值用于决定对象在特定位置生成的概率。                                                                                        |
| ClusteringGroup           | float        | 0                 | 一个介于 0-1 之间的值，用于确定在判定对象于特定位置生成的概率时从哪个 z 坐标对柏林噪声进行采样。为不同对象使用相同（或相近）的值，意味着这些对象倾向于在同一区域形成聚簇。      |
| RandomOffset              | Vector2      | "0,0"             | 对象从其生成表面算起的随机偏移。                                                                                                                                                |
| AlignWithSurface          | bool         | false             | 是否旋转对象使其与其所生成的墙面保持一致。                                                                                                                                      |
| AllowAtStart              | bool         | true              | 对象是否可以放置在关卡起点附近。                                                                                                                                                |
| AllowAtEnd                | bool         | true              | 对象是否可以放置在关卡终点附近。                                                                                                                                                |
| MinSurfaceWidth           | float        | 0                 | 对象可以生成的图边的最小长度。                                                                                                                                                  |
| RandomRotation            | Vector2      | "0.0,0.0"         | 对象旋转可以变化的幅度（以度为单位的最小值和最大值）。                                                                                                                          |
| SwingAmount               | float        | 0                 | 对象摆动的幅度（以度为单位）。                                                                                                                                                  |
| SwingFrequency            | float        | 0                 | 对象摆动的速度。                                                                                                                                                                |
| ScaleOscillation          | Vector2      | "0.0,0.0"         | 对象在各轴上的缩放振荡幅度。值为 0.5,0.5 会使对象的缩放从 100% 振荡到 150%。                                                                                                    |
| ScaleOscillationFrequency | float        | 0                 | 对象缩放振荡的速度。                                                                                                                                                            |
| Commonness                | float        | 1                 | 对象在关卡中生成的可能性。这是相对于其他对象的常见度的——例如，一个对象的常见度为 1，另一个为 10，意味着后者在关卡中出现的频率是前者的 10 倍。常见度值可以在特定关卡类型上覆盖。 |
| SonarDisruption           | float        | 0                 | 对象对潜艇声呐的干扰程度。                                                                                                                                                      |
| TakeLevelWallDamage       | bool         | false             | 对象是否会受到可损伤关卡墙体的武器/攻击的伤害。                                                                                                                                 |
| HideWhenBroken            | bool         | false             | 对象被摧毁时是否消失？仅在 TakeLevelWallDamage 为 true 时相关。                                                                                                                 |
| Health                    | float        | 100               | 对象的生命值数量。仅在 TakeLevelWallDamage 为 true 时相关。                                                                                                                     |
| SpriteColor               | Color        | "1.0,1.0,1.0,1.0" |                                                                                                                                                                                 |



