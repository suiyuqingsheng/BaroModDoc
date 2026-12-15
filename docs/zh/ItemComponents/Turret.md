---
lang: zh
title: "Turret"
---

# Turret


## 属性 {#attributes}

| 属性                                | 类型       | 默认值     | 描述                                                                                                                                                                                                             |
| ----------------------------------- | ---------- | ---------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| FixedFiringPos                      | Vector2    | "0,0"      | 弹丸发射位置相对于基础贴图左上角的坐标（以像素为单位）。若设置此项，射击时将忽略炮管。                                                                                                                           |
| DamageMultiplier                    | float      | 1          | 将炮塔造成的伤害乘以该数值。                                                                                                                                                                                     |
| ProjectileCount                     | int        | 1          | 武器每次开火时发射的弹丸数量。                                                                                                                                                                                   |
| LaunchWithoutProjectile             | bool       | false      | 炮塔能否在没有弹丸的情况下开火（此时仅执行 OnUse 效果和开火动画，并不实际发射任何东西）。                                                                                                                        |
| LaunchWithoutRequiredItemsInLoaders | bool       | true       | 若设为 false，则当关联装填器中定义的 RequiredItems 不存在时，炮塔不会发射。可与 LaunchWithoutProjectile 配合使用，创建不发射实际弹丸（例如使用 RepairTool 发射某种持续光束）但依然要求关联装填器中有弹药的炮塔。 |
| FiringRotationSpeedModifier         | float      | 1          | 炮塔在开火时可旋转的速度（用于蓄力武器）。                                                                                                                                                                       |
| SingleChargedShot                   | bool       | false      | 炮塔是否应始终完全蓄力后才射击。                                                                                                                                                                                 |
| BaseRotation                        | float      | 0          | 炮塔底座的角度（以度为单位）。                                                                                                                                                                                   |
| AIRange                             | float      | 3500       | AI 角色开火时炮塔需要离目标多近。                                                                                                                                                                                |
| MaxAngleOffset                      | float      | 10         | AI 射击时炮塔偏离目标的最大角度（以度为单位）。                                                                                                                                                                  |
| AICurrentTargetPriorityMultiplier   | float      | 1.1        | AI 对当前已选定目标相对于更靠近炮塔的新目标的偏好程度。                                                                                                                                                          |
| AIKeepAimingWhenProjectilesActive   | bool       | false      | 若当前有活跃的弹丸，AI 角色是否应继续用炮塔瞄准，无论其是否断电或耗尽弹药？适用于例如需要用炮塔瞄准的追踪弹药。                                                                                                  |
| AIMinAimDistance                    | float      | -1.0       | 若设置，机器人瞄准时与炮塔的距离必须至少为指定距离，且目标比此距离更近时无法开火。可用于防止机器人在目标非常接近潜艇时，用制导鱼雷或造成范围伤害的武器意外击中潜艇。-1 == 无限制。                               |
| AIMaxActiveProjectiles              | int        | -1         | 若仍有这么多弹丸处于活跃状态，机器人不会发射更多弹丸。若设为 -1，则无限制。                                                                                                                                      |
| MaxActiveProjectiles                | int        | -1         | 若先前发射且仍活跃的弹丸数量达到此上限，炮塔将不会发射更多弹丸。若设为 -1，则弹丸数量无限制。                                                                                                                    |
| Reload                              | float      | 5          | 使用者两次射击之间必须等待的时间。                                                                                                                                                                               |
| ReloadWhenOutOfPower                | float      | 0          | 炮塔耗尽电力时触发的装填时间。可用于例如让持续开火的炮塔在电力耗尽时进入冷却，以防止超级电容器在炮塔开火期间充电时出现 "卡顿"。                                                                                  |
| ShotsPerBurst                       | int        | 1          | 在加入额外间歇前需要发射多少弹丸？可想想双联电磁枪。                                                                                                                                                             |
| DelayBetweenBursts                  | float      | 0          | 连发之间的额外延迟。会加到装填时间上。                                                                                                                                                                           |
| RetractionDurationMultiplier        | float      | 1          | 修改射击后炮管后坐并缩回原位置的持续时间。装填时间也会影响此项。                                                                                                                                                 |
| RecoilTime                          | float      | 0.1        | 发射后后坐力移动炮管的速度。                                                                                                                                                                                     |
| RetractionDelay                     | float      | 0          | 后坐之后、缩回原位之前炮管保持不动的时间。                                                                                                                                                                       |
| RotationLimits                      | Vector2    | "0.0,0.0"  | 炮管可旋转的范围。                                                                                                                                                                                               |
| SpringStiffnessLowSkill             | float      | 5          | 当角色技能不足以操作该物品时，用于旋转炮管的扭矩大小。数值越高，炮管旋转越快。                                                                                                                                   |
| SpringStiffnessHighSkill            | float      | 2          | 当角色技能足以操作该物品时，用于旋转炮管的扭矩大小。数值越高，炮管旋转越快。                                                                                                                                     |
| SpringDampingLowSkill               | float      | 50         | 当角色技能不足以操作该物品时，用于阻碍炮管运动的扭矩大小。数值越高，瞄准越 "灵敏"，可阻止炮管在瞄准方向周围摆动。                                                                                                |
| SpringDampingHighSkill              | float      | 10         | 当角色技能足以操作该物品时，用于阻碍炮管运动的扭矩大小。数值越高，瞄准越 "灵敏"，可阻止炮管在瞄准方向周围摆动。                                                                                                  |
| RotationSpeedLowSkill               | float      | 1          | 角色技能不足以操作时炮管的最大角速度。                                                                                                                                                                           |
| RotationSpeedHighSkill              | float      | 5          | 角色技能足以操作时炮管的最大角速度。                                                                                                                                                                             |
| HudTint                             | Color      | "0,0,0,0"  | 物品被操作时可选的屏幕色调颜色（R,G,B,A）。                                                                                                                                                                      |
| AutoOperate                         | bool       | false      | 炮塔是否应使用 AI 瞄准自动运作？附带一些可在下方调整的可选随机移动。                                                                                                                                             |
| AllowAutoOperateWithWiring          | bool       | false      | 能否通过向炮塔发送信号来启用自动操作功能？                                                                                                                                                                       |
| RandomAimAmount                     | float      | 0          | [自动操作] 炮塔偏离目标随机调整瞄准（而非完美追踪目标）的幅度？以度为单位。                                                                                                                                      |
| RandomAimMinTime                    | float      | 0          | [自动操作] 炮塔偏离目标随机调整瞄准（而非完美追踪目标）的频率？最短等待时间，以秒为单位。                                                                                                                        |
| RandomAimMaxTime                    | float      | 0          | [自动操作] 炮塔偏离目标随机调整瞄准（而非完美追踪目标）的频率？最长等待时间，以秒为单位。                                                                                                                        |
| RandomMovement                      | bool       | false      | [自动操作] 炮塔空闲时是否应随机移动？                                                                                                                                                                            |
| AimDelay                            | bool       | false      | [自动操作] 炮塔瞄准目标时应有延迟还是始终完美瞄准？                                                                                                                                                              |
| TargetCharacters                    | bool       | true       | [自动操作] 炮塔是否应瞄准一般角色？                                                                                                                                                                              |
| TargetMonsters                      | bool       | true       | [自动操作] 炮塔是否应瞄准所有怪物？                                                                                                                                                                              |
| TargetHumans                        | bool       | true       | [自动操作] 炮塔是否应瞄准所有人类（或同一组中的生物，如宠物）？                                                                                                                                                  |
| TargetSubmarines                    | bool       | true       | [自动操作] 炮塔是否应瞄准其他潜艇？                                                                                                                                                                              |
| TargetItems                         | bool       | true       | [自动操作] 炮塔是否应瞄准物品？                                                                                                                                                                                  |
| FriendlyTag                         | Identifier | ""         | [自动操作] 炮塔自动操作时 AI 忽略的 Group 或 SpeciesName。                                                                                                                                                       |
| FriendlyTeamType                    | TeamType   | "OwnSub"   | [自动操作] 炮塔视为友方的 Team。                                                                                                                                                                                 |
| BarrelPos                           | Vector2    | "0,0"      | 炮管相对于基础贴图左上角的位置（以像素为单位）。                                                                                                                                                                 |
| MaxChargeTime                       | float      | 0          | 蓄力型炮塔在能够开火前所需的蓄力时间。                                                                                                                                                                           |
| FiringOffset                        | Vector2    | "0,0"      | 弹丸发射位置相对于变换后的炮管位置（以像素为单位）。                                                                                                                                                             |
| AlternatingFiringOffset             | bool       | false      | 启用后，发射偏移将在左右之间交替（即每次射击翻转偏移的 x 分量）。                                                                                                                                                |
| LaunchImpulse                       | float      | 0          | 施加到弹丸物理体上的冲量（冲量越高，弹丸发射越快）。                                                                                                                                                             |
| Spread                              | float      | 0          | 施加到弹丸发射角度上的随机散布（以度为单位）。                                                                                                                                                                   |
| ShowChargeIndicator                 | bool       | false      | 操作物品时，是否应在屏幕顶部显示已连接电池/超级电容器的电量。                                                                                                                                                    |
| ShowProjectileIndicator             | bool       | false      | 操作物品时，是否应在屏幕顶部显示可用弹药。                                                                                                                                                                       |
| RecoilDistance                      | float      | 0          | 炮塔开火时炮管 "后坐" 的距离（以像素为单位）。                                                                                                                                                                   |
| SpinningBarrelDistance              | float      | 0          | 旋转炮管旋转的距离。仅在创建了旋转炮管时使用。                                                                                                                                                                   |
| HideBarrelWhenBroken                | bool       | false      |                                                                                                                                                                                                                  |
| ChargeSoundWindupPitchSlide         | Vector2    | "0.5, 1.5" | 音高在蓄力时间内从 X 滑动到 Y                                                                                                                                                                                    |
| RailSpriteSpin                      | float      | 0          | 设置后，炮塔蓄力时 railsprite 会旋转。默认情况下它仅随炮塔旋转。峰值角速度，单位为弧度每秒。最终值受蓄力比例修正。                                                                                               |

