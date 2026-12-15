---
lang: zh
title: "Attack"
---

# Attack


## Attack
攻击用于对角色、结构和物品造成伤害。
它们可以在物品的武器组件或角色的肢体定义中定义。
当玩家控制怪物或拥有某些附肢（例如 husk 尾刺）时，也可以使用肢体攻击。


### 属性 {#attributes}

| 属性                         | 类型                  | 默认值           | 描述                                                                                                                                               |
| ---------------------------- | --------------------- | ---------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| StructureSoundType           | string                | "StructureBlunt" | 攻击击中结构时发出的音效名称。                                                                                                                     |
| Context                      | AttackContext         | Any              | 攻击仅在此情境下使用。                                                                                                                             |
| TargetType                   | AttackTarget          | Any              | 攻击是否只以特定目标为目标？                                                                                                                       |
| TargetLimbType               | LimbType              | None             | 攻击瞄准哪个肢体？如果未定义或设为 none，则使用最近的肢体（默认）。                                                                                |
| HitDetectionType             | HitDetection          | Distance         | 碰撞检测更精确，但只影响与肢体接触的目标。                                                                                                         |
| AfterAttack                  | AIBehaviorAfterAttack | FallBack         | 攻击后 AI 偏好的行为。                                                                                                                             |
| AfterAttackDelay             | float                 | 0                | 执行攻击后做出反应前的延迟。                                                                                                                       |
| Reverse                      | bool                  | false            | AI 使用此攻击瞄准时是否尝试转身？                                                                                                                  |
| SnapRopeOnNewAttack          | bool                  | true             | 选择新攻击时，连接到此肢体的绳索是否应断裂？                                                                                                       |
| Retreat                      | bool                  | false            | AI 使用此攻击瞄准时是否尝试远离目标？最好与 PassiveAggressive 行为结合使用。                                                                       |
| Range                        | float                 | 0                | AI 尝试攻击前，攻击肢体到目标的最小距离。                                                                                                          |
| DamageRange                  | float                 | 0                | 攻击肢体到目标造成伤害的最小距离。在基于距离的命中检测中，只要目标进入伤害范围就会登记命中，除非攻击持续时间已经结束。                             |
| MinRange                     | float                 | 0                | 敌人 AI 用来确定攻击命中所需的最小距离。                                                                                                           |
| Duration                     | float                 | 0.25             | 对攻击持续时间的近似值。实际上定义了可以登记命中的时间窗口。如果设置得太低，攻击可能无法及时命中目标。                                             |
| CoolDown                     | float                 | 5                | AI 在两次攻击之间等待的时间。                                                                                                                      |
| SecondaryCoolDown            | float                 | 0                | 用作不同类型攻击之间的攻击冷却。若设为 0 则不起作用。                                                                                              |
| CoolDownRandomFactor         | float                 | 0                | 应用于所有冷却的随机因子。示例：0.1 -> 增加一个介于冷却时间的 -10% 到 10% 之间的随机值。最小 0（默认），最大 1（极端情况下可能使冷却失效或翻倍）。 |
| FullSpeedAfterAttack         | bool                  | false            | 设为 true 时，敌人 AI 在攻击冷却期间使用快速移动动画。                                                                                             |
| StructureDamage              | float                 | 0                | 攻击对潜艇墙壁造成的伤害。                                                                                                                         |
| EmitStructureDamageParticles | bool                  | true             | 用攻击损坏结构时是否产生伤害粒子。                                                                                                                 |
| ItemDamage                   | float                 | 0                | 攻击对物品造成的伤害。                                                                                                                             |
| Penetration                  | float                 | 0                | 击中带护甲的身体部位（偏转肢体）时忽略的伤害减免百分比。                                                                                           |
| LevelWallDamage              | float                 | 0                | 攻击对关卡墙壁造成的伤害。                                                                                                                         |
| Ranged                       | bool                  | false            | 设置攻击是否为远程攻击。                                                                                                                           |
| AvoidFriendlyFire            | bool                  | false            | 启用后，当有友方角色挡在中间时不会发动攻击。仅影响远程攻击。                                                                                       |
| RequiredAngle                | float                 | 20               | 敌人 AI 用来确定攻击触发所需瞄准的精确度。仅影响远程攻击。                                                                                         |
| RequiredAngleToShoot         | float                 | 0                | 默认使用与 RequiredAngle 相同的值。如果你想允许选中攻击但直到角度更小才射击时使用。仅影响远程攻击。                                                |
| AimRotationTorque            | float                 | 0                | 攻击肢体向目标旋转的程度。默认 0 = 不旋转。仅影响远程攻击。                                                                                        |
| RotationLimbIndex            | int                   | -1               | 引用应用瞄准旋转的肢体。默认与攻击肢体相同。仅影响远程攻击。                                                                                       |
| SwayAmount                   | float                 | 0                | 瞄准时手持武器前后晃动的程度。仅影响使用远程武器（物品）的怪物。默认 0 表示武器完全不晃动。                                                        |
| SwayFrequency                | float                 | 5                | 瞄准时手持武器前后晃动的频率。仅影响使用远程武器（物品）的怪物。                                                                                   |
| Stun                         | float                 | 0                | 旧版兼容支持。请使用 Afflictions。                                                                                                                 |
| OnlyHumans                   | bool                  | false            | 只能伤害人类。                                                                                                                                     |
| ApplyForceOnLimbs            | string                | ""               | 要施加力的肢体索引列表。                                                                                                                           |
| Force                        | float                 | 0                | 施加到攻击肢体（或通过 ApplyForceOnLimbs 定义的肢体）。力的方向朝向被攻击的目标。                                                                  |
| RootForceWorldStart          | Vector2               | "0.0, 0.0"       | 施加到主肢体。使用世界空间坐标（即 0, 1 会让角色稍微向上推）。会考虑攻击者的朝向。                                                                 |
| RootForceWorldMiddle         | Vector2               | "0.0, 0.0"       | 施加到主肢体。使用世界空间坐标（即 0, 1 会让角色稍微向上推）。会考虑攻击者的朝向。                                                                 |
| RootForceWorldEnd            | Vector2               | "0.0, 0.0"       | 施加到主肢体。使用世界空间坐标（即 0, 1 会让角色稍微向上推）。会考虑攻击者的朝向。                                                                 |
| RootTransitionEasing         | TransitionMode        | Linear           | 施加到主肢体。所施加力的过渡平滑方式。                                                                                                             |
| Torque                       | float                 | 0                | 施加到攻击肢体（或通过 ApplyForceOnLimbs 定义的肢体）                                                                                              |
| ApplyForcesOnlyOnce          | bool                  | false            | 仅在攻击存续期间施加一次力。                                                                                                                       |
| TargetImpulse                | float                 | 0                | 施加到攻击命中的目标。冲量方向从该肢体指向目标（使用负值可将目标拉近）。                                                                           |
| TargetImpulseWorld           | Vector2               | "0.0, 0.0"       | 施加到目标，使用世界空间坐标（即 0, -1 会将目标向下推）。会考虑攻击者的朝向。                                                                      |
| TargetForce                  | float                 | 0                | 施加到攻击命中的目标。力的方向从该肢体指向目标（使用负值可将目标拉近）。                                                                           |
| TargetForceWorld             | Vector2               | "0.0, 0.0"       | 施加到目标，使用世界空间坐标（即 0, -1 会将目标向下推）。会考虑攻击者的朝向。                                                                      |
| SubmarineImpactMultiplier    | float                 | 1                | 影响肢体击中潜艇时造成的撞击效果强度。                                                                                                             |
| SeverLimbsProbability        | float                 | 0                | 攻击导致目标肢体被切断的概率。                                                                                                                     |
| Priority                     | float                 | 0                | 敌人 AI 在选择攻击时用来确定优先级。当角色禁用随机攻击时，会与距离相乘来决定使用哪种攻击。做决定时只会考虑当前有效的攻击。                         |
| Blink                        | bool                  | false            | 攻击执行时在攻击肢体上触发 'blink' 动画。例如深渊怪物用它在攻击时闭合颚部。                                                                        |



### 元素 {#elements}

| 元素            | 类型                                             | 描述                                                                                                                                               |
| --------------- | ------------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| particleemitter | ParticleEmitter                                  | 攻击造成伤害时使用的粒子发射器。                                                                                                                   |
| sound           | RoundSound                                       | 攻击造成伤害时播放的声音。                                                                                                                         |
| statuseffect    | [StatusEffect](StatusEffect.md) | 攻击触发时应用的 StatusEffect。<br/>'OnUse' 类型的 StatusEffect 总是执行，'OnFailure' 仅在攻击未造成伤害时执行，'OnSuccess' 在造成某些伤害时执行。 |


