---
lang: zh
title: "EntitySpawnerComponent"
---

# EntitySpawnerComponent


## 属性 {#attributes}

| 属性                              | 类型      | 默认值    | 描述                                                                                   |
| --------------------------------- | --------- | --------- | -------------------------------------------------------------------------------------- |
| ItemIdentifier                    | string?   | ""        | 要生成的物品的标识符，若设置了 SpeciesName 则不起作用。用逗号分隔可随机生成多个物品。  |
| SpeciesName                       | string?   | ""        | 要生成的生物的种类名称，若设置了 ItemIdentifier 则优先。用逗号分隔可随机生成多个生物。 |
| OnlySpawnWhenCrewInRange          | bool      | true      | 仅当船员位于特定区域内时才生成                                                         |
| CrewAreaShape                     | AreaShape | Rectangle | 船员需要停留的区域的形状                                                               |
| CrewAreaBounds                    | Vector2   | "500,500" | 船员需要停留的矩形的尺寸。若 CrewAreaShape 设为 Circle 则不起作用                      |
| CrewAreaRadius                    | float     | 500       | 生成物体的圆形半径。若 CrewAreaShape 设为 Rectangle 则不起作用                         |
| CrewAreaOffset                    | Vector2   | "0,0"     | 船员区域相对于物品中心的偏移量                                                         |
| SpawnAreaShape                    | AreaShape | Rectangle | 生成敌人或物品的区域的形状                                                             |
| SpawnAreaBounds                   | Vector2   | "500,500" | 将生成物品或生物的矩形的尺寸。若 SpawnAreaShape 设为 Circle 则不起作用                 |
| SpawnAreaRadius                   | float     | 500       | 将生成物品或生物的圆形半径。若 SpawnAreaShape 设为 Rectangle 则不起作用                |
| SpawnAreaOffset                   | Vector2   | "0,0"     | 生成区域相对于物品中心的偏移量                                                         |
| SpawnTimerRange                   | Vector2   | "10,40"   | 每次生成尝试之间的时间范围（以秒为单位）。将两者都设为负值可禁用自动生成。             |
| SpawnAmountRange                  | Vector2   | "1,3"     | 单次尝试中生成物品或生物的最小和最大数量                                               |
| MaximumAmount                     | int       | 8         | 可生成物品或生物的总最大数量。0 = 不受限制。                                           |
| MaximumAmountInArea               | int       | 8         | 生成区域内的物品或生物数量达到此值后将阻止继续生成物品或生物。0 = 不受限制。           |
| MaximumAmountRangePadding         | float     | 500       | 用此值膨胀圆形或矩形，以扩大计入可生成物品或敌人最大数量的区域                         |
| CanSpawn                          | bool      | true      |                                                                                        |
| PreloadCharacter                  | bool      | false     |                                                                                        |
| AffectedByPvPSpawnMonstersSetting | bool      | false     | 在 PvP 模式下，“生成怪物”设置是否应影响此物品？                                        |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item nameidentifier="ruinvent" identifier="ruinvent" width="128" height="192" texturescale="0.5,0.5" scale="0.5" category="Alien" subcategory="devices">
  <EntitySpawnerComponent />
  [...]
</Item>
```

