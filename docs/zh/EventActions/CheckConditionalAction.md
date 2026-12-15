---
lang: zh
title: "CheckConditionalAction"
---

# CheckConditionalAction

检查是否满足任意条件。条件的工作方式与 StatusEffects 中的相同。

## 属性 {#attributes}

| 属性                  | 类型                                    | 默认值 | 描述                                                                 |
| --------------------- | --------------------------------------- | ------ | -------------------------------------------------------------------- |
| TargetTag             | Identifier                              | ""     | 要检查的目标的标签。                                                 |
| LogicalOperator       | PropertyConditional.LogicalOperatorType | Or     | 是需要满足所有条件，还是只要至少满足一个即可？仅在有多个条件时有效。 |
| ApplyTagToLinkedHulls | Identifier                              | ""     | 检查成功时，应用于目标当前所在船体以及与其相连的所有船体的标签。     |
| ApplyTagToHull        | Identifier                              | ""     | 检查成功时，应用于目标当前所在船体的标签。                           |
| ApplyTagToTarget      | Identifier                              | ""     | 检查成功时，应用于目标（如果有多个目标，则为所有目标）的标签。       |
| FailIfTargetNotFound  | bool                                    | true   | 如果找不到与指定标签匹配的目标，检查是否应失败？                     |



