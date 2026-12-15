---
lang: zh
title: "CheckConnectionAction"
---

# CheckConnectionAction

检查物品的特定连接是否已接到特定类型的连接上。

## 属性 {#attributes}

| 属性                | 类型       | 默认值 | 描述                                                                     |
| ------------------- | ---------- | ------ | ------------------------------------------------------------------------ |
| ItemTag             | Identifier | ""     | 要检查的物品的标签。                                                     |
| ConnectionName      | Identifier | ""     | 要在目标物品上检查的连接的名称。                                         |
| ConnectedItemTag    | Identifier | ""     | 该连接必须接到的物品的标签。如果省略，则连接接到什么物品都无所谓。       |
| OtherConnectionName | Identifier | ""     | 该连接必须接到的另一个连接的名称。如果省略，则连接接到什么对象都无所谓。 |
| MinAmount           | int        | 1      | 检查成功所需的匹配连接的最小数量。                                       |



