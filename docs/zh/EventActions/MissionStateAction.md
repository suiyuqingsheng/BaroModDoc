---
lang: zh
title: "MissionStateAction"
---

# MissionStateAction

更改任务的状态。状态的使用方式取决于任务类型。

## 属性 {#attributes}

| 属性              | 类型          | 默认值 | 描述                                                             |
| ----------------- | ------------- | ------ | ---------------------------------------------------------------- |
| MissionIdentifier | Identifier    | ""     | 要更改其状态的任务的标识符。留空则仅设置触发父事件的任务的状态。 |
| Operation         | OperationType | Set    | 要对任务状态执行的操作。                                         |
| State             | int           | 0      | 要应用于任务状态的值。                                           |
| ForceFailure      | bool          | false  | 如果设为 true，任务将被强制失败，且没有重试的机会。              |
| ForceRetry        | bool          | false  | 如果设为 true，即使任务已完成也会被强制重试。                    |



