---
lang: zh
title: "CheckAfflictionAction"
---

# CheckAfflictionAction

检查目标是否具有特定的病痛。

## 属性 {#attributes}

| 属性                 | 类型       | 默认值 | 描述                                                                                                           |
| -------------------- | ---------- | ------ | -------------------------------------------------------------------------------------------------------------- |
| Identifier           | Identifier | ""     | 病痛的标识符。                                                                                                 |
| TargetTag            | Identifier | ""     | 要检查的角色的标签。                                                                                           |
| SourceCharacter      | Identifier | ""     | 指向造成该病痛的角色的标签。可用于要求该病痛必须由特定角色造成。                                               |
| TargetLimb           | LimbType   | None   | 仅检查指定肢体类型上的病痛。                                                                                   |
| AllowLimbAfflictions | bool       | true   | 设为 false 时，在未检查特定肢体的情况下会忽略特定于肢体的病痛。                                                |
| MinStrength          | float      | 0      | 病痛的最低强度。如果为 0，则病痛的强度必须大于 0（= 病痛必须存在）。如果大于 0，则病痛强度必须等于或大于此值。 |



