---
lang: zh
title: "TriggerComponent"
---

# TriggerComponent


## 属性 {#attributes}

| 属性                              | 类型    | 默认值                 | 描述                                                                                                                          |
| --------------------------------- | ------- | ---------------------- | ----------------------------------------------------------------------------------------------------------------------------- |
| Force                             | float   | 0                      | 施加到触发实体的最大力。                                                                                                      |
| DirectionalForce                  | Vector2 | "0,0"                  | 施加到触发实体的最大方向力。                                                                                                  |
| RelativeDirectionalForce          | bool    | false                  | 若为 true，DirectionalForce 相对于目标与物品之间的角度，类似于 Force。<br/>若为 false，则始终相对于物品的旋转朝同一方向推动。 |
| VerticalForce                     | bool    | true                   | 若为 false，则不会施加垂直方向的力。                                                                                          |
| HorizontalForce                   | bool    | true                   | 若为 false，则不会施加水平方向的力。                                                                                          |
| DistanceBasedForce                | bool    | false                  | 决定触发者离触发器中心越近时力是否越大。                                                                                      |
| ForceFluctuation                  | bool    | false                  | 决定力是随时间波动还是保持恒定。                                                                                              |
| MaxVelocity                       | float   | MaxPhysicsBodyVelocity | 这些力能将目标加速到的最大速度。                                                                                              |
| ForceFluctuationStrength          | float   | 1                      | 波动对力的影响程度。1 为最大波动，0 为无波动。                                                                                |
| ForceFluctuationFrequency         | float   | 1                      | 力波动的速度（每秒周期数）。                                                                                                  |
| ForceFluctuationInterval          | float   | 0.01                   | 计算力波动的间隔时间（秒）。                                                                                                  |
| Radius                            | float   | 0                      |                                                                                                                               |
| Width                             | float   | 0                      |                                                                                                                               |
| Height                            | float   | 0                      |                                                                                                                               |
| BodyOffset                        | Vector2 | "0,0"                  |                                                                                                                               |
| ApplyEffectsToCharactersInsideSub | bool    | false                  |                                                                                                                               |
| MoveOutsideSub                    | bool    | false                  |                                                                                                                               |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="pipeweakpoint1_water" nameidentifier="pipeweakpoint" category="Misc" tags="weakpoint,pipeweakpoint" linkable="true" allowedlinks="valve" scale="0.5" damagedbyexplosions="true" receivesubmarineimpacts="true" impacttolerance="6.5" impactdamage="2" impactdamageprobability="0.2">
  <TriggerComponent updatewhenbroken="true" triggeredby="Character,Item" relativedirectionalforce="true" verticalforce="false" directionalforce="-180,0" distancebasedforce="true">
    <IsActiveConditional targetitemcomponent="Pump" currflow="gt 0" />
    <Conditional IsPlayer="false" />
    <Attack onlyhumans="true">
      <Affliction identifier="slow" strength="30" />
    </Attack>
    <TriggerComponent updatewhenbroken="true" triggeredby="Character" radius="75" relativedirectionalforce="true" ForceFluctuation="true" ForceFluctuationStrength="0.75" ForceFluctuationInterval="1.0" directionalforce="-200,0" />
  </TriggerComponent>
  <TriggerComponent updatewhenbroken="true" triggeredby="Character" relativedirectionalforce="true" verticalforce="false" directionalforce="-250,0" distancebasedforce="true">
    <IsActiveConditional targetitemcomponent="Pump" currflow="gt 0" />
    <Conditional IsPlayer="true" />
    <Attack onlyhumans="true">
      <Affliction identifier="slow" strength="30" />
    </Attack>
    <TriggerComponent updatewhenbroken="true" triggeredby="Character" radius="75" relativedirectionalforce="true" ForceFluctuation="true" ForceFluctuationStrength="0.2" ForceFluctuationInterval="1.0" directionalforce="-450,0" />
  </TriggerComponent>
  [...]
</Item>
```

