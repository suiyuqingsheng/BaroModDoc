---
lang: zh
title: "CheckMissionAction"
---

# CheckMissionAction

检查特定任务当前是处于激活状态、被选为下一轮任务，还是可用状态。

## 属性 {#attributes}

| 属性              | 类型        | 默认值  | 描述                                                   |
| ----------------- | ----------- | ------- | ------------------------------------------------------ |
| 类型              | MissionType | Current | 任务需要处于当前激活、被选为下一轮还是可用状态。       |
| MissionIdentifier | Identifier  | ""      | 任务的标识符。                                         |
| MissionTag        | Identifier  | ""      | 任务的标签。如果设置了 MissionIdentifier，则忽略此项。 |
| MissionCount      | int         | 1       | 检查成功所需的匹配任务的最小数量。                     |
| MissionState      | int         | -1      | 任务的状态必须等于此值，检查才会成功。                 |



