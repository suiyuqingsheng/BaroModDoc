---
lang: zh
title: "RemoteController"
---

# RemoteController


## 属性 {#attributes}

| 属性         | 类型       | 默认值 | 描述                                                     |
| ------------ | ---------- | ------ | -------------------------------------------------------- |
| Target       | Identifier | ""     | Tag or identifier of the item that should be controlled. |
| OnlyInOwnSub | bool       | false  |                                                          |
| Range        | float      | 10000  |                                                          |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="reactorpda" category="Equipment" Tags="smallitem" cargocontaineridentifier="metalcrate" allowasextracargo="true" scale="0.5" impactsoundtag="impact_metal_light">
  <RemoteController target="reactor" onlyinownsub="true" msg="ItemMsgInteractSelect" AllowInGameEditing="false" drawhudwhenequipped="true" />
  [...]
</Item>
```

