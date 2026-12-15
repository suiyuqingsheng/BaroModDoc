---
lang: zh
title: "Propulsion"
---

# Propulsion


## 属性 {#attributes}

| 属性         | 类型           | 默认值 | 描述                                                                 |
| ------------ | -------------- | ------ | -------------------------------------------------------------------- |
| UsableIn     | UseEnvironment | Both   | 该物品可在空气中、水下或两者皆可使用。                               |
| Force        | float          | 0      | 沿物品指向的方向施加到使用者身体上的力。                             |
| FixedForce   | Vector2        | "0,0"  | 沿固定方向施加到使用者身体上的力（例如 "0,10" 将始终施加向上的力）。 |
| MaxVelocity  | float          | 64     | 可施加给用户的最大速度（若用户已经达到此速度，则不再施加力）         |
| ApplyToHands | bool           | true   | 若物品被握在 RightHand 或 LeftHand 中，则在该处施加额外力            |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="extinguisher" category="Equipment" Tags="mediumitem,fireextinguisher,provocative" cargocontaineridentifier="metalcrate" Scale="0.5" impactsoundtag="impact_metal_light" donttransferbetweensubs="true">
  <Propulsion force="-80" usablein="water" particles="bubbles" />
  [...]
</Item>
```

