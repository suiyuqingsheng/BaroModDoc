---
lang: zh
title: "AfflictionAction"
---

# AfflictionAction

为特定角色施加一种病痛。

## 属性 {#attributes}

| 属性                  | 类型       | 默认值 | 描述                                             |
| --------------------- | ---------- | ------ | ------------------------------------------------ |
| Affliction            | Identifier | ""     | 病痛的标识符。                                   |
| Strength              | float      | 0      | 病痛的强度。                                     |
| LimbType              | LimbType   | None   | 施加病痛的肢体类型。仅当病痛是特定于肢体时有效。 |
| TargetTag             | Identifier | ""     | 施加病痛的角色标签。                             |
| MultiplyByMaxVitality | bool       | false  | 强度是否应乘以目标的最大生命力？                 |



