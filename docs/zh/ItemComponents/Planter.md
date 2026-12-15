---
lang: zh
title: "Planter"
---

# Planter


## 属性 {#attributes}

| 属性                 | 类型  | 默认值 | 描述                                                                                                                           |
| -------------------- | ----- | ------ | ------------------------------------------------------------------------------------------------------------------------------ |
| CurrentWater         | float | 0      | 种植箱中的当前水量。                                                                                                           |
| MaxWater             | float | 100    | 种植箱可容纳的最大水量。                                                                                                       |
| WateringWhenFlooded  | float | 33     | 种植箱浸入海水时每秒渗入的水量，其单位与种植箱水容量定义的单位相同。若此值与 MaxWater 相同，则浸入一秒即可将种植箱完全装满水。 |
| ShowTargetWaterLevel | bool  | false  | 为 true 时，种植箱的 UI 面板会显示 TargetWaterLevel 的滑块。注意需要由 XML 来根据该值执行操作。默认为 false。                  |
| TargetWaterLevel     | float | 50     | 种植箱的目标水位，以 MaxWater 的百分比表示（0-100）。注意需要由 XML 来根据该值执行操作，此属性仅确保该值被存储和同步。         |
| WaterAboveTarget     | bool  | false  | 当种植箱水位超过其 TargetWaterLevel 时为 true。可在 XML 中用于触发水位调节。                                                   |
| HasLivingPlant       | bool  | false  | 当种植箱中至少有一株未死亡的植物时为 true。可在 XML 中使用，例如在 IsActiveConditionals 中。                                   |
| SaltAbsorptionRate   | float | 0.025  | 种植箱浸入海水时每秒渗入的盐量。                                                                                               |
| Salinity             | float | 0      | 种植箱中的盐度百分比。                                                                                                         |
| Fertilizer           | float | 0      | 种植箱中的肥料量。                                                                                                             |
| FertilizerCapacity   | float | 100    | 种植箱可容纳的最大肥料量。                                                                                                     |

此组件还支持以下组件定义的属性：[Pickable](Pickable.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="largeplanter" category="Misc" Tags="planter,largeplanter,mediumitem,dontsellitems" scale="0.5" isshootable="true" GrabWhenSelected="true">
  <Planter canbeselected="true" canbepicked="true" pickingtime="5.0" msg="ItemMsgPlantSeed">
    <PlantSlot slot="0" offset="0,32" size="2" />
    <SuitableFertilizer items="fertilizer" />
    <SuitableSeed items="seed" />
    <GuiFrame relativesize="0.2,0.455" minsize="450,341" anchor="CenterLeft" relativeoffset="0.05,-0.05" style="ItemUI" />
  </Planter>
  <ItemContainer capacity="1" maxstacksize="1" hideitems="true" drawinventory="false" uilabel="" allowuioverlap="true" showcontainedstateindicator="false">
    <Containable items="seed" />
  </ItemContainer>
  <Powered PowerConsumption="10" IsActive="true" MinVoltage="0.5" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredSkill identifier="electrical" level="55" />
    <StatusEffect type="OnFailure" target="Character" targetlimbs="LeftHand,RightHand" AllowWhenBroken="true">
      <Sound file="Content/Sounds/Damage/Electrocution1.ogg" range="1000" />
      <Explosion range="100.0" force="1.0" flames="false" shockwave="false" sparks="true" underwaterbubble="false" />
      <Affliction identifier="stun" strength="4" probability="0.5" />
      <Affliction identifier="electricshock" strength="60" />
      <Affliction identifier="burn" strength="5" />
      <ParticleEmitter particle="ElectricShock" DistanceMin="10" DistanceMax="25" ParticleAmount="5" ScaleMin="0.1" ScaleMax="0.12" />
    </StatusEffect>
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="power" displayname="connection.power" />
    <output name="water_%" displayname="connection.waterpercentageout" />
    <output name="fertilizer_%" displayname="connection.fertilizerpercentageout" />
    <output name="salinity" displayname="connection.salinityout" />
    <output name="light" displayname="connection.lightout" />
    <output name="health_%" displayname="connection.planthealthout" />
  </ConnectionPanel>
  [...]
</Item>
```

