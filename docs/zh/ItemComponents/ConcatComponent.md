---
lang: zh
title: "ConcatComponent"
---

# ConcatComponent


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                                     |
| --------------- | ------ | ------ | ---------------------------------------------------------------------------------------- |
| MaxOutputLength | int    | 256    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络负载过大。                 |
| Separator       | string | ""     |                                                                                          |
| TimeFrame       | float  | 0      | 物品必须在此时限内收到两个输入的信号才会输出结果。若设为 0，则两个输入必须同时收到信号。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="concatcomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#eb5505">
  <ConcatComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in1" displayname="connection.signalinx~[num]=1" />
    <input name="signal_in2" displayname="connection.signalinx~[num]=2" />
    <output name="signal_out" displayname="connection.signalout" />
  </ConnectionPanel>
  [...]
</Item>
```

