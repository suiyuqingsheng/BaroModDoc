---
lang: zh
title: "CountTargetsAction"
---

# CountTargetsAction

检查匹配某些特定条件的实体数量是否至少/至多为某个数量。

## 属性 {#attributes}

| 属性                          | 类型       | 默认值 | 描述                                                                                                                                                                                                                                           |
| ----------------------------- | ---------- | ------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| TargetTag                     | Identifier | ""     | 要检查的实体的标签。                                                                                                                                                                                                                           |
| SecondRequiredTargetTag       | Identifier | ""     | 可选的第二个标签。当目标必须具有两个不同标签时可以使用。                                                                                                                                                                                       |
| HullTag                       | Identifier | ""     | 目标必须位于其内部的船体的可选标签。                                                                                                                                                                                                           |
| MinAmount                     | int        | -1     | 检查成功所需的匹配实体最小数量。如果省略或为负数，则没有最小数量限制。                                                                                                                                                                         |
| MaxAmount                     | int        | -1     | 检查成功所需的匹配实体最大数量。如果省略或为负数，则没有最大数量限制。                                                                                                                                                                         |
| CompareToTarget               | Identifier | ""     | 用于比较目标数量的其他实体的标签。例如，你可以将标记为 "discoveredhull" 的实体数量与标记为 "anyhull" 的实体数量进行比较。相对于其他实体所需的最小/最大实体数量百分比通过 MinPercentageRelativeToTarget 和 MaxPercentageRelativeToTarget 配置。 |
| MinPercentageRelativeToTarget | float      | -1.0   | 目标的最小数量，以标记为 CompareToTarget 的实体数量的百分比表示。例如，你可以将标记为 "discoveredhull" 的实体数量与标记为 "anyhull" 的实体数量进行比较，以要求 50% 的船体已被发现。                                                            |
| MaxPercentageRelativeToTarget | float      | -1.0   | 目标的最大数量，以标记为 CompareToTarget 的实体数量的百分比表示。例如，你可以将标记为 "floodedhull" 的实体数量与标记为 "anyhull" 的实体数量进行比较，以要求少于 50% 的船体被淹没。                                                             |



