---
lang: zh
title: "OscillatorComponent"
---

# OscillatorComponent


## 属性 {#attributes}

| 属性       | 类型     | 默认值 | 描述                                                                                                                                                                                                                                                  |
| ---------- | -------- | ------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| OutputType | WaveType | Pulse  | 物品输出何种信号。Pulse：周期性发送值为 1 的信号。Sawtooth：发送从 0 线性增加到 1 的周期波。Sine：发送在 -1 和 1 之间振荡的正弦波。Square：发送在 0 和 1 之间交替的信号。Triangle：发送在线性增加（从 -1 到 1）与线性减少（从 1 到 -1）之间交替的波。 |
| Frequency  | float    | 1      | 信号振荡的速度，或脉冲发送的频率（以 Hz 为单位）。                                                                                                                                                                                                    |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="oscillator" category="Electrical" Tags="smallitem,signal,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#987c6c">
  <OscillatorComponent canbeselected="true" outputtype="Pulse" frequency="1" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="set_frequency" displayname="connection.setfrequency" />
    <input name="set_outputtype" displayname="connection.setoutputtype" />
    <output name="signal_out" displayname="connection.signalout" />
  </ConnectionPanel>
  [...]
</Item>
```

