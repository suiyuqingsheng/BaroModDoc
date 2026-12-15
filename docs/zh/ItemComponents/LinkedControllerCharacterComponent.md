---
lang: zh
title: "LinkedControllerCharacterComponent"
---

# LinkedControllerCharacterComponent


## 属性 {#attributes}

| 属性                         | 类型  | 默认值 | 描述                                                                                                                                                                                                                           |
| ---------------------------- | ----- | ------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| MaxDeconstructTimeMultiplier | float | 0.5    | Lower limit of the deconstruction time reduction caused by the character missing limbs. For example, 0.25 means missing limbs can reduce the time to 25% at most. Doesn't limit the character's own DeconstructTimeMultiplier. |
| RemoveItemIfCharacterNull    | bool  | true   | Should this item be removed if the linked character is null?                                                                                                                                                                   |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)

