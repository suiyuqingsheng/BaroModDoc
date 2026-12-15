---
lang: zh
title: "ForceSayAction"
---

# ForceSayAction

强制实体在聊天中说出消息。

## 属性 {#attributes}

| 属性                 | 类型       | 默认值 | 描述                                                                   |
| -------------------- | ---------- | ------ | ---------------------------------------------------------------------- |
| TargetTag            | Identifier | ""     | 应说出该消息的实体的标签。                                             |
| Message              | string     | ""     | 实体应说出的消息。可以是文本本身，也可以是指向文本文件中某一行的标签。 |
| SayInRadio           | bool       | false  | 实体说出的消息是否应通过无线电发送？                                   |
| RemoveQuotes         | bool       | true   | 是否应去除消息中的任何引号字符？                                       |
| RemoveSquareBrackets | bool       | true   | 是否应去除聊天消息中方括号之间的所有文本（包括方括号本身）？           |



