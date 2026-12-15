---
lang: zh
title: "ConcatComponent"
---

# ConcatComponent


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                                                                                                      |
| --------------- | ------ | ------ | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| MaxOutputLength | int    | 256    | The maximum length of the output string. Warning: Large values can lead to large memory usage or networking load.                                         |
| Separator       | string | ""     |                                                                                                                                                           |
| TimeFrame       | float  | 0      | The item must have received signals to both inputs within this timeframe to output the result. If set to 0, the inputs must be received at the same time. |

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

