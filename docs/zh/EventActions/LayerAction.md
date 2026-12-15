---
lang: zh
title: "LayerAction"
---

# LayerAction

启用或禁用特定潜艇中的特定图层。

## 属性 {#attributes}

| 属性               | 类型              | 默认值 | 描述                                                   |
| ------------------ | ----------------- | ------ | ------------------------------------------------------ |
| Layer              | Identifier        | ""     | 要启用/禁用的图层。使用 "All" 可将其应用于所有图层。   |
| Enabled            | bool              | false  | 是启用还是禁用该图层。                                 |
| ShakeAmount        | float             | 0      | 如果设置为某个值，则使图层震动。                       |
| Acceleration       | Vector2           | "0,0"  | 使图层每帧以指定量加速。                               |
| SubmarineType      | TagAction.SubType | Any    | 要在哪种类型的潜艇中启用或禁用该图层。                 |
| ContinueIfNotFound | bool              | true   | 如果在指定潜艇中找不到指定图层，该动作是否应继续执行。 |



