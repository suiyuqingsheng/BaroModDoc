---
lang: zh
title: "Jobs"
---

# Jobs
<sup>相关文件： [[Shared:JobsFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/JobsFile.cs) [[Shared:JobPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Jobs/JobPrefab.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 是



## 子元素 {#child-elements}
- `itemset`
- `skills`
- `autonomousobjectives`
- `appropriateobjectives`
- `jobicon`
- `jobiconsmall`


## 属性 {#attributes}

| 属性                  | 类型                         | 默认值    | 描述                                                                                                       |
| --------------------- | ---------------------------- | --------- | ---------------------------------------------------------------------------------------------------------- |
| UIColor               | Color                        | "1,1,1,1" |                                                                                                            |
| IdleBehavior          | AIObjectiveIdle.BehaviorType | Passive   | 角色空闲（未执行任何特定任务）时应如何表现？                                                               |
| OnlyJobSpecificDialog | bool                         | false     | 角色是可以说任意随机台词，还是只能说专门为该职业准备的台词？                                               |
| InitialCount          | int                          | 0         | 在单人战役中玩家初始船员里此类角色的数量。                                                                 |
| CampaignSetupUIOrder  | int                          | 10        | 决定角色在战役设置界面中的顺序。                                                                           |
| AllowAlways           | bool                         | false     | 如果设为 true，选择此职业作为首选职业的客户端将获得该职业，无论最大数量或潜艇中的出生点数量如何。          |
| MaxNumber             | int                          | 100       | 可以拥有该职业的船员数量（例如仅一名船长等）。                                                             |
| MinNumber             | int                          | 0         | 必须拥有该职业的船员数量。也就是说，如果要求一名船长，即使所有玩家都将船长设为最低偏好，也会选出一名船长。 |
| MinKarma              | float                        | 0         | 玩家被分配该职业所需的最低业力值。                                                                         |
| PriceMultiplier       | float                        | 1         | 在前哨站雇佣该角色时基础雇佣费用的乘数。                                                                   |
| VitalityModifier      | float                        | 0         | 角色的活力相对默认值的增加/减少量（例如，如果默认活力为 100，则 10 = 总活力 110。）。                      |
| HiddenJob             | bool                         | false     | 隐藏职业无法由玩家选择，但可供例如前哨站 NPC 使用。                                                        |



