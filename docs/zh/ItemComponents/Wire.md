---
lang: zh
title: "Wire"
---

# Wire


## 属性 {#attributes}

| 属性           | 类型  | 默认值 | 描述                                                                                                                                                       |
| -------------- | ----- | ------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Width          | float | 0.3    |                                                                                                                                                            |
| MaxLength      | float | 5000   | The maximum distance the wire can extend (in pixels).                                                                                                      |
| HiddenInGame   | bool  | false  | If enabled, the wire will not be visible in connection panels outside the submarine editor.                                                                |
| NoAutoLock     | bool  | false  | If enabled, this wire will be ignored by the "Lock all default wires" setting.                                                                             |
| UseSpriteDepth | bool  | false  | If enabled, this wire will use the sprite depth instead of a constant depth.                                                                               |
| DropOnConnect  | bool  | true   | If disabled, the wire will not be dropped from the inventory it's in when connected from both ends. Used in circuit box to store the wires inside the box. |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="wire" category="Electrical" Tags="smallitem,wire,electricalwire" maxstacksize="32" maxstacksizecharacterinventory="8" spritecolor="210,215,218,255" InventoryIconColor="210,215,218,255" canbepicked="true" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light">
  <Wire />
  [...]
</Item>
```

