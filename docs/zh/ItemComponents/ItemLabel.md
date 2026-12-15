---
lang: zh
title: "ItemLabel"
---

# ItemLabel


## 属性 {#attributes}

| 属性               | 类型    | 默认值      | 描述                                                         |
| ------------------ | ------- | ----------- | ------------------------------------------------------------ |
| Padding            | Vector4 | "0,0,0,0"   | 文本周围的内边距像素值（左、上、右、下）。                   |
| Text               | string  | ""          | 标签中显示的文本。                                           |
| IgnoreLocalization | bool    | false       | 是否跳过本地化并始终显示原始值。                             |
| TextColor          | Color   | "0,0,0,255" | 标签上显示的文本颜色（R,G,B,A）。                            |
| TextScale          | float   | 1           | 标签上显示的文本缩放比例。                                   |
| Scrollable         | bool    | false       | 当文本过长而无法一次全部显示时，是否在物品上水平滚动显示。   |
| ScrollSpeed        | float   | 20          | 文本在物品上滚动的速度（仅在 Scrollable 设为 true 时有效）。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="textdisplay" category="Electrical" scale="0.5" Tags="mediumitem,logic" impactsoundtag="impact_metal_light" cargocontaineridentifier="metalcrate" isshootable="true" AllowRotatingInEditor="false">
  <ItemLabel scrollable="true" padding="10,5,10,12" textcolor="1,1,1,1">
    <Upgrade gameversion="0.12.0.0" padding="10,5,10,12" />
  </ItemLabel>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <requireditem items="screwdriver" type="Equipped" />
    <input name="set_text" displayname="connection.set_text" fallbackdisplayname="connection.setoutput" />
    <input name="set_color" displayname="connection.setcolor" />
    <input name="set_text_color" displayname="connection.settextcolor" />
  </ConnectionPanel>
  [...]
</Item>
```

