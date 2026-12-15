---
lang: zh
title: "Quality"
---

# Quality


## 属性 {#attributes}

| 属性         | 类型 | 默认值 | 描述 |
| ------------ | ---- | ------ | ---- |
| QualityLevel | int  | 0      |      |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="cymbals" category="Misc" tags="smallitem,clowns,provocativetohumanai" scale="0.5" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light">
  <Quality>
    <QualityStat stattype="Condition" value="0.2" />
  </Quality>
  <RangedWeapon reload="10">
    <sound type="OnUse" file="Content/Items/Jobgear/Clown/ITEM_cymbalMono.ogg" range="3000" volume="10" SoundSelectionMode="All" />
    <sound type="OnUse" file="Content/Items/Jobgear/Clown/ITEM_cymbalStereo.ogg" range="1500" volume="1" />
    <StatusEffect type="OnUse" target="This" condition="-10" disabledeltatime="true">
      <Explosion range="500.0" force="5.0" shockwave="true" smoke="false" flames="false" flash="false" sparks="false" underwaterbubble="false" camerashake="6.0" />
    </StatusEffect>
    <StatusEffect type="OnUse" duration="10" target="NearbyCharacters" range="500" camerashake="5" setvalue="true">
      <Affliction identifier="hallucinatingshortduration" strength="25" />
    </StatusEffect>
  </RangedWeapon>
  [...]
</Item>
```

