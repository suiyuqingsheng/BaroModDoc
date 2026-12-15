---
lang: zh
title: "SelectiveColliderComponent"
---

# SelectiveColliderComponent


## 属性 {#attributes}

| 属性                                     | 类型         | 默认值 | 描述                                                              |
| ---------------------------------------- | ------------ | ------ | ----------------------------------------------------------------- |
| SpeciesAllowedToPass                     | Identifier[] | ""     | 允许指定的物种穿过此碰撞体。                                      |
| ItemTagsAllowedToPass                    | Identifier[] | ""     | 允许具有指定标签的物品穿过此碰撞体。                              |
| AllowPassingIfSelectedByAnotherCharacter | bool         | false  | 如果角色被另一个角色选中（例如抓住宠物），则允许其穿过碰撞体      |
| DisableColliderIfBroken                  | bool         | false  | 若物品损坏，则禁用选择性碰撞体。                                  |
| DisableColliderIfNotAttached             | bool         | true   | 若物品未通过可持有组件附着在墙上，则禁用选择性碰撞体。            |
| BlockClosestWayPoint                     | bool         | false  | 若设为 true，则阻挡距此物品最近的路径点。                         |
| ClosestWayPointDistance                  | float        | 300    | 路径点被视为足够接近（用于 BlockClosestWayPoint）的最大平方距离。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)

