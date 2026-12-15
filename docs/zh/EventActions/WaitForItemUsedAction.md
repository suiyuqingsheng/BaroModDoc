---
lang: zh
title: "WaitForItemUsedAction"
---

# WaitForItemUsedAction

等待某个物品被使用后，再继续执行事件。

## 属性 {#attributes}

| 属性                  | 类型       | 默认值 | 描述                                                                                                                     |
| --------------------- | ---------- | ------ | ------------------------------------------------------------------------------------------------------------------------ |
| ItemTag               | Identifier | ""     | 必须被使用的物品的标签。注意，该物品需要由事件打上标签——这并非指可在潜艇编辑器中为单个物品设置的标签。                   |
| UserTag               | Identifier | ""     | 必须使用该物品的角色的标签。如果存在多个匹配的角色，只要其中任意一个使用了该物品即可。如果为空，则谁使用该物品都无所谓。 |
| TargetItemComponent   | Identifier | ""     | 角色必须使用的 ItemComponent 的名称。如果为空，角色会尝试使用所有组件。                                                  |
| ApplyTagToItem        | Identifier | ""     | 可选，物品被使用时应用于目标物品的标签。                                                                                 |
| ApplyTagToUser        | Identifier | ""     | 可选，目标物品被使用时应用于使用者的标签。                                                                               |
| ApplyTagToHull        | Identifier | ""     | 可选，物品被使用时应用于目标物品所在船体的标签。                                                                         |
| ApplyTagToLinkedHulls | Identifier | ""     | 可选，物品被使用时应用于目标物品所在船体及其连接的所有船体的标签。                                                       |
| RequiredUseCount      | int        | 1      | 物品需要被使用的次数。默认为 1。                                                                                         |



