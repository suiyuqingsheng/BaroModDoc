---
lang: zh
title: "CombatAction"
---

# CombatAction

使 NPC 切换到战斗状态\(可选不同的行为类型，例如进攻、逮捕或撤退\)。

## 属性 {#attributes}

| 属性            | 类型                         | 默认值    | 描述                                                                                       |
| --------------- | ---------------------------- | --------- | ------------------------------------------------------------------------------------------ |
| CombatMode      | AIObjectiveCombat.CombatMode | Offensive | NPC 应切换到哪种战斗模式（Defensive、Offensive、Arrest、Retreat、None）？                  |
| IsInstigator    | bool                         | false     | 这个 NPC 是否挑起了战斗（作为攻击方）？攻击挑起者不会降低声望，也不会触发前哨站安保。      |
| GuardReaction   | AIObjectiveCombat.CombatMode | None      | 守卫如何应对该角色攻击他人？                                                               |
| WitnessReaction | AIObjectiveCombat.CombatMode | None      | 其他 NPC 如何应对该角色攻击他人？                                                          |
| NPCTag          | Identifier                   | ""        | 要切换到战斗模式的 NPC 的标签。                                                            |
| EnemyTag        | Identifier                   | ""        | NPC 应攻击的角色的标签。                                                                   |
| CoolDown        | float                        | 120       | NPC “冷却”（停止攻击）所需的时间。                                                         |
| AbandonOnReset  | bool                         | true      | 当 GoTo 动作使事件跳转到其他节点时，事件动作会重置。事件重置时，NPC 是否应恢复为正常状态？ |



