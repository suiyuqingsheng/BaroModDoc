---
lang: zh
title: "TrigonometricFunctionComponent"
---

# TrigonometricFunctionComponent


## 属性 {#attributes}

| 属性       | 类型         | 默认值 | 描述                                                                        |
| ---------- | ------------ | ------ | --------------------------------------------------------------------------- |
| Function   | FunctionType | Sin    | Which kind of function to run the input through.                            |
| UseRadians | bool         | false  | If set to true, the trigonometric function uses radians instead of degrees. |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="coscomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#3d9d9e">
  <TrigonometricFunctionComponent canbeselected="true" function="Cos" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem identifier="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" />
    <output name="signal_out" displayname="connection.signalout" />
  </ConnectionPanel>
  [...]
</Item>
```

