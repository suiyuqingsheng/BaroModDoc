---
lang: zh
title: "Vent"
---

# Vent


## 属性 {#attributes}

| 属性                                 | 类型   | 默认值 | 描述                                                                                                                                                                                                            |
| ------------------------------------ | ------ | ------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| MaxOxygenFlowToOtherVents            | float  | 0.0    |                                                                                                                                                                                                                 |
| ShouldOxygenFlowToHull               | bool   | true   | Should oxygen from the vent increase the oxygen level of the hull it is in?                                                                                                                                     |
| FixedOxygenConsumptionFromOtherVents | float  | 0.0    | Makes the vent pull a fixed amount of oxygen from linked vents, regardless of this vent's hull oxygen level.                                                                                                    |
| LinkWithOtherVentsIdOrTag            | string | ""     | Automatically links any vents that have the specified tag or id when this item spawns. Note that any previous links are cleared, meaning that manually placed links done through the submarine editor are lost. |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="intakevent" tags="intakevent" width="143" height="143" category="Machine" linkable="true" allowedlinks="vent,oxygentankrefiller" scale="0.5">
  <Vent MaxOxygenFlowToOtherVents="10000" LinkWithOtherVentsIdOrTag="vent,oxygentankrefiller">
    <Upgrade gameversion="1.15.19.0" LinkWithOtherVentsIdOrTag="vent,oxygentankrefiller" />
  </Vent>
  [...]
</Item>
```

