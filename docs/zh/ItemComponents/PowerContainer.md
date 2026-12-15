---
lang: zh
title: "PowerContainer"
---

# PowerContainer


## 属性 {#attributes}

| 属性                         | 类型    | 默认值 | 描述                                                                                                             |
| ---------------------------- | ------- | ------ | ---------------------------------------------------------------------------------------------------------------- |
| IndicatorPosition            | Vector2 | "0,0"  | 指示物品电量的进度条的位置。以像素为单位，相对于精灵左上角的偏移量。                                             |
| IndicatorSize                | Vector2 | "0,0"  | 指示物品电量的进度条的尺寸（以像素为单位）。                                                                     |
| IsHorizontal                 | bool    | false  | 指示物品电量的进度条是水平填充还是垂直填充。                                                                     |
| MaxOutPut                    | float   | 10     | 设备充满电时的最大输出（kW）。                                                                                   |
| Capacity                     | float   | 10     | 设备的最大容量（kW * min）。例如，值为 1000 表示设备可以输出 100 kW 的电力持续 10 分钟，或 1000 kW 持续 1 分钟。 |
| Charge                       | float   | 0      | 设备的当前电量。                                                                                                 |
| MaxRechargeSpeed             | float   | 10     | 设备的充电速度。例如，充电速度为 100 kW、容量为 1000 kW*min 时，充满设备需要 10 分钟。                           |
| RechargeSpeed                | float   | 0      | 设备的当前充电速度。                                                                                             |
| ExponentialRechargeSpeed     | bool    | false  | 若为 true，设备的充电速度（及功耗）会随着充电速率提高而指数级增长。                                              |
| Efficiency                   | float   | 0.95   | 从物品中获得的电量相对于输入其中的电量的比率。                                                                   |
| FlipIndicator                | bool    | false  | 指示电量的进度条是否翻转，从另一侧开始填充。                                                                     |
| RechargeWarningIndicatorLow  | float   | 0      |                                                                                                                  |
| RechargeWarningIndicatorHigh | float   | 0      |                                                                                                                  |

此组件还支持以下组件定义的属性：[Powered](Powered.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="shuttlebattery" tags="battery,batterycellrecharger" category="Electrical,Machine" Scale="0.5" damagedbyexplosions="false" GrabWhenSelected="true">
  <PowerContainer capacity="2000.0" maxrechargespeed="500.0" maxoutput="1000.0" canbeselected="true" indicatorposition="21,12" indicatorsize="54,35" ishorizontal="true" msg="ItemMsgInteractSelect">
    <GuiFrame relativesize="0.25,0.23" minsize="350,200" anchor="Center" style="ItemUI" />
    <!--minsize="350,250" maxsize="420,300"-->
    <StatusEffect type="OnActive" targettype="Contained" targets="loadable" Condition="2.0">
      <!-- the statuseffect targets the contained item (a battery cell that's being charged), but the conditional targets the container (this battery) -->
      <Conditional ChargePercentage="gt 0.01" targetcontainer="true" targetitemcomponent="PowerContainer" />
    </StatusEffect>
  </PowerContainer>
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
    <output name="power_out" displayname="connection.powerout" />
    <input name="power_in" displayname="connection.powerin" />
    <input name="set_rate" displayname="connection.batterysetrechargespeed" />
    <output name="charge" displayname="connection.batterychargestatusout" />
    <output name="charge_%" displayname="connection.batterychargepercentage" />
    <output name="charge_rate" displayname="connection.batteryrechargespeedout" />
    <output name="condition_out" displayname="connection.conditionout" />
    <output name="load_value_out" displayname="connection.loadvalueout" />
    <output name="power_value_out" displayname="connection.powervalueout" />
    <input name="disable_output" displayname="connection.disableoutput" />
  </ConnectionPanel>
  [...]
</Item>
```

