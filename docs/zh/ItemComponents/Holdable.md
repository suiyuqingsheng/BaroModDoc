---
lang: zh
title: "Holdable"
---

# Holdable


## 属性 {#attributes}

| 属性                            | 类型       | 默认值                            | 描述                                                                                                                                                                                                                                |
| ------------------------------- | ---------- | --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| CanPush                         | bool       | true                              | 物品当前是否能够推开角色？默认值为 true。仅在 blocksplayers 设为 true 时有效。                                                                                                                                                      |
| Attached                        | bool       | false                             | 物品当前是否已附着在墙上（仅在 Attachable 设为 true 时有效）。                                                                                                                                                                      |
| Aimable                         | bool       | true                              | 物品是否可以被指向某个特定方向，还是角色始终以固定姿势持握它。                                                                                                                                                                      |
| CameraAimOffset                 | float      | 0                                 | 瞄准此物品时应用的摄像机偏移。仅在 Aimable 设为 true 时有效。                                                                                                                                                                       |
| ControlPose                     | bool       | false                             | 角色在使用该物品瞄准时是否调整其姿势。在水下最为明显，此时角色会转动整个身体以面向物品瞄准的方向。                                                                                                                                  |
| UseHandRotationForHoldAngle     | bool       | false                             | 使用手部旋转而非躯干旋转来决定物品的持握角度。如果你希望物品在未瞄准时只是跟随手臂运动，而不是强制手臂摆出持握姿势，请启用此项。                                                                                                    |
| Attachable                      | bool       | false                             | 物品是否可以附着在墙上。                                                                                                                                                                                                            |
| Reattachable                    | bool       | true                              | 物品在脱离后是否可以重新附着到墙上（仅在 Attachable 设为 true 时有效）。                                                                                                                                                            |
| LimitedAttachable               | bool       | false                             | 物品是否只能以有限数量附着？使用永久属性值来检查是否符合条件。                                                                                                                                                                      |
| AttachesToFloor                 | bool       | false                             | 启用后，物品只能附着在与地板接触的位置。                                                                                                                                                                                            |
| MaxAttachedPerSub               | int        | -1                                |                                                                                                                                                                                                                                     |
| MaxAttachedPerHull              | int        | -1                                |                                                                                                                                                                                                                                     |
| MaxAttachedPerOutpostModule     | int        | -1                                |                                                                                                                                                                                                                                     |
| MaxAttachedPerOutpost           | int        | -1                                |                                                                                                                                                                                                                                     |
| AllowAttachInsideDoors          | bool       | true                              | 物品是否可以附着在门内部？                                                                                                                                                                                                          |
| AllowInGameSpriteDepthEditing   | bool       | false                             | 允许在放置物品时编辑其贴图深度。                                                                                                                                                                                                    |
| AllowInGameFlipping             | bool       | false                             | 允许在游戏中放置物品时翻转它。                                                                                                                                                                                                      |
| MinSpriteDepth                  | float      | Same as MinDefaultSpriteDepthEdit | 放置时可编辑的最小贴图深度。                                                                                                                                                                                                        |
| MaxSpriteDepth                  | float      | Same as MaxDefaultSpriteDepthEdit | 放置时可编辑的最大贴图深度。                                                                                                                                                                                                        |
| DisallowAttachingOverTags       | string     | ""                                |                                                                                                                                                                                                                                     |
| DisallowAttachingOverSize       | Point      | "0,0"                             |                                                                                                                                                                                                                                     |
| AttachedByDefault               | bool       | true                              | 在潜艇编辑器中放置物品时，是否默认将其附着在墙上。                                                                                                                                                                                  |
| AttachAsIdentifier              | Identifier | ""                                | 当此可持握物品被附着时，将改为放置这个物品。                                                                                                                                                                                        |
| AttachTags                      | string     | ""                                | 当物品被附着时，将添加这些标签。                                                                                                                                                                                                    |
| AllowAttachingInOtherTeamsSubs  | bool       | true                              | 物品是否可以附着到属于其他队伍的潜艇/前哨站上？                                                                                                                                                                                     |
| HoldPos                         | Vector2    | "0.0,0.0"                         | 角色持握物品的位置（以像素为单位，相对于角色肩部的偏移量）。例如，值为 10,-100 时，角色会把物品持握在肩部下方 100 像素、前方 10 像素处。                                                                                            |
| AimPos                          | Vector2    | "0.0,0.0"                         | 角色瞄准时持握物品的位置（以像素为单位，相对于角色肩部的偏移量）。工作方式与 HoldPos 类似，不同之处在于该位置会根据玩家的瞄准方向旋转。例如，当直接向右瞄准时，值为 10,-100 会让角色把物品持握在肩部下方 100 像素、前方 10 像素处。 |
| HoldAngle                       | float      | 0                                 |                                                                                                                                                                                                                                     |
| AimAngle                        | float      | 0                                 |                                                                                                                                                                                                                                     |
| EquipRotationDegrees            | float      | 90                                | 在“装备动画”期间物品旋转的角度数，该动画会将物品旋转到角色手上的正确朝向。                                                                                                                                                          |
| EquipRotationDuration           | float      | 0.15                              | “装备动画”的持续时间，该动画会将物品旋转到角色手上的正确朝向。                                                                                                                                                                      |
| SwingAmount                     | Vector2    | "0.0,0.0"                         |                                                                                                                                                                                                                                     |
| SwingSpeed                      | float      | 0                                 |                                                                                                                                                                                                                                     |
| SwingWhenHolding                | bool       | false                             |                                                                                                                                                                                                                                     |
| SwingWhenAiming                 | bool       | false                             |                                                                                                                                                                                                                                     |
| SwingWhenUsing                  | bool       | false                             |                                                                                                                                                                                                                                     |
| DisableHeadRotation             | bool       | false                             |                                                                                                                                                                                                                                     |
| DisableWhenRangedWeaponEquipped | bool       | false                             | 若为 true，则当角色同时持有远程武器时，此物品无法使用。                                                                                                                                                                             |
| SpriteDepthWhenDropped          | float      | 0.55                              | 当物品未附着在墙上时使用的贴图深度。                                                                                                                                                                                                |
| MsgWhenDropped                  | string     | ""                                | 当物品掉在地板上（未附着在墙上）时，显示在物品旁边的文本。                                                                                                                                                                          |
| CanBeUnheld                     | bool       | true                              | 若为 false，角色持握该物品时无法松手。                                                                                                                                                                                              |

