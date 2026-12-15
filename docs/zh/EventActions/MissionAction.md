---
lang: zh
title: "MissionAction"
---

# MissionAction

在附近的关卡或地点解锁一个任务。

## 属性 {#attributes}

| 属性                           | 类型         | 默认值   | 描述                                                                                                                                                                                    |
| ------------------------------ | ------------ | -------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| MissionIdentifier              | Identifier   | ""       | 要解锁的任务的标识符。                                                                                                                                                                  |
| MissionTag                     | Identifier   | ""       | 要解锁的任务的标签。如果有多个任务具有该标签，则随机选择其中一个。                                                                                                                      |
| TargetLocation                 | Target       | Default  |                                                                                                                                                                                         |
| RequiredFaction                | Identifier   | ""       | 该任务只能在被此阵营占领的地点解锁。                                                                                                                                                    |
| AllowedBiomes                  | Identifier[] | ""       | 该任务只能在位于指定生物群系中的地点解锁。                                                                                                                                              |
| MinLocationDistance            | int          | 0        | 从当前地点到解锁该任务的地点之间的最小距离（1 = 地点之间的一条路径）。                                                                                                                  |
| MaxLocationDistance            | int          | MaxValue | 从当前地点到解锁该任务的地点之间的最大距离（1 = 地点之间的一条路径）。默认无限制。如果启用了 CreateLocationIfNotFound，且在此距离内找不到或无法创建任何地点，则作为最后手段忽略该限制。 |
| UnlockFurtherOnMap             | bool         | true     | 如果为 true，则该任务必须在战役地图上更靠后的地点解锁。                                                                                                                                 |
| MarkLocationAsDiscovered       | bool         | true     | 仅当启用 UnlockFurtherOnMap 时相关。如果为 true，该地点将被标记为已发现，并会在战役地图上变为可见，即使它被战争迷雾隐藏。                                                               |
| CreateLocationIfNotFound       | bool         | false    | 如果为 true，当找不到合适的地点时，会在地图上强制生成一个地点。                                                                                                                         |
| UnlockInitialMission           | bool         | true     | 如果创建了地点，游戏是否应尝试解锁该地点的初始任务？                                                                                                                                    |
| CreateUnlockNotification       | bool         | true     | 解锁任务时，是否弹出“任务已解锁”通知？                                                                                                                                                  |
| DisallowBiomeGates             | bool         | false    | 该任务只能在不是生物群系关口的地点解锁。                                                                                                                                                |
| MinLevelDifficulty             | float        | 0        | 该任务只能在难度等于或高于此值的地点解锁。                                                                                                                                              |
| MaxLevelDifficulty             | float        | MaxValue | 该任务只能在难度等于或低于此值的地点解锁。                                                                                                                                              |
| MinMapPosition                 | float        | 0        | 该任务只能在战役地图上至少深入到此位置的地点解锁，该位置以地图宽度的百分比表示。0.16 表示该任务最早可以放置在寒冷洞穴的末尾（共有 6 个生物群系，因此为 1/6）。                          |
| MaxMapPosition                 | float        | 1        | 该任务只能在战役地图上至多深入到此位置的地点解锁，该位置以地图宽度的百分比表示。0.16 表示该任务必须放置在寒冷洞穴中（共有 6 个生物群系，因此为 1/6）。                                  |
| UnlockInLevelLeadingToLocation | bool         | false    | 如果启用，该任务将在通向所选地点的关卡中解锁，而不是在该地点本身或从该地点引出的关卡中解锁。                                                                                            |
| ExpireAfter                    | int          | -1       | 当设置为正值时，如果任务尚未有时间限制，则经过所输入的世界步数后任务将过期。过期时不会应用任何失败条件。当任务在玩家当前地点可用或正在被游玩时，不计入步数。                            |



