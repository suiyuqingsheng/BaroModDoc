---
lang: zh
title: "SubtractComponent"
---

# SubtractComponent


## 属性 {#attributes}

| 属性      | 类型  | 默认值    | 描述                                                                                                                                                      |
| --------- | ----- | --------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| ClampMax  | float | 999999    | The output of the item is restricted below this value.                                                                                                    |
| ClampMin  | float | -999999.0 | The output of the item is restricted above this value.                                                                                                    |
| TimeFrame | float | 0         | The item must have received signals to both inputs within this timeframe to output the result. If set to 0, the inputs must be received at the same time. |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="subtractcomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" linkable="false" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#a0dbc8">
  <SubtractComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <requireditem items="screwdriver" type="Equipped" />
    <input name="signal_in1" displayname="connection.signalinx~[num]=1" />
    <input name="signal_in2" displayname="connection.signalinx~[num]=2" />
    <output name="signal_out" displayname="connection.signalout" />
  </ConnectionPanel>
  [...]
</Item>
```

