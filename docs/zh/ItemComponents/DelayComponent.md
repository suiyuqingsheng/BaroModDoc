---
lang: zh
title: "DelayComponent"
---

# DelayComponent


## 属性 {#attributes}

| 属性                             | 类型  | 默认值 | 描述                                                                                       |
| -------------------------------- | ----- | ------ | ------------------------------------------------------------------------------------------ |
| Delay                            | float | 1      | How long the item delays the signals (in seconds).                                         |
| ResetWhenSignalReceived          | bool  | false  | Should the component discard previously received signals when a new one is received.       |
| ResetWhenDifferentSignalReceived | bool  | false  | Should the component discard previously received signals when the incoming signal changes. |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="delaycomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#5e76a2">
  <DelayComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_delay" displayname="connection.setdelay" />
  </ConnectionPanel>
  [...]
</Item>
```

