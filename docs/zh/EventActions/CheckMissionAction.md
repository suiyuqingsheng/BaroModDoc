---
lang: zh
title: "CheckMissionAction"
---

# CheckMissionAction

Check whether a specific mission is currently active, selected for the next round or available.

## 属性 {#attributes}

| 属性              | 类型        | 默认值  | 描述                                                                                    |
| ----------------- | ----------- | ------- | --------------------------------------------------------------------------------------- |
| 类型              | MissionType | Current | Does the mission need to be currently active, selected for the next round or available. |
| MissionIdentifier | Identifier  | ""      | Identifier of the mission.                                                              |
| MissionTag        | Identifier  | ""      | Tag of the mission. Ignored if MissionIdentifier is set.                                |
| MissionCount      | int         | 1       | Minimum number of matching missions for the check to succeed.                           |
| MissionState      | int         | -1      | The state of the mission must be equal to this value for the check to succeed.          |



