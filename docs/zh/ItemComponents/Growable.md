---
lang: zh
title: "Growable"
---

# Growable


## 属性 {#attributes}

| 属性                                           | 类型    | 默认值               | 描述                                                                                                                             |
| ---------------------------------------------- | ------- | -------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| GrowthInterval                                 | float   | 10                   | 植物检查是否应该生长的间隔时间（秒）。                                                                                           |
| ProductInterval                                | float   | 10                   | 植物检查是否应该产出某物的间隔时间（秒）。                                                                                       |
| Health                                         | float   | 100                  | 当前生命值。                                                                                                                     |
| BaseHealth                                     | float   | 100                  | 植物的基础最大生命值，与藤蔓数量无关。                                                                                           |
| HealthPerVine                                  | float   | 12                   | 每根藤蔓在基础生命值之上为植物增加的最大生命值。                                                                                 |
| OptimalHealthRecovery                          | float   | 0.25                 | 当不存在任何问题时，植物每秒恢复的生命值。                                                                                       |
| SalinityEffect                                 | float   | -0.35                | 盐度对植物产生的影响类型。负数表示伤害。                                                                                         |
| SaltAbsorption                                 | float   | 0.005                | 每秒吸收（消耗、蒸发或以其他方式消失）的盐量。                                                                                   |
| TooDryThreshold                                | float   | 0.2                  | 低于此相对水位（0-1）时植物会受到干旱伤害。                                                                                      |
| DrynessDamage                                  | float   | 0.05                 | 植物过于干燥时每秒受到的伤害。                                                                                                   |
| OverwaterThreshold                             | float   | 1                    | 高于此相对水位（0-1）时植物会受到浇水过多的伤害。                                                                                |
| OverwaterDamage                                | float   | 0.05                 | 植物浇水过多时每秒受到的伤害。                                                                                                   |
| WaterUsedPerVine                               | float   | 0.0015               | 植物的每根藤蔓每秒消耗的水量。                                                                                                   |
| UnderfertilizedThreshold                       | float   | 0.1                  | 低于此相对肥料水平（0-1）时植物会因施肥不足而受到伤害。                                                                          |
| UnderfertilizedDamage                          | float   | 0.05                 | 植物施肥不足时每秒受到的伤害。                                                                                                   |
| OverfertilizedThreshold                        | float   | 1                    | 高于此相对肥料水平（0-1）时植物会因施肥过多而受到伤害。                                                                          |
| OverfertilizedDamage                           | float   | 0.05                 | 植物施肥过多时每秒受到的伤害。                                                                                                   |
| FertilizerUsedPerVine                          | float   | 0.0008               | 植物的每根藤蔓每秒消耗的肥料量。                                                                                                 |
| OxygenPerVine                                  | float   | 15                   | 植物的每根藤蔓每秒为船体提供的氧气量。                                                                                           |
| MinimumPlanterSize                             | int     | 1                    | 该植物所需的最小种植器槽位尺寸。以整数递增，1 相当于小型种植器的槽位。                                                           |
| SeedSpawnChance                                | float   | 0.01                 | 每个生长周期产出种子物品的百分比几率（由种植器决定）。0.01 表示 1% 的几率。原版植物中未使用。                                    |
| ProductSpawnChance                             | float   | 0.01                 | 每个生长周期产出产物物品的频率（由种植器决定）。0.01 表示 1% 的几率。                                                            |
| MutationProbability                            | float   | 0.5                  | 完全未使用的属性，在首次设计阶段添加，但由于首次设计过于复杂而从未使用，现在已被模组使用，因此无法移除。                         |
| FlowerTint                                     | Color   | "1.0,1.0,1.0,1.0"    | 花朵的颜色。                                                                                                                     |
| FlowerQuantity                                 | int     | 3                    | 绘制的花朵数量。                                                                                                                 |
| BaseFlowerScale                                | float   | 0.25                 | 花朵精灵的尺寸。                                                                                                                 |
| BaseLeafScale                                  | float   | 0.5                  | 叶片精灵的尺寸。                                                                                                                 |
| MinFlowerScale                                 | float   | 0.5                  | 花朵精灵的最小尺寸。                                                                                                             |
| MaxFlowerScale                                 | float   | 1                    | 花朵精灵的最大尺寸。                                                                                                             |
| MinLeafScale                                   | float   | 0.5                  | 叶片精灵的最小尺寸。                                                                                                             |
| MaxLeafScale                                   | float   | 1                    | 叶片精灵的最大尺寸。                                                                                                             |
| MinFlowerRotation                              | float   | 0                    | 花朵精灵的最小旋转角度（度）。                                                                                                   |
| MaxFlowerRotation                              | float   | 360                  | 花朵精灵的最大旋转角度（度）。                                                                                                   |
| MinLeafRotation                                | float   | 0                    | 叶片精灵的最小旋转角度（度）。                                                                                                   |
| MaxLeafRotation                                | float   | 360                  | 叶片精灵的最大旋转角度（度）。                                                                                                   |
| LeafTint                                       | Color   | "1.0,1.0,1.0,1.0"    | 叶片的颜色。                                                                                                                     |
| LeafProbability                                | float   | 0.33                 | 分支上出现叶片的几率。                                                                                                           |
| VineTint                                       | Color   | "1.0,1.0,1.0,1.0"    | 藤蔓的颜色。                                                                                                                     |
| MaximumVines                                   | int     | 32                   | 植物能生长的藤蔓图块的最大数量。                                                                                                 |
| VineScale                                      | float   | 0.25                 | 藤蔓精灵的尺寸。                                                                                                                 |
| VineTileSize                                   | int     | 32                   | 藤蔓图块的尺寸（像素），这些图块组成用于控制藤蔓段之间间距的网格。                                                               |
| DeadTint                                       | Color   | "0.26,0.27,0.29,1.0" | 枯死植物的色调。                                                                                                                 |
| GrowthWeights                                  | Vector4 | "1,1,1,1"            | 植物向某个方向生长的概率。                                                                                                       |
| FireVulnerability                              | float   | 0                    | 每 10 秒因火灾而损失的水量。                                                                                                     |
| NotEnoughLightThreshold                        | float   | 0                    | 低于此 PlantLightAmount 时植物会受到“光照不足伤害”。                                                                             |
| NotEnoughLightDamage                           | float   | 0                    | 植物光照不足时每秒受到的伤害。                                                                                                   |
| TooMuchLightThreshold                          | float   | 100                  | 高于此 PlantLightAmount 时植物会受到“光照过强伤害”。                                                                             |
| TooMuchLightDamage                             | float   | 0                    | 植物受到过强光照时每秒受到的伤害。                                                                                               |
| LinearProductAndSeedMultiplierBeforeFullyGrown | Vector2 | "0.0, 1.0"           | 基于已生长藤蔓的数量，对植物完全长成之前产出产物和种子物品百分比的修正系数。0 表示不产出任何产物或种子，0.5 表示正常数量的一半。 |
| RequiredVinePercentageForProducts              | float   | 0.3                  | 生成任何产物/种子所需的最小藤蔓百分比。设为 0.3 时表示需要达到最大藤蔓数量的 30% 后才有几率生成果实。                            |
| TooDryColor                                    | Color   | "1,1,0.88,1"         | 过于干燥的植物的色调。                                                                                                           |
| OverwateredColor                               | Color   | "1,0.65,0,1"         | 浇水过多的植物的色调。                                                                                                           |
| UnderfertilizedColor                           | Color   | "0.56,0.93,0.56,1"   | 养分缺乏（= 肥料不足）的植物的色调。                                                                                             |
| OverfertilizedColor                            | Color   | "0.55,0.27,0.07,1"   | 养分灼伤（= 施肥过多）的植物的色调。                                                                                             |
| DrawOffset                                     | Vector2 | "0,0"                | 绘制整株植物时的偏移量。例如对于形状奇特、没有茎且需要更靠近种植器的植物很有用。                                                 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="saltvineseed" category="Misc" Tags="smallitem,seed,plantitem,biofuelprocessable,nonedibleplantseed" maxstacksize="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_soft" spritecolor="215,245,77,255">
  <Growable grownplantname="entityname.saltvine" growthspeed="0.005" pickingtime="3" maximumvines="18" healthpervine="21" TooDryThreshold="0.15" OverwaterThreshold="0.55" DrynessDamage="0.162" OverwaterDamage="0.081" UnderfertilizedThreshold="0.1" OverfertilizedThreshold="0.9" UnderfertilizedDamage="0.1" OverfertilizedDamage="0.1" floodtolerance="0.2" SeedSpawnChance="0" ProductSpawnChance="0.0056" flowerquantity="8" baseflowerscale="0.40" LeafProbability="1" leaftint="150,254,254,255" vinescale="0.25" vinetint="135,187,61,255" flowertint="240,180,17,255" salinityeffect="0.1">
    <ProducedItem identifier="saltbulb" probabilityatmincondition="1.0" probabilityatmaxcondition="1.0" FertilizerConsumedPerFruiting="1" />
    <VineSprites vineatlas="Content/Items/Gardening/branches.png" decayatlas="Content/Items/Gardening/branches_overlay.png">
      <LeafSprite texture="Content/Items/Gardening/GrowablePlants_Temp.png" sourcerect="0,512,256,256" />
      <LeafSprite texture="Content/Items/Gardening/GrowablePlants_Temp.png" sourcerect="256,512,256,256" />
      <FlowerSprite texture="Content/Items/Gardening/GrowablePlants_Temp.png" sourcerect="384,768,128,128" />
      <FlowerSprite texture="Content/Items/Gardening/GrowablePlants_Temp.png" sourcerect="512,768,128,128" />
      <FlowerSprite texture="Content/Items/Gardening/GrowablePlants_Temp.png" sourcerect="640,768,128,128" />
      <VineSprite type="Stem" sourcerect="640,640,128,128" />
      <VineSprite type="CrossJunction" sourcerect="512,640,128,128" />
      <VineSprite type="HorizontalLine" sourcerect="512,512,128,128" />
      <VineSprite type="VerticalLine" sourcerect="640,512,128,128" />
      <VineSprite type="TurnTopRight" sourcerect="0,512,128,128" />
      <VineSprite type="TurnTopLeft" sourcerect="384,512,128,128" />
      <VineSprite type="TurnBottomLeft" sourcerect="256,512,128,128" />
      <VineSprite type="TurnBottomRight" sourcerect="128,512,128,128" />
      <VineSprite type="TSectionTop" sourcerect="128,640,128,128" />
      <VineSprite type="TSectionLeft" sourcerect="256,640,128,128" />
      <VineSprite type="TSectionBottom" sourcerect="384,640,128,128" />
      <VineSprite type="TSectionRight" sourcerect="0,640,128,128" />
      <VineSprite type="StumpTop" sourcerect="768,512,128,128" />
      <VineSprite type="StumpLeft" sourcerect="896,512,128,128" />
      <VineSprite type="StumpBottom" sourcerect="768,640,128,128" />
      <VineSprite type="StumpRight" sourcerect="896,640,128,128" />
    </VineSprites>
  </Growable>
  [...]
</Item>
```

