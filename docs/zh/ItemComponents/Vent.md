---
lang: zh
title: "Vent"
---

# Vent


## 属性 {#attributes}

| 属性                                 | 类型   | 默认值 | 描述                                                                                                                           |
| ------------------------------------ | ------ | ------ | ------------------------------------------------------------------------------------------------------------------------------ |
| MaxOxygenFlowToOtherVents            | float  | 0.0    |                                                                                                                                |
| ShouldOxygenFlowToHull               | bool   | true   | 来自通风口的氧气是否应提高其所在船体舱室的氧气水平？                                                                           |
| FixedOxygenConsumptionFromOtherVents | float  | 0.0    | 使通风口从关联通风口抽取固定量的氧气，而不论此通风口所在舱室的氧气水平如何。                                                   |
| LinkWithOtherVentsIdOrTag            | string | ""     | 此物品生成时，自动关联具有指定标签或 id 的所有通风口。注意会清除先前的所有连接，这意味着通过潜艇编辑器手动放置的连接将会丢失。 |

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

