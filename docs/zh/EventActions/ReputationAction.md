---
lang: zh
title: "ReputationAction"
---

# ReputationAction

将船员的声望调整某个数值。

## 属性 {#attributes}

| 属性       | 类型           | 默认值   | 描述                                                                    |
| ---------- | -------------- | -------- | ----------------------------------------------------------------------- |
| Increase   | float          | 0        | 要增加或减少的声望数量。                                                |
| Min        | float          | MinValue | 在增加/减少指定数量后，声望会被限制为不高于此值。                       |
| Max        | float          | MaxValue | 在增加/减少指定数量后，声望会被限制为不低于此值。                       |
| Identifier | Identifier     | ""       | 要调整其声望的阵营标识符。如果 TargetType 设置为 Location，则忽略此项。 |
| TargetType | ReputationType | None     | 你是想调整特定阵营的声望，还是控制当前地点的阵营的声望？                |



