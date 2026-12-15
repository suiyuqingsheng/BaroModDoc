---
lang: zh
title: "LinkedControllerCharacterComponent"
---

# LinkedControllerCharacterComponent


## 属性 {#attributes}

| 属性                         | 类型  | 默认值 | 描述                                                                                                                                 |
| ---------------------------- | ----- | ------ | ------------------------------------------------------------------------------------------------------------------------------------ |
| MaxDeconstructTimeMultiplier | float | 0.5    | 因角色缺少肢体而导致的拆解时间缩减的下限。例如 0.25 表示缺少肢体最多可将时间缩减至 25%。不限制角色自身的 DeconstructTimeMultiplier。 |
| RemoveItemIfCharacterNull    | bool  | true   | 如果关联的角色为 null，是否应移除此物品？                                                                                            |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)

