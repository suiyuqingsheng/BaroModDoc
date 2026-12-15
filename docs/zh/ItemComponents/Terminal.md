---
lang: zh
title: "Terminal"
---

# Terminal


## 属性 {#attributes}

| 属性                    | 类型   | 默认值          | 描述                                     |
| ----------------------- | ------ | --------------- | ---------------------------------------- |
| WelcomeMessage          | string | ""              | 终端首次打开时在终端显示器上显示的消息。 |
| UseMonospaceFont        | bool   | false           | 如果勾选此框，终端将使用等宽字体。       |
| AutoHideScrollbar       | bool   | false           |                                          |
| WelcomeMessageDisplayed | bool   | false           |                                          |
| TextColor               | Color  | "50,205,50,255" | 终端文本的颜色。                         |
| LineStartSymbol         | string | "> "            |                                          |
| Readonly                | bool   | false           |                                          |
| AutoScrollToBottom      | bool   | true            |                                          |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="terminal" category="Electrical" Tags="smallitem,logic" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true">
  <Terminal canbeselected="true" msg="ItemMsgInteractSelect" AllowInGameEditing="false">
    <GuiFrame relativesize="0.35,0.35" anchor="Center" style="ItemUI" />
  </Terminal>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem identifier="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_text_color" displayname="connection.settextcolor" />
    <input name="clear_text" displayname="connection.cleartext" />
  </ConnectionPanel>
  [...]
</Item>
```

