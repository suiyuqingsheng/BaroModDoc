---
lang: zh
title: "SwappableProsthetic"
---

# SwappableProsthetic


## 属性 {#attributes}

| 属性           | 类型 | 默认值 | 描述                                                                                                                                         |
| -------------- | ---- | ------ | -------------------------------------------------------------------------------------------------------------------------------------------- |
| ForceMode      | int  | -1     | Can be used to force the prosthetic to stay in a specific mode. -1 = not used.                                                               |
| DrawActiveItem | bool | true   | Should the currently active/equipped item be drawn? May be useful to disable if the equipped item is already visible in the wearable sprite. |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="prostheticbikehornarm" scale="0.55" category="Equipment" tags="smallitem,prosthetic" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light">
  <SwappableProsthetic ForceMode="1" DrawActiveItem="false" />
  <ItemContainer capacity="1" maxstacksize="1" locked="true" drawinventory="false" showcontainedstateindicator="false" removecontaineditemsondeconstruct="true" SpawnWithIdOnce="true" spawnwithid="bikehorn" allowdraganddrop="false" allowswappingcontaineditems="false" />
  [...]
</Item>
```

