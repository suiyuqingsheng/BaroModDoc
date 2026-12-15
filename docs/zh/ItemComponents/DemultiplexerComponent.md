---
lang: zh
title: "DemultiplexerComponent"
---

# DemultiplexerComponent


## 属性 {#attributes}

| 属性                 | 类型 | 默认值 | 描述                                           |
| -------------------- | ---- | ------ | ---------------------------------------------- |
| SelectedConnection   | int  | 0      | 所选连接的索引。                               |
| WrapAround           | bool | true   | 当移过最后一个连接时，所选连接是否回到第一个？ |
| SkipEmptyConnections | bool | true   | 移动选择时是否跳过空连接（未接线的连接）？     |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="demultiplexercomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" signalcomponentcolor="130,157,92,255" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true">
  <DemultiplexerComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" />
    <input name="set_output" displayname="connection.setoutput" />
    <input name="move_output" displayname="connection.moveoutput" />
    <output name="signal_out0" displayname="connection.signaloutx~[num]=0" />
    <output name="signal_out1" displayname="connection.signaloutx~[num]=1" />
    <output name="signal_out2" displayname="connection.signaloutx~[num]=2" />
    <output name="signal_out3" displayname="connection.signaloutx~[num]=3" />
    <output name="signal_out4" displayname="connection.signaloutx~[num]=4" />
    <output name="signal_out5" displayname="connection.signaloutx~[num]=5" />
    <output name="signal_out6" displayname="connection.signaloutx~[num]=6" />
    <output name="signal_out7" displayname="connection.signaloutx~[num]=7" />
    <output name="signal_out8" displayname="connection.signaloutx~[num]=8" />
    <output name="signal_out9" displayname="connection.signaloutx~[num]=9" />
    <output name="selected_output_out" displayname="connection.selectedoutputout" />
  </ConnectionPanel>
  [...]
</Item>
```

