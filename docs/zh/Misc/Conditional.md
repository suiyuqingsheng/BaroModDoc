---
lang: zh
title: "条件"
---
# 条件 {#conditionals}
条件被游戏中的一些机制用来要求一个或多个条件得到满足，这些机制才会生效。例如，某些 StatusEffect 使用条件来确保只有受影响角色仍然存活时才会触发。

使用条件的类：Attack<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Attack.cs "Barotrauma/BarotraumaShared/SharedSource/Characters/Attack.cs")</sup>, ConditionalSprite<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Sprite/ConditionalSprite.cs "Barotrauma/BarotraumaShared/SharedSource/Sprite/ConditionalSprite.cs")</sup>, StatusEffect<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/StatusEffects/StatusEffect.cs "Barotrauma/BarotraumaShared/SharedSource/StatusEffects/StatusEffect.cs")</sup>, CheckConditionalAction<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Events/EventActions/CheckConditionalAction.cs "Barotrauma/BarotraumaShared/SharedSource/Events/EventActions/CheckConditionalAction.cs")</sup>, CheckItemAction<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Events/EventActions/CheckItemAction.cs "Barotrauma/BarotraumaShared/SharedSource/Events/EventActions/CheckItemAction.cs")</sup>, ItemComponent<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Items/Components/ItemComponent.cs "Barotrauma/BarotraumaShared/SharedSource/Items/Components/ItemComponent.cs")</sup>, AbilityConditionCharacter<sup>[Shared](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Talents/Abilities/AbilityConditionals/AbilityConditionData/AbilityConditionCharacter.cs "Barotrauma/BarotraumaShared/SharedSource/Characters/Talents/Abilities/AbilityConditionals/AbilityConditionData/AbilityConditionCharacter.cs")</sup>, DecorativeSprite<sup>[Client](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaClient/ClientSource/Sprite/DecorativeSprite.cs "Barotrauma/BarotraumaClient/ClientSource/Sprite/DecorativeSprite.cs")</sup>, LightSource<sup>[Client](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaClient/ClientSource/Map/Lights/LightSource.cs "Barotrauma/BarotraumaClient/ClientSource/Map/Lights/LightSource.cs")</sup>

## 属性 {#attributes}

| 属性名                             | 描述 |
|-----------------------------------|------|
| 属性或病痛标识符 | 视可用情况而定，检查目标对象的某个属性或某个病痛的强度。<br/><br/>目标对象可用的属性取决于该对象在 [源代码](https://github.com/Regalis11/Barotrauma) 中是如何定义的。<br/><br/>如果元素包含属性 `SkillRequirement="true"`，则不适用此项。 |
| 技能标识符 | 检查目标角色与该属性同名的技能。<br/><br/>仅当元素包含属性 `SkillRequirement="true"` 时适用。 |
| Name | 检查目标的名称。 |
| SpeciesName | 检查目标的物种标识符。仅对角色有效。 |
| SpeciesGroup | 检查目标的物种组。仅对角色有效。 |
| HasTag | 检查目标的标签。仅对物品有效。<br/><br/>使用逗号分隔的列表可以同时检查多个标签。 |
| HasStatusTag | 检查目标当前激活的状态效果的标签。<br/><br/>使用逗号分隔的列表可以同时检查多个标签。 |
| HasSpecifierTag | 检查目标的限定符标签。在原版游戏中，这些是头部索引和性别。更多详情请参阅 human.xml。<br/><br/>使用逗号分隔的列表可以同时检查多个标签。 |
| EntityType | 检查目标的实体类型。<br/><br/>当前支持的值为 "character"、"limb"、"item"、"structure" 和 "null"。 |
| LimbType | 检查目标的肢体类型。参见 Barotrauma.LimbType。 |
| TargetItemComponent | 若设为目标某个 ItemComponent 的名称，则此元素定义的条件会检查该组件的属性。仅对物品有效。 |
| TargetContainer | 若设为 true，则此元素定义的条件会检查包含目标的实体。 |
| TargetSelf | 若设为 true，则此元素定义的条件会检查攻击方角色，而不是被攻击的角色 |
| TargetGrandParent | 若此项和 TargetContainer 都设为 true，则此元素定义的条件会检查包含目标的容器所在的实体。 |
| TargetContainedItem | 若设为 true，则此元素定义的条件会检查目标所包含的物品。仅对物品有效。 |



## 比较运算符 {#comparison-operators}
有几种将属性与值进行比较的方式。要使用的比较运算符可以通过在要比较的值前放置以下之一来指定。

| 运算符                                                | 描述 |
|-------------------------------------------------------|------|
| "e", "eq", "equals"                                   | 要求被检查的属性等于给定值。<br/><br/>未指定运算符时使用的默认运算符。 |
| "ne", "neq", "notequals", "!", "!e", "!eq", "!equals" | 要求被检查的属性不等于给定值。 |
| "lt", "lessthan"                                      | 要求被检查的属性小于给定值。<br/><br/>只能用于与数值型对象属性、病痛强度和技能等级进行比较。 |
| "lte", "lteq", "lessthanequals"                       | 要求被检查的属性小于或等于给定值。<br/><br/>只能用于与数值型对象属性、病痛强度和技能等级进行比较。 |
| "gt", "greaterthan"                                   | 要求被检查的属性大于给定值。<br/><br/>只能用于与数值型对象属性、病痛强度和技能等级进行比较。 |
| "gte", "gteq", "greaterthanequals"                    | 要求被检查的属性大于或等于给定值。<br/><br/>只能用于与数值型对象属性、病痛强度和技能等级进行比较。 |
