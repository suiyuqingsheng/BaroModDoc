---
lang: zh
title: "RelatedItem"
---

# RelatedItem
被多种功能用于定义物品之间不同类型的关系：例如角色与某个物品交互时必须装备哪个物品、哪些物品可以放入容器，或者状态效果的目标必须拥有哪种物品才能执行该效果。


## 属性 {#attributes}

| 属性                 | 类型       | 默认值 | 描述                                                                                                                                                        |
| -------------------- | ---------- | ------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| ExcludeBroken        | bool       | true   | 是否应排除损坏（耐久为 0）的物品？                                                                                                                          |
| RequireEmpty         | bool       | false  | 是否只将空的物品栏视为有效？可用于例如让物品在其内部没有任何东西时执行某个动作。                                                                            |
| ExcludeFullCondition | bool       | false  | 是否应排除满耐久（100%）的物品？                                                                                                                            |
| AllowVariants        | bool       | true   | 物品变体是否被视为有效？                                                                                                                                    |
| Rotation             | float      | 0      | 仅当用于 ItemContainer 的 Containable 定义时有效。<br/>可用于覆盖容器中特定物品的旋转。                                                                     |
| SetActive            | bool       | false  | 仅当用于 ItemContainer 的 Containable 定义时有效。<br/>可用于强制特定物品在容器内保持激活状态（例如挂在枪上的手电筒）。                                     |
| Msg                  | Identifier | ""     | 仅对 ItemComponent 的 RequiredItems 有效。未找到所需物品时显示的消息的本地化标签（例如关于缺少弹药或燃料的通知）。                                          |
| Optional             | bool       | false  | 仅对 ItemComponent 的 RequiredItems 有效。可用于将需求设为可选，<br/>意味着你不需要拥有该物品就能与某物交互，但拥有它仍可能影响交互效果（例如用撬棍撬门）。 |
| IgnoreInEditor       | bool       | false  | 仅对 ItemComponent 的 RequiredItems 有效。可用于在潜艇编辑器中忽略该需求，<br/>便于例如重新连接需要某种特殊工具才能重新布线的设备。                         |
| MatchOnEmpty         | bool       | false  | 是否将空的物品栏视为有效？可用于例如在物品内部有特定物品或什么都没有时执行某个动作。                                                                        |
| TargetSlot           | int        | -1     | 以 Contained 物品为目标时，目标必须处于的槽位索引                                                                                                           |
| Hide                 | bool       | false  | 仅当用于 ItemContainer 的 Containable 定义时有效。<br/>只在 ItemContainer.hideItems 为 false 时有效。不会覆盖该值。                                         |
| ItemPos              | Vector2?   | Zero   | 覆盖 ItemContainer 中定义的位置。仅当用于 ItemContainer 的 Containable 定义时有效。                                                                         |


