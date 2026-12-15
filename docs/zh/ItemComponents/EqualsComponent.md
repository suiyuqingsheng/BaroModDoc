---
lang: zh
title: "EqualsComponent"
---

# EqualsComponent


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                               |
| --------------- | ------ | ------ | ---------------------------------------------------------------------------------- |
| MaxOutputLength | int    | 200    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络问题。               |
| Output          | string | "1"    | 条件满足时发送的信号。                                                             |
| FalseOutput     | string | "0"    | 条件满足时发送的信号（若为空，则不发送信号）。                                     |
| Value1          | string | ""     | 若未通过接线收到值，或第一个信号输入未连接到任何东西，则使用此值代替第一个输入值。 |
| Value2          | string | ""     | 若未通过接线收到值，或第二个信号输入未连接到任何东西，则使用此值代替第二个输入值。 |
| TimeFrame       | float  | 0      | 收到的信号之间的最大时间间隔。若设为 0，则信号必须同时收到。                       |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="equalscomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" linkable="false" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#694341">
  <EqualsComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <requireditem items="screwdriver" type="Equipped" />
    <input name="signal_in1" displayname="connection.signalinx~[num]=1" />
    <input name="signal_in2" displayname="connection.signalinx~[num]=2" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_output" displayname="connection.setoutput" />
    <input name="set_falseoutput" displayname="connection.setfalseoutput" />
  </ConnectionPanel>
  [...]
</Item>
```

