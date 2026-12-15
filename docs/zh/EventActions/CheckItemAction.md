---
lang: zh
title: "CheckItemAction"
---

# CheckItemAction

可用于对物品进行各种检查：是否存在某种类型的物品，
它是否位于特定角色的物品栏或容器中，或者物品上是否满足某些条件。

## 属性 {#attributes}

| 属性                               | 类型       | 默认值 | 描述                                                                                                                  |
| ---------------------------------- | ---------- | ------ | --------------------------------------------------------------------------------------------------------------------- |
| TargetTag                          | Identifier | ""     | 既可以是我们要检查的物品的标签，也可以是包含这些物品的角色/容器。                                                     |
| ItemIdentifiers                    | string     | ""     | 目标物品必须具有这些标识符之一。                                                                                      |
| ItemTags                           | string     | ""     | 目标物品必须至少具有这些标签之一。                                                                                    |
| Amount                             | int        | 1      | 检查成功所需的匹配物品的最小数量。                                                                                    |
| HullTag                            | Identifier | ""     | 可选，目标必须位于其中的船体的标签。                                                                                  |
| ApplyTagToTarget                   | Identifier | ""     | 检查成功时应用于第一个目标的标签。                                                                                    |
| ApplyTagToItem                     | Identifier | ""     | 检查成功时应用于所找到物品的标签。                                                                                    |
| RequireEquipped                    | bool       | false  | 检查成功是否要求物品已装备？                                                                                          |
| RequireWorn                        | bool       | false  | 检查成功是否要求物品已被穿戴？                                                                                        |
| Recursive                          | bool       | true   | 如果启用，物品无需直接位于我们正在检查的容器/角色中，而是可以嵌套在多个容器内（例如角色物品栏中的工具腰带里）。       |
| ItemContainerIndex                 | int        | -1     | 可用于要求物品位于目标容器的特定 ItemContainer 中。例如，制造机的输入槽位（制造机的第一个 ItemContainer，索引为 0）。 |
| RequiredConditionalMatchPercentage | float      | 100    | 条件需要匹配多少百分比的目标，检查才能成功？                                                                          |
| CompareToInitialAmount             | bool       | false  | 启用后，匹配物品的数量会与回合开始时匹配物品的数量进行比较。仅当设置了 RequiredConditionalMatchPercentage 时有效。    |



