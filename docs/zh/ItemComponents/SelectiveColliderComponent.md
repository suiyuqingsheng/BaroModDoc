---
lang: zh
title: "SelectiveColliderComponent"
---

# SelectiveColliderComponent


## 属性 {#attributes}

| 属性                                     | 类型         | 默认值 | 描述                                                                                                           |
| ---------------------------------------- | ------------ | ------ | -------------------------------------------------------------------------------------------------------------- |
| SpeciesAllowedToPass                     | Identifier[] | ""     | Allows the specified species to pass through this collider.                                                    |
| ItemTagsAllowedToPass                    | Identifier[] | ""     | Allows items with the specified tags to pass through this collider.                                            |
| AllowPassingIfSelectedByAnotherCharacter | bool         | false  | Allows characters to pass through the collider if they are selected by another character (e.g. grabbing a pet) |
| DisableColliderIfBroken                  | bool         | false  | Disables the selective collider if the item is broken.                                                         |
| DisableColliderIfNotAttached             | bool         | true   | Disables the selective collider if the item is not attached to a wall through a holdable component.            |
| BlockClosestWayPoint                     | bool         | false  | If set to true, blocks the closest waypoint to this item.                                                      |
| ClosestWayPointDistance                  | float        | 300    | The maximum squared distance of a waypoint to be considered close enough for BlockClosestWayPoint.             |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)