此组件还支持以下组件定义的属性：[Powered](Powered.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="turrethardpoint" Tags="turret,hardpoint,smallturret" showinstatusmonitor="false" category="Machine,Weapon" subcategory="subweapons" interactthroughwalls="true" Scale="0.5" interactdistance="10" spritecolor="1.0,1.0,1.0,1.0" linkable="true" allowedlinks="turretammosource,turretcover" FocusOnSelected="true">
  <Turret rotationlimits="180,360" projectilecount="0" canbeselected="false" characterusable="false" linkable="true" barrelpos="128,-50">
    <LightComponent LightColor="1.0,0.8,0.8,1.0" Flicker="0.0" range="2500" IsOn="true" drawbehindsubs="true" ignorecontinuoustoggle="true" InheritParentIsActive="false">
      <LightTexture texture="Content/Lights/alphaOne.png" />
    </LightComponent>
  </Turret>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="power_in" displayname="connection.powerin" />
    <input name="position_in" displayname="connection.turretaimingin" />
    <input name="trigger_in" displayname="connection.turrettriggerin" />
    <input name="toggle_light" displayname="connection.togglelight" />
    <input name="set_light" displayname="connection.setlight" />
    <input name="set_auto_operate" displayname="connection.setautooperate" />
    <input name="toggle_auto_operate" displayname="connection.toggleautooperate" />
  </ConnectionPanel>
  [...]
</Item>
```

