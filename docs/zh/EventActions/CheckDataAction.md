---
lang: zh
title: "CheckDataAction"
---

# CheckDataAction

可用于检查通过 SetDataAction 设置的任意战役元数据。

## 属性 {#attributes}

| 属性                 | 类型       | 默认值 | 描述                                                                                                                                                  |
| -------------------- | ---------- | ------ | ----------------------------------------------------------------------------------------------------------------------------------------------------- |
| Identifier           | Identifier | ""     | 要检查的数据的标识符。                                                                                                                                |
| 条件                 | string     | ""     | 检查成功必须满足的条件。使用与条件判断相同的格式（例如 "gt 5.2"、"true"、"lt 10"）。                                                                  |
| ForceString          | bool       | false  | 强制比较使用字符串，而不是先尝试将其解析为布尔值或浮点数。如果你确定该值是字符串，请使用此项。                                                        |
| CheckAgainstMetadata | bool       | false  | 改为与按标识符指定的元数据进行比较，而不是与常量值比较。这意味着例如你可以检查 "progress_of_some_event" 的值是否大于 "progress_of_some_other_event"。 |



