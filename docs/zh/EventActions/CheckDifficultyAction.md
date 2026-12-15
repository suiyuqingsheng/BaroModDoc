---
lang: zh
title: "CheckDifficultyAction"
---

# CheckDifficultyAction

检查当前关卡的难度（或执行该动作的任务的起点/终点地点的难度）是否在某个特定范围内。

## 属性 {#attributes}

| 属性           | 类型                       | 默认值  | 描述                                                                                                                                                            |
| -------------- | -------------------------- | ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| TargetLocation | CheckLocationAction.Target | Default | 要检查谁的难度。默认检查当前加载关卡的难度。MissionStartLocation 和 MissionEndLocation 只能用于由任务执行的动作中，分别检查任务起点地点或目的地地点的关卡难度。 |
| MinDifficulty  | float                      | 0       | 检查成功所需的最低难度。                                                                                                                                        |
| MaxDifficulty  | float                      | 100     | 检查成功所需的最高难度。                                                                                                                                        |



