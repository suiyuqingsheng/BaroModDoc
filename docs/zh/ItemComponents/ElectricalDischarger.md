---
lang: zh
title: "ElectricalDischarger"
---

# ElectricalDischarger


## 属性 {#attributes}

| 属性                             | 类型       | 默认值            | 描述                                                                                                                  |
| -------------------------------- | ---------- | ----------------- | --------------------------------------------------------------------------------------------------------------------- |
| Range                            | float      | 500               | 放电分支可以从主闪电弧向外传播的距离。                                                                                |
| RangeMultiplierInWalls           | float      | 25                | 放电在穿过墙壁时还能额外传播多远。                                                                                    |
| RaycastRange                     | float      | 0                 | 主闪电弧从物品向外传播的距离。                                                                                        |
| DischargeDuration                | float      | 0.25              | 单次放电的持续时间（秒）。                                                                                            |
| Reload                           | float      | 0.25              |                                                                                                                       |
| MainArcVariance                  | float      | 0.5               | 控制主闪电弧的混乱程度。值越高，产生的电弧越曲折、扩散且路径越随机；值越低，线路则越平直、越可预测。                  |
| ChildArcVariance                 | float      | 0.25              | 控制在空中/水中传播的子闪电弧的混乱程度。值越高，产生的电弧越曲折、扩散且路径越随机；值越低，线路则越平直、越可预测。 |
| ChildArcVarianceAcrossStructures | float      | 0.05              | 控制通过结构传播的子闪电弧的混乱程度。值越高，产生的电弧越曲折、扩散且路径越随机；值越低，线路则越平直、越可预测。    |
| OutdoorsOnly                     | bool       | false             | 若设为 true，则放电无法在潜艇内部传播，也不会电击内部的任何人。                                                       |
| IgnoreUser                       | bool       | false             |                                                                                                                       |
| ElectricityScale                 | Vector2    | "1.0,1.0"         |                                                                                                                       |
| ElectricityScaleRandomMultiplier | Vector2    | "0.5,2.0"         |                                                                                                                       |
| ElectricityColor1                | Color      | "173,216,230,255" | 放电器效果会在两种颜色之间随机插值。这是第一种颜色。                                                                  |
| ElectricityColor2                | Color      | "255,255,255,255" | 放电器效果会在两种颜色之间随机插值。这是第二种颜色。                                                                  |
| SparkParticle                    | Identifier | "ElectricShock"   |                                                                                                                       |
| SparkParticleSize                | Vector2    | "0.3,0.3"         |                                                                                                                       |
| SmokeParticle                    | Identifier | "swirlysmoke"     |                                                                                                                       |
| SmokeParticleSize                | Vector2    | "1.0,1.0"         |                                                                                                                       |
| SparkParticleColorMultiplier     | Color      | "255,255,255,255" |                                                                                                                       |
| SparkParticleInterval            | float      | 50                |                                                                                                                       |
| SparkParticleLifetime            | float      | 0                 | 覆盖粒子生命周期。默认使用粒子预制体中定义的生命周期。                                                                |

此组件还支持以下组件定义的属性：[Powered](Powered.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="dischargecoil" tags="dischargecoil" category="Machine,Weapon" subcategory="subweapons" Scale="0.5">
  <ElectricalDischarger duration="0.25" outdoorsonly="true" powerconsumption="10000">
    <Attack targetimpulse="50">
      <Affliction identifier="stun" strength="8" />
      <Affliction identifier="electricshock" strength="80" />
      <Affliction identifier="burn" strength="10" />
    </Attack>
    <StatusEffect type="OnUse" target="This">
      <sound file="Content/Items/Weapons/WEAPONS_electricalDischarge1.ogg" range="20000" selectionmode="random" />
      <sound file="Content/Items/Weapons/WEAPONS_electricalDischarge2.ogg" range="20000" />
      <ParticleEmitter particle="risingbubbles" anglemin="0" anglemax="360" particleamount="50" velocitymin="50" velocitymax="100" scalemin="1" scalemax="2" />
      <Explosion range="5000.0" camerashake="5" stun="0" force="0.0" flames="false" shockwave="false" sparks="true" underwaterbubble="false" />
    </StatusEffect>
  </ElectricalDischarger>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="power_in" displayname="connection.powerin" />
    <input name="trigger_in" displayname="connection.turrettriggerin" />
  </ConnectionPanel>
  [...]
</Item>
```

