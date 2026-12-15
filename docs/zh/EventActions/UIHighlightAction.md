---
lang: zh
title: "UIHighlightAction"
---

# UIHighlightAction

高亮显示某种 UI 元素。通常用于教程。

## 属性 {#attributes}

| 属性              | 类型          | 默认值    | 描述                                                                                                     |
| ----------------- | ------------- | --------- | -------------------------------------------------------------------------------------------------------- |
| Id                | ElementId     | None      | 一个任意标识符，必须与 UI 元素的 userdata 匹配。元素的 userdata 是硬编码的，因此此选项通常供开发者使用。 |
| EntityIdentifier  | Identifier    | ""        | 如果元素的 userdata 是实体或实体预制体，则其标识符必须与此值匹配。                                       |
| OrderCategory     | OrderCategory | Emergency | 如果元素的 userdata 是命令类别，则必须与此值匹配。                                                       |
| OrderIdentifier   | Identifier    | ""        | 如果元素的 userdata 是命令，则其标识符必须与此值匹配。                                                   |
| OrderOption       | Identifier    | ""        | 如果元素的 userdata 是带选项的命令，则必须与此值匹配。                                                   |
| OrderTargetTag    | Identifier    | ""        | 如果元素的 userdata 是命令，则该命令的目标必须是带有此标签的实体。                                       |
| Bounce            | bool          | true      | 除了高亮之外，元素是否还应上下弹跳。                                                                     |
| HighlightMultiple | bool          | false     | 该动作是只高亮找到的第一个匹配元素，还是高亮所有匹配元素？                                               |



