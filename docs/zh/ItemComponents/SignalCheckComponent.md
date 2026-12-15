---
lang: zh
title: "SignalCheckComponent"
---

# SignalCheckComponent


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                 |
| --------------- | ------ | ------ | -------------------------------------------------------------------- |
| MaxOutputLength | int    | 200    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络问题。 |
| Output          | string | "1"    | 当接收到的信号与目标信号匹配时，此物品输出的信号。                   |
| FalseOutput     | string | "0"    | 当接收到的信号与目标信号不匹配时，此物品输出的信号。                 |
| TargetSignal    | string | ""     | 用于与接收到的信号进行比较的值。                                     |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="signalcheckcomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#4f6e3f">
  <SignalCheckComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" displayorderoverride="0" />
    <input name="set_output" displayname="connection.setoutput" displayorderoverride="1" />
    <input name="set_targetsignal" displayname="connection.settargetsignal" displayorderoverride="3" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_falseoutput" displayname="connection.setfalseoutput" displayorderoverride="2" />
  </ConnectionPanel>
  [...]
</Item>
```

