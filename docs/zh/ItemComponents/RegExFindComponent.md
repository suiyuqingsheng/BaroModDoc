---
lang: zh
title: "RegExFindComponent"
---

# RegExFindComponent


## 属性 {#attributes}

| 属性                    | 类型   | 默认值 | 描述                                                                                                                                   |
| ----------------------- | ------ | ------ | -------------------------------------------------------------------------------------------------------------------------------------- |
| MaxOutputLength         | int    | 200    | The maximum length of the output string. Warning: Large values can lead to large memory usage or networking issues.                    |
| Output                  | string | "1"    | The signal this item outputs when the received signal matches the regular expression.                                                  |
| UseCaptureGroup         | bool   | false  | Should the component output a value of a capture group instead of a constant signal.                                                   |
| OutputEmptyCaptureGroup | bool   | false  | Should the component output the value of a capture group even if it's empty?                                                           |
| FalseOutput             | string | "0"    | The signal this item outputs when the received signal does not match the regular expression.                                           |
| ContinuousOutput        | bool   | true   | Should the component keep sending the output even after it stops receiving a signal, or only send an output when it receives a signal. |
| Expression              | string | ""     | The regular expression used to check the incoming signals.                                                                             |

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

