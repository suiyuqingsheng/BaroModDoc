---
lang: zh
title: "WaterDetector"
---

# WaterDetector


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                 |
| --------------- | ------ | ------ | -------------------------------------------------------------------- |
| MaxOutputLength | int    | 200    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络问题。 |
| Output          | string | "1"    | 物品在水下时发出的信号。                                             |
| FalseOutput     | string | "0"    | 物品不在水下时发出的信号。                                           |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="waterdetector" category="Electrical" Tags="smallitem,sensor" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true">
  <WaterDetector canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <output name="signal_out" displayname="connection.signalout" />
    <output name="water_%" displayname="connection.waterpercentageout" />
    <output name="high_pressure" displayname="connection.highpressureout" />
  </ConnectionPanel>
  [...]
</Item>
```

