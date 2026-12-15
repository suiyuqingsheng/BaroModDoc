---
lang: zh
title: "Wire"
---

# Wire


## 属性 {#attributes}

| 属性           | 类型  | 默认值 | 描述                                                                                 |
| -------------- | ----- | ------ | ------------------------------------------------------------------------------------ |
| Width          | float | 0.3    |                                                                                      |
| MaxLength      | float | 5000   | 电线可延伸的最大距离（像素）。                                                       |
| HiddenInGame   | bool  | false  | 如果启用，电线在潜艇编辑器之外的连接面板中将不可见。                                 |
| NoAutoLock     | bool  | false  | 如果启用，此电线将被“锁定所有默认电线”设置忽略。                                     |
| UseSpriteDepth | bool  | false  | 如果启用，此电线将使用精灵深度而非固定深度。                                         |
| DropOnConnect  | bool  | true   | 如果禁用，当电线两端都连接时不会从所在物品栏中掉落。用于电路盒，以将电线存放在盒内。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="wire" category="Electrical" Tags="smallitem,wire,electricalwire" maxstacksize="32" maxstacksizecharacterinventory="8" spritecolor="210,215,218,255" InventoryIconColor="210,215,218,255" canbepicked="true" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light">
  <Wire />
  [...]
</Item>
```

