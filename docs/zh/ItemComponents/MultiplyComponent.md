---
lang: zh
title: "MultiplyComponent"
---

# MultiplyComponent


## 属性 {#attributes}

| 属性      | 类型  | 默认值    | 描述                                                                                     |
| --------- | ----- | --------- | ---------------------------------------------------------------------------------------- |
| ClampMax  | float | 999999    | 物品的输出被限制在此值以下。                                                             |
| ClampMin  | float | -999999.0 | 物品的输出被限制在此值以上。                                                             |
| TimeFrame | float | 0         | 物品必须在此时限内收到两个输入的信号才会输出结果。若设为 0，则两个输入必须同时收到信号。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="multiplycomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" linkable="false" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#8bafd7">
  <MultiplyComponent canbeselected="true" />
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

