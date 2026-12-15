---
lang: zh
title: "LayerAction"
---

# LayerAction

Enable or disable a specific layer in a specific submarine.

## 属性 {#attributes}

| 属性               | 类型              | 默认值 | 描述                                                                                           |
| ------------------ | ----------------- | ------ | ---------------------------------------------------------------------------------------------- |
| Layer              | Identifier        | ""     | Which layer to enable/disable. Use "All" to apply it to all layers.                            |
| Enabled            | bool              | false  | Whether to enable or disable the layer.                                                        |
| ShakeAmount        | float             | 0      | Makes the layer shake if set to a value.                                                       |
| Acceleration       | Vector2           | "0,0"  | Makes the layer accelerate every frame with specified amount.                                  |
| SubmarineType      | TagAction.SubType | Any    | The type of submatine to enable or disable the layer in.                                       |
| ContinueIfNotFound | bool              | true   | Should the action continue if it can't find the specified layer in the specified submarine(s). |



