---
lang: zh
title: "WaitForItemFabricatedAction"
---

# WaitForItemFabricatedAction

等待某个物品被制造后，再继续执行事件。

## 属性 {#attributes}

| 属性           | 类型       | 默认值 | 描述                                                       |
| -------------- | ---------- | ------ | ---------------------------------------------------------- |
| CharacterTag   | Identifier | ""     | 必须制造该物品的角色的标签。如果为空，则由谁制造都无所谓。 |
| ItemIdentifier | Identifier | ""     | 必须制造的物品的标识符。如果设置了 ItemTag，则可选。       |
| ItemTag        | Identifier | ""     | 必须制造的物品的标签。如果设置了 ItemIdentifier，则可选。  |
| Amount         | int        | 1      | 需要制造的物品数量。                                       |
| ApplyTagToItem | Identifier | ""     | 应用于所制造物品的标签。                                   |



