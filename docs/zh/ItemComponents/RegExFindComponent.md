---
lang: zh
title: "RegExFindComponent"
---

# RegExFindComponent


## 属性 {#attributes}

| 属性                    | 类型   | 默认值 | 描述                                                                   |
| ----------------------- | ------ | ------ | ---------------------------------------------------------------------- |
| MaxOutputLength         | int    | 200    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络问题。   |
| Output                  | string | "1"    | 收到的信号与正则表达式匹配时此物品输出的信号。                         |
| UseCaptureGroup         | bool   | false  | 组件是否输出捕获组的值而不是固定信号。                                 |
| OutputEmptyCaptureGroup | bool   | false  | 即使捕获组为空，组件是否也输出其值？                                   |
| FalseOutput             | string | "0"    | 收到的信号与正则表达式不匹配时此物品输出的信号。                       |
| ContinuousOutput        | bool   | true   | 组件在停止接收信号后是否仍继续发送输出，还是仅在收到信号时才发送输出。 |
| Expression              | string | ""     | 用于检查输入信号的正则表达式。                                         |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="regexcomponent" category="Electrical" Tags="smallitem,logic,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#424d8f">
  <RegExFindComponent canbeselected="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_output" displayname="connection.setoutput" />
    <input name="set_falseoutput" displayname="connection.setfalseoutput" />
  </ConnectionPanel>
  [...]
</Item>
```

