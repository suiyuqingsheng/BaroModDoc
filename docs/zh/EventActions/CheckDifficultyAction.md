---
lang: zh
title: "CheckDifficultyAction"
---

# CheckDifficultyAction

Check whether the difficulty of the current level \(or the start/end location of the mission executing the action\) is within some specific range.

## 属性 {#attributes}

| 属性           | 类型                       | 默认值  | 描述                                                                                                                                                                                                                                                                               |
| -------------- | -------------------------- | ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| TargetLocation | CheckLocationAction.Target | Default | Whose difficulty to check. By default, the difficulty of the currently loaded level. MissionStartLocation and MissionEndLocation can only be used in actions executed by a mission, and check the difficulty of the level at the start location or the destination of the mission. |
| MinDifficulty  | float                      | 0       | Minimum difficulty for the check to succeed.                                                                                                                                                                                                                                       |
| MaxDifficulty  | float                      | 100     | Maximum difficulty for the check to succeed.                                                                                                                                                                                                                                       |



