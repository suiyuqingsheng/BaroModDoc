---
lang: zh
title: "Powered"
---

# Powered


## 属性 {#attributes}

| 属性                 | 类型  | 默认值 | 描述                                                                                                                                           |
| -------------------- | ----- | ------ | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| MinVoltage           | float | 0.5    | 设备运作所需的最低电压。电压按 功率 / 功耗 计算，这意味着如果一个设备的功耗为 1000 kW，在最低电压设为 0.5 时，至少需要 500 kW 的功率才能工作。 |
| PowerConsumption     | float | 0      | 设备激活时从电网汲取（或尝试汲取）的功率。                                                                                                     |
| IsActive             | bool  | false  | 设备当前是否处于激活状态。未激活的设备不消耗功率。                                                                                             |
| CurrPowerConsumption | float | 0      | 设备当前的功耗。供状态效果条件使用（不建议在 XML 中设置此值）。                                                                                |
| Voltage              | float | 0      | 物品当前的电压（按 功耗 / 可用功率 计算）。供状态效果条件使用（不建议在 XML 中设置此值）。                                                     |
| VulnerableToEMP      | bool  | true   | 物品是否会受到电磁脉冲的损坏。                                                                                                                 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="divingsuitlocker" category="Diving" linkable="true" allowedlinks="oxygengenerator,intakevent" tags="container,divingsuitcontainer,divingsuitcontainerwindow,oxygentankrefiller" pickdistance="50" scale="0.5">
  <Powered powerconsumption="10" currpowerconsumption="10" isactive="true">
    <GuiFrame relativesize="0.18,0.15" minsize="350,160" maxsize="420,192" anchor="Center" relativeoffset="0,-0.1" style="ItemUI" msg="ItemMsgInteractSelect" />
  </Powered>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredSkill identifier="electrical" level="25" />
    <StatusEffect type="OnFailure" target="Character" targetlimbs="LeftHand,RightHand" AllowWhenBroken="true">
      <Sound file="Content/Sounds/Damage/Electrocution1.ogg" range="1000" />
      <Explosion range="100.0" stun="0" force="1.0" flames="false" shockwave="false" sparks="true" underwaterbubble="false" />
      <Affliction identifier="stun" strength="4" probability="0.5" />
      <Affliction identifier="electricshock" strength="60" />
      <Affliction identifier="burn" strength="5" />
      <ParticleEmitter particle="ElectricShock" DistanceMin="10" DistanceMax="25" ParticleAmount="5" ScaleMin="0.1" ScaleMax="0.12" />
    </StatusEffect>
    <RequiredItem items="screwdriver" type="Equipped" />
    <ParticleEmitter particle="spark" particleamount="5" emitinterval="1.05" anglemax="360" distancemax="20" scalemin="0.5" scalemax="1" mincondition="0.0" maxcondition="15.0" />
    <ParticleEmitter particle="fleshsmoke" particlespersecond="2" scalemin="1" scalemax="2" mincondition="0.0" maxcondition="50.0" />
    <input name="power_in" displayname="connection.powerin" />
  </ConnectionPanel>
  [...]
</Item>
```

