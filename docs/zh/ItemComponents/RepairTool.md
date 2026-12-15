---
lang: zh
title: "RepairTool"
---

# RepairTool


## 属性 {#attributes}

| 属性                      | 类型           | 默认值    | 描述                                                                                                                  |
| ------------------------- | -------------- | --------- | --------------------------------------------------------------------------------------------------------------------- |
| UsableIn                  | UseEnvironment | "Both"    | 物品是否可以在空气中、水中或两者中使用。                                                                              |
| DisallowUsingByCharacters | bool           | false     | 设为 true 时，角色无法使用该物品。用于作为炮塔一部分的修理工具。                                                      |
| Range                     | float          | 0         | 物品可以修理目标的距离。                                                                                              |
| Spread                    | float          | 0         | 当具备足够技能使用该工具的角色使用它时，施加到发射角度上的随机散布（单位：度）。                                      |
| UnskilledSpread           | float          | 0         | 当技能不足以使用该工具的角色使用它时，施加到发射角度上的随机散布（单位：度）。                                        |
| StructureFixAmount        | float          | 0         | 物品每秒从结构上消除的伤害量。                                                                                        |
| FireDamage                | float          | 0         | 施加到压载舱菌群（ballast flora）上的伤害量。                                                                         |
| LevelWallFixAmount        | float          | 0         | 物品每秒从可破坏的关卡墙壁上消除的伤害量。                                                                            |
| ExtinguishAmount          | float          | 0         | 物品每秒减少火焰规模的量。                                                                                            |
| WaterAmount               | float          | 0         | 物品每秒为种植箱提供的水量。                                                                                          |
| FertilizerAmount          | float          | 0         | 物品每秒为种植箱提供的肥料量。                                                                                        |
| BarrelPos                 | Vector2        | "0.0,0.0" | 枪管的位置，以相对物品中心的偏移量表示（单位：像素）。                                                                |
| RepairThroughWalls        | bool           | false     | 物品是否可以隔墙修理物体。                                                                                            |
| RepairMultiple            | bool           | false     | 物品是否可以同时修理多个物体，还是只影响枪管发出的射线命中的第一个物体。                                              |
| RepairMultipleWalls       | bool           | true      | 物品是否可以同时修理多面墙壁？仅在 RepairMultiple 为 true 时有效。                                                    |
| RepairThroughHoles        | bool           | false     | 物品是否可以通过墙上的孔洞修理物体。                                                                                  |
| MaxOverlappingWallDist    | float          | 100       | 两面墙壁之间相距多远才不被视为重叠并停止射线。                                                                        |
| DeattachSpeed             | float          | 1         | 工具分离关卡资源（例如矿物）的速度。该值作为速度的乘数：值为 2 时，分离 DeattachDuration 设为 30 秒的物品只需 15 秒。 |
| HitItems                  | bool           | true      | 物品是否可以击中门。                                                                                                  |
| HitBrokenDoors            | bool           | false     | 物品是否可以击中破损的门。                                                                                            |
| IgnoreCharacters          | bool           | false     | 工具是否忽略角色？例如灭火器会启用此项。                                                                              |
| FireProbability           | float          | 0         | 从枪管发出的射线路径上某处引发火灾的概率（例如 0.1 = 使用一秒期间有 10% 的几率引发火灾）。                            |
| TargetForce               | float          | 0         | 施加到射线命中的实体上的力。                                                                                          |
| BarrelRotation            | float          | 0         | 枪管的旋转角度（单位：度）。                                                                                          |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="extinguisher" category="Equipment" Tags="mediumitem,fireextinguisher,provocative" cargocontaineridentifier="metalcrate" Scale="0.5" impactsoundtag="impact_metal_light" donttransferbetweensubs="true">
  <RepairTool extinguishamount="60.0" range="500" barrelpos="21,25" repairthroughholes="true" hititems="false" IgnoreCharacters="true">
    <ParticleEmitter particle="extinguisher" velocitymin="1000.0" velocitymax="1650.0" particlespersecond="100" />
    <StatusEffect type="OnUse" targettype="This" Condition="-2.0" />
    <sound file="Content/Items/Tools/Extinguisher.ogg" type="OnUse" range="500.0" loop="true" />
  </RepairTool>
  <RepairTool range="500" barrelpos="21,25" IgnoreCharacters="false">
    <!-- Remove 'burning' affliction from characters-->
    <StatusEffect type="OnUse" target="UseTarget">
      <ReduceAffliction identifier="burning" amount="15.0" />
    </StatusEffect>
  </RepairTool>
  [...]
</Item>
```

