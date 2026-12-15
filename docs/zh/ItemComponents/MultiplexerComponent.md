---
lang: zh
title: "MultiplexerComponent"
---

# MultiplexerComponent


## 属性 {#attributes}

| 属性                 | 类型 | 默认值 | 描述                                           |
| -------------------- | ---- | ------ | ---------------------------------------------- |
| SelectedConnection   | int  | 0      | 所选连接的索引。                               |
| WrapAround           | bool | true   | 当移过最后一个连接时，所选连接是否回到第一个？ |
| SkipEmptyConnections | bool | true   | 移动选择时是否跳过空连接（未接线的连接）？     |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="multiplexercomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" signalcomponentcolor="228,76,67,255" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true">
  <MultiplexerComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in0" displayname="connection.signalinx~[num]=0" />
    <input name="signal_in1" displayname="connection.signalinx~[num]=1" />
    <input name="signal_in2" displayname="connection.signalinx~[num]=2" />
    <input name="signal_in3" displayname="connection.signalinx~[num]=3" />
    <input name="signal_in4" displayname="connection.signalinx~[num]=4" />
    <input name="signal_in5" displayname="connection.signalinx~[num]=5" />
    <input name="signal_in6" displayname="connection.signalinx~[num]=6" />
    <input name="signal_in7" displayname="connection.signalinx~[num]=7" />
    <input name="signal_in8" displayname="connection.signalinx~[num]=8" />
    <input name="signal_in9" displayname="connection.signalinx~[num]=9" />
    <input name="set_input" displayname="connection.setinput" />
    <input name="move_input" displayname="connection.moveinput" />
    <output name="signal_out" displayname="connection.signalout" />
    <output name="selected_input_out" displayname="connection.selectedinputout" />
  </ConnectionPanel>
  [...]
</Item>
```

