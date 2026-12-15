---
lang: zh
title: "SwappableProsthetic"
---

# SwappableProsthetic


## 属性 {#attributes}

| 属性           | 类型 | 默认值 | 描述                                                                                        |
| -------------- | ---- | ------ | ------------------------------------------------------------------------------------------- |
| ForceMode      | int  | -1     | 可用于强制假肢保持在特定模式。-1 = 未使用。                                                 |
| DrawActiveItem | bool | true   | 是否绘制当前激活/装备的物品？若装备的物品已显示在可穿戴物品的精灵图中，则禁用此项可能有用。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="prostheticbikehornarm" scale="0.55" category="Equipment" tags="smallitem,prosthetic" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light">
  <SwappableProsthetic ForceMode="1" DrawActiveItem="false" />
  <ItemContainer capacity="1" maxstacksize="1" locked="true" drawinventory="false" showcontainedstateindicator="false" removecontaineditemsondeconstruct="true" SpawnWithIdOnce="true" spawnwithid="bikehorn" allowdraganddrop="false" allowswappingcontaineditems="false" />
  [...]
</Item>
```

