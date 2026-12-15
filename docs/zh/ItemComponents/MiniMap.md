---
lang: zh
title: "MiniMap"
---

# MiniMap


## 属性 {#attributes}

| 属性                     | 类型 | 默认值 | 描述                                                         |
| ------------------------ | ---- | ------ | ------------------------------------------------------------ |
| RequireWaterDetectors    | bool | false  | 该机器是否需要来自水探测器的输入才能显示房间内的水位。       |
| RequireOxygenDetectors   | bool | true   | 该机器是否需要来自氧气探测器的输入才能显示房间内的氧气水平。 |
| ShowHullIntegrity        | bool | true   | 该机器是否应显示受损的墙壁。                                 |
| EnableHullStatus         | bool | true   | 启用船体状态模式。                                           |
| EnableElectricalView     | bool | true   | 启用电力视图模式。                                           |
| EnableItemFinder         | bool | true   | 启用物品查找器模式。                                         |
| IsUsableOutsidePlayerSub | bool | false  | 如果此物品是便携式的，它是否应在玩家潜艇之外也可使用？       |

此组件还支持以下组件定义的属性：[Powered](Powered.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="statusmonitor" tags="command,statusmonitor" aliases="MiniMap" category="Machine,Electrical" linkable="true" scale="0.5" allowedlinks="navterminal" damagedbyexplosions="true" explosiondamagemultiplier="0.2" GrabWhenSelected="true">
  <MiniMap MinVoltage="0.5" PowerConsumption="100" canbeselected="true" msg="ItemMsgInteractSelect" allowuioverlap="true">
    <GuiFrame relativesize="0.5,0.5" anchor="Center" style="ItemUI" />
    <AlternativeLayout relativesize="0.2725,0.3" anchor="CenterLeft" pivot="BottomLeft" relativeoffset="0.1,-0.001" />
    <poweronsound file="Content/Items/PowerOnLight3.ogg" range="1000" loop="false" />
  </MiniMap>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredSkill identifier="electrical" level="40" />
    <StatusEffect type="OnFailure" target="Character" targetlimbs="LeftHand,RightHand" AllowWhenBroken="true">
      <Sound file="Content/Sounds/Damage/Electrocution1.ogg" range="1000" />
      <Explosion range="100.0" force="1.0" flames="false" shockwave="false" sparks="true" underwaterbubble="false" />
      <Affliction identifier="stun" strength="4" probability="0.5" />
      <Affliction identifier="electricshock" strength="60" />
      <Affliction identifier="burn" strength="5" />
      <ParticleEmitter particle="ElectricShock" DistanceMin="10" DistanceMax="25" ParticleAmount="5" ScaleMin="0.1" ScaleMax="0.12" />
    </StatusEffect>
    <requireditem items="screwdriver" type="Equipped" />
    <input name="power_in" displayname="connection.powerin" />
    <input name="water_data_in" displayname="connection.waterdatain" />
    <input name="oxygen_data_in" displayname="connection.oxygendatain" />
    <output name="condition_out" displayname="connection.conditionout" />
  </ConnectionPanel>
  [...]
</Item>
```