此组件还支持以下组件定义的属性：[Pickable](Pickable.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="largeplanter" category="Misc" Tags="planter,largeplanter,mediumitem,dontsellitems" scale="0.5" isshootable="true" GrabWhenSelected="true">
  <Holdable pickkey="Use" slots="RightHand+LeftHand" msg="ItemMsgDetachWrench" MsgWhenDropped="ItemMsgPickupSelect" PickingTime="5.0" holdpos="0,-80" handle1="-20,20" handle2="20,20" attachable="true" aimable="true" AttachesToFloor="true" AllowAttachInsideDoors="false" DisallowAttachingOverTags="container,planter" AllowInGameSpriteDepthEditing="true">
    <RequiredItem items="wrench,deattachtool" excludeditems="multitool" type="Equipped" />
    <!-- the message and the required items are read from the saved item instead of prefab, so planters saved before the wrench requirement need to be updated -->
    <Upgrade gameversion="1.15.13.0" msg="ItemMsgDetachWrench">
      <RequiredItem items="wrench,deattachtool" excludeditems="multitool" type="Equipped" />
    </Upgrade>
  </Holdable>
  <ItemContainer capacity="1" maxstacksize="1" hideitems="true" drawinventory="false" uilabel="" allowuioverlap="true" showcontainedstateindicator="false">
    <Containable items="seed" />
  </ItemContainer>
  <LightComponent range="10.0" lightcolor="255,255,255,0" IsOn="true" castshadows="false" allowingameediting="false">
    <sprite texture="Content/Items/Gardening/PlantsItems.png" depth="0.025" sourcerect="256,31,240,129" origin="0.5,0.5" alpha="1.0" />
    <IsActiveConditional targetitemcomponent="Planter" HasLivingPlant="true" />
    <IsActiveConditional targetitemcomponent="Powered" Voltage="gte 0.5" />
  </LightComponent>
  <Planter canbeselected="true" canbepicked="true" pickingtime="5.0" msg="ItemMsgPlantSeed">
    <PlantSlot slot="0" offset="0,32" size="2" />
    <SuitableFertilizer items="fertilizer" />
    <SuitableSeed items="seed" />
    <GuiFrame relativesize="0.2,0.455" minsize="450,341" anchor="CenterLeft" relativeoffset="0.05,-0.05" style="ItemUI" />
  </Planter>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredSkill identifier="electrical" level="55" />
    <StatusEffect type="OnFailure" target="Character" targetlimbs="LeftHand,RightHand" AllowWhenBroken="true">
      <Sound file="Content/Sounds/Damage/Electrocution1.ogg" range="1000" />
      <Explosion range="100.0" force="1.0" flames="false" shockwave="false" sparks="true" underwaterbubble="false" />
      <Affliction identifier="stun" strength="4" probability="0.5" />
      <Affliction identifier="electricshock" strength="60" />
      <Affliction identifier="burn" strength="5" />
      <ParticleEmitter particle="ElectricShock" DistanceMin="10" DistanceMax="25" ParticleAmount="5" ScaleMin="0.1" ScaleMax="0.12" />
    </StatusEffect>
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="power" displayname="connection.power" />
    <output name="water_%" displayname="connection.waterpercentageout" />
    <output name="fertilizer_%" displayname="connection.fertilizerpercentageout" />
    <output name="salinity" displayname="connection.salinityout" />
    <output name="light" displayname="connection.lightout" />
    <output name="health_%" displayname="connection.planthealthout" />
  </ConnectionPanel>
  [...]
</Item>
```

