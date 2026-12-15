---
lang: zh
title: "XorComponent"
---

# XorComponent


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                                           |
| --------------- | ------ | ------ | ---------------------------------------------------------------------------------------------- |
| TimeFrame       | float  | 0      | 如果两个输入都在此时限内收到非零信号，物品就会发送输出。若设为 0，则两个输入必须同时收到信号。 |
| MaxOutputLength | int    | 200    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络问题。                           |
| Output          | string | "1"    | 满足条件时发送的信号。                                                                         |
| FalseOutput     | string | "0"    | 满足条件时发送的信号（若为空，则不发送任何信号）。                                             |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="xorcomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" linkable="true" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#c3a27a">
  <XorComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <requireditem items="screwdriver" type="Equipped" />
    <input name="signal_in1" displayname="connection.signalinx~[num]=1" />
    <input name="signal_in2" displayname="connection.signalinx~[num]=2" />
    <input name="set_output" displayname="connection.setoutput" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_falseoutput" displayname="connection.setfalseoutput" />
  </ConnectionPanel>
  [...]
</Item>
```

