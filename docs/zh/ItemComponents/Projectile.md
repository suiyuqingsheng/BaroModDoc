---
lang: zh
title: "Projectile"
---

# Projectile


## 属性 {#attributes}

| 属性                                   | 类型  | 默认值                          | 描述                                                                                                                                                        |
| -------------------------------------- | ----- | ------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| LaunchImpulse                          | float | 10                              | 物品发射时施加到其物理体上的冲量。数值越高，射弹速度越快。                                                                                                  |
| ImpulseSpread                          | float | 0                               | 用于为发射冲量添加随机偏差的随机百分比修正系数。                                                                                                            |
| LaunchRotation                         | float | 0                               | 物品发射时相对于武器朝向的旋转角度（单位：度）。                                                                                                            |
| DoesStick                              | bool  | false                           | 设为 true 时，物品可以粘附到它命中的任何目标上。                                                                                                            |
| StickToCharacters                      | bool  | false                           | 射弹是否可以粘附到角色上。                                                                                                                                  |
| StickToStructures                      | bool  | false                           | 射弹是否可以粘附到墙壁上。                                                                                                                                  |
| StickToItems                           | bool  | false                           | 射弹是否可以粘附到物品上。                                                                                                                                  |
| StickToDoors                           | bool  | false                           | 射弹是否可以粘附到门上。注意：可能导致问题。                                                                                                                |
| StickToDeflective                      | bool  | false                           | 物品是否可以粘附到会偏转的目标上。                                                                                                                          |
| StickToLightTargets                    | bool  | false                           |                                                                                                                                                             |
| GoThroughLightTargets                  | bool  | false                           |                                                                                                                                                             |
| LightTargetMassThreshold               | float | -1                              | 禁用 StickToLightTargets 时可粘附目标的最小质量。默认为射弹质量的一半。                                                                                     |
| Hitscan                                | bool  | false                           | 命中扫描（hitscan）射弹会向前投射一条射线，并立即命中射线所触及的任何物体。建议对子弹等速度极快的射弹使用命中扫描，因为使用极高的发射速度可能导致物理异常。 |
| HitScanCount                           | int   | 1                               | 射弹发射时应执行多少次命中扫描。多次命中扫描可用于模拟同时发射多枚射弹的武器（例如霰弹枪），而无需实际使用多个射弹物品。                                    |
| MaxTargetsToHit                        | int   | 1                               | 射弹在停止前可以命中的目标数量。                                                                                                                            |
| HitScanMaxRange                        | float | Same as HitScanAbsoluteMaxRange | 命中扫描射弹在距离发射点多远时仍能造成伤害？默认值：50000（像素），这也是最大值。对于非命中扫描的射弹，请使用 DeactivationTime                              |
| MaxStructuresToHit                     | int   | -1                              | 射弹在停止前可以命中的墙壁或门的数量。若未设置，默认为 MaxTargetsToHit。                                                                                    |
| MaxCharactersToHit                     | int   | -1                              | 射弹在停止前可以命中的角色数量。若未设置，默认为 MaxTargetsToHit。                                                                                          |
| RemoveOnHit                            | bool  | false                           | 物品命中物体时是否应被删除。                                                                                                                                |
| Spread                                 | float | 0                               | 施加到射弹发射角度上的随机散布（单位：度）。                                                                                                                |
| StaticSpread                           | bool  | false                           | 用固定散布覆盖随机散布；各射弹发射时彼此之间的夹角相等。仅在发射多枚射弹时适用。                                                                            |
| FriendlyFire                           | bool  | true                            |                                                                                                                                                             |
| DeactivationTime                       | float | 0                               |                                                                                                                                                             |
| StickDuration                          | float | 0                               |                                                                                                                                                             |
| MaxJointTranslation                    | float | -1                              |                                                                                                                                                             |
| JointBreakPoint                        | float | 1000                            |                                                                                                                                                             |
| Prismatic                              | bool  | true                            |                                                                                                                                                             |
| IgnoreProjectilesWhileActive           | bool  | false                           | 仅当希望射弹被射出时忽略与其他射弹的碰撞时才启用。若物品未设置为会被射弹伤害，则此项没有任何效果。                                                          |
| IgnoreProjectilesOfSameTypeWhileActive | bool  | false                           | 与 IgnoreProjectilesWhileActive 类似，但使射弹只忽略与同类型射弹的碰撞。                                                                                    |
| DamageDoors                            | bool  | false                           |                                                                                                                                                             |
| DamageUser                             | bool  | false                           | 射弹是否可以命中使用者？通常应禁用，除非该射弹是例如由射弹撞击产生的破片之类的东西。                                                                        |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="deepdiverduck" category="Misc" Tags="smallitem,traitormissionitem" maxstacksize="1" impacttolerance="4" inventoryiconcolor="110,120,110,255" spritecolor="110,120,110" impactsoundtag="impact_metal_heavy">
  <Projectile characterusable="false" launchimpulse="0.0" sticktocharacters="false">
    <Attack structuredamage="5">
      <Affliction identifier="blunttrauma" strength="5" />
      <Affliction identifier="stun" strength="0.5" />
      <StatusEffect type="OnUse" target="UseTarget">
        <Conditional entitytype="eq Character" />
        <Sound file="Content/Items/Weapons/Smack1.ogg" selectionmode="random" range="500" />
        <Sound file="Content/Items/Weapons/Smack2.ogg" range="500" />
      </StatusEffect>
      <StatusEffect type="OnUse" target="Limb" targetLimbs="Head">
        <Affliction identifier="concussion" strength="10" />
        <Affliction identifier="stun" strength="5" />
      </StatusEffect>
    </Attack>
  </Projectile>
  <Throwable slots="Any,RightHand,LeftHand" holdpos="0,0" handle1="0,0" throwforce="3.5" msg="ItemMsgPickUpSelect">
    <StatusEffect type="OnSecondaryUse" target="This" delay="0.1">
      <Use />
    </StatusEffect>
  </Throwable>
  [...]
</Item>
```

