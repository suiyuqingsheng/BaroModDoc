---
lang: zh
title: "Rope"
---

# Rope


## 属性 {#attributes}

| 属性                            | 类型    | 默认值            | 描述                                                                           |
| ------------------------------- | ------- | ----------------- | ------------------------------------------------------------------------------ |
| SnapAnimDuration                | float   | 1                 |                                                                                |
| ProjectilePullForce             | float   | 0                 | 用于拉动与绳子相连的射弹的力的大小。                                           |
| TargetPullForce                 | float   | 0                 | 用于拉动与绳子相连的目标的力的大小。                                           |
| SourcePullForce                 | float   | 0                 | 用于拉动与绳子相连的源的力的大小。                                             |
| MaxLength                       | float   | 1000              | 源物品可以离射弹多远而不致使绳子断裂。                                         |
| MinPullDistance                 | float   | 200               | 在多大距离时不再施加拉力？                                                     |
| MaxAngle                        | float   | 360               | 从源到目标的最大角度，超出则绳子断裂。                                         |
| SnapOnCollision                 | bool    | true              | 绳子与结构/潜艇碰撞时是否应断裂（否则会直接穿过）。                            |
| SnapWhenNotAimed                | bool    | true              | 角色放下瞄准时绳子是否应断裂？                                                 |
| SnapWhenWeaponFiredAgain        | bool    | true              | 发射该绳子的武器再次开火时，绳子是否应断裂？即该武器是否可以同时发出多条绳子？ |
| BarrelLengthMultiplier          | float   | 0.9               | 确定绳子起点时对枪管长度的乘数。                                               |
| TargetMinMass                   | float   | 30                | 目标将源拉向自身所需的质量阈值。静态和运动学目标始终被视为足够重。             |
| LerpForces                      | bool    | false             |                                                                                |
| IncreaseForceForEscapingTargets | bool    | true              | 是否应动态调整力，使目标更难挣脱拉力？                                         |
| SpriteWidth                     | int     | 5                 |                                                                                |
| SpriteColor                     | Color   | "255,255,255,255" |                                                                                |
| Tile                            | bool    | false             |                                                                                |
| Origin                          | Vector2 | "0.5,0.5"         |                                                                                |
| BreakFromMiddle                 | bool    | true              |                                                                                |
| ReelSoundPitchSlide             | Vector2 | "1.0, 1.0"        | 收绳时，音高（Pitch）根据绳子长度从 X 滑动到 Y。                               |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="spear" category="Weapon" maxstacksize="32" maxstacksizecharacterinventory="6" interactthroughwalls="true" cargocontaineridentifier="metalcrate" tags="mediumitem,harpoonammo,handheldammo" Scale="0.5" impactsoundtag="impact_metal_light">
  <Rope sourcepullforce="300" targetpullforce="150" projectilepullforce="5" maxlength="1500" snaponcollision="false" spritewidth="3" tile="true" origin="0.05,0.5" targetminmass="10" lerpforces="true" snapanimduration="0.5" ReelSoundPitchSlide="1.0,2.25">
    <Sprite texture="Content/Map/Thalamus/thalamus.png" sourcerect="617,352,174,32" depth="0.57" origin="0.5,0.5" />
    <SnapSound file="Content/Items/Weapons/HarpoonGun1.ogg" range="500" frequencymultiplier="3.0,4.0" />
    <ReelSound file="Content/Items/Weapons/WEAPON_harpoonGunReelLoop.ogg" range="1000" />
    <!-- Snap after 1 seconds if not stuck to anything -->
    <StatusEffect type="OnUse" target="This" Snapped="true" delay="1" checkconditionalalways="true">
      <Conditional targetitemcomponent="Projectile" IsStuckToTarget="false" />
    </StatusEffect>
  </Rope>
  <Projectile characterusable="false" launchimpulse="5" sticktocharacters="true" sticktoitems="true" sticktostructures="true" sticktodeflective="true" sticktodoors="false" sticktolighttargets="true">
    <Attack structuredamage="15" itemdamage="15" targetforce="20" severlimbsprobability="0.1">
      <Affliction identifier="lacerations" strength="35" />
      <Affliction identifier="bleeding" strength="35" />
      <Affliction identifier="stun" strength="0.5" />
    </Attack>
    <StatusEffect type="OnActive" target="UseTarget,This" checkconditionalalways="true" comparison="And" disabledeltatime="true">
      <Conditional Snapped="false" />
      <Conditional mass="lt 30" />
      <Affliction identifier="drag" strength="1" />
    </StatusEffect>
  </Projectile>
  [...]
</Item>
```

