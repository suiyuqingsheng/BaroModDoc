---
lang: zh
title: "Pickable"
---

# Pickable


## 属性 {#attributes}

此组件支持以下定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item nameidentifier="defensebotspawner" identifier="placeabledefensebotspawner" descriptionidentifier="" category="Machine">
  <Pickable slots="Any">
    <StatusEffect type="Always" targettype="This">
      <RemoveItem />
      <SpawnCharacter speciesname="Defensebot" inheritteam="true" />
    </StatusEffect>
  </Pickable>
  [...]
</Item>
```

