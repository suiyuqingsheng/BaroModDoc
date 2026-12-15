---
lang: zh
title: "CheckOrderAction"
---

# CheckOrderAction

检查特定角色是否已被下达特定命令。

## 属性 {#attributes}

| 属性            | 类型          | 默认值 | 描述                                                                                           |
| --------------- | ------------- | ------ | ---------------------------------------------------------------------------------------------- |
| TargetTag       | Identifier    | ""     | 要检查的角色的标签。                                                                           |
| OrderIdentifier | Identifier    | ""     | 目标角色必须拥有的命令的标识符。                                                               |
| OrderOption     | Identifier    | ""     | 命令必须选中的选项。如果命令有多个选项（例如开启或关闭反应堆）。                               |
| OrderTargetTag  | Identifier    | ""     | 命令必须以之为目标的实体的标签。仅对可以以特定实体为目标的命令有效（例如操作特定炮塔的命令）。 |
| Priority        | OrderPriority | Any    | 命令是否需要具有最高优先级，还是任何优先级都可以？                                             |



