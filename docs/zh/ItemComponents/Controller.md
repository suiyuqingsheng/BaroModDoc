---
lang: zh
title: "Controller"
---

# Controller


## 属性 {#attributes}

| 属性                              | 类型           | 默认值 | 描述                                                                                                                 |
| --------------------------------- | -------------- | ------ | -------------------------------------------------------------------------------------------------------------------- |
| IsToggle                          | bool           | false  | 启用后，物品会持续发出信号，与其交互会翻转该信号（使物品表现得像一个开关）。禁用时，物品在被交互时只会发出一次信号。 |
| Output                            | string         | "1"    | 当控制器被激活或切换到开启状态时发送的信号。若为空，则不发送任何信号。                                               |
| FalseOutput                       | string         | "0"    | 当控制器切换到关闭状态时发送的信号。若为空，则不发送任何信号。仅在 IsToggle 为 true 时有效。                         |
| State                             | bool           | false  | 物品当前是开启还是关闭状态。仅在 IsToggle 设为 true 时有效。                                                         |
| HideHUD                           | bool           | true   | 选中此物品时是否隐藏 HUD（物品栏、生命条等）。                                                                       |
| HideAllItemComponentHUDs          | bool           | false  | 当角色使用此控制器时，是否隐藏此物品中所有物品组件的 HUD。                                                           |
| UsableIn                          | UseEnvironment | Both   | 物品可以在空气中、水下还是两者皆可被选中。                                                                           |
| DrawUserBehind                    | bool           | false  | 使用该物品的角色是否绘制在物品后方。                                                                                 |
| AllowSelectingWhenSelectedByOther | bool           | true   | 当另一个角色已经选中此控制器时，其他角色是否还能选中它？                                                             |
| AllowSelectingWhenSelectedByBot   | bool           | true   | 当机器人已经选中此控制器时，其他角色是否还能选中它？                                                                 |
| AllowPuttingInOtherCharacters     | bool           | false  | 角色是否可以通过拖动另一个角色并选中此控制器，将其放入此控制器中？                                                   |
| CanBeSelectedByCharacters         | bool           | true   | 角色是否可以自行选中此控制器？                                                                                       |
| SelectingKicksCharacterOut        | bool           | false  | 如果某个角色选中了此控制器，而另一个角色已经占用了它，是否应将原来的角色踢出？                                       |
| KickOutCharacterMsg               | string         | ""     | 当此控制器内有角色时显示的消息。                                                                                     |
| PutOtherCharacterMsg              | string         | ""     | 当你正把角色放入控制器时显示的消息。                                                                                 |
| SpawnItemOnSelected               | Identifier     | ""     | 当角色选中此控制器时，将此物品生成到第一个可用的物品容器槽位中；如果物品容器已满，角色将无法选中该控制器。           |
| NonInteractableWhenFlippedX       | bool           | false  |                                                                                                                      |
| NonInteractableWhenFlippedY       | bool           | false  |                                                                                                                      |
| RequirePower                      | bool           | false  | 控制器是否需要电力才能运作（即发送信号并将摄像机焦点移动到所连接的物品）？                                           |
| IsSecondaryItem                   | bool           | false  | 若为 true，则可以同时使用其他物品。                                                                                  |
| ForceUserToStayAttached           | bool           | false  | 启用后，即使该物品移动，用户也会紧贴此物品的位置。                                                                   |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="deconstructor" tags="deconstructor,donttakeitems,dontsellitems,largeswappabledevice" category="Machine" linkable="true" allowedlinks="fabricator,medicalfabricator,locker" scale="0.5" damagedbyexplosions="true" explosiondamagemultiplier="0.2">
  <Controller msg="ItemMsgPutInside" kickoutcharactermsg="ItemMsgTakeOut" putothercharactermsg="ItemMsgPutInside" canbeselectedbycharacters="false" HideAllItemComponentHUDs="true" allowputtinginothercharacters="true" selectingkickscharacterout="true" spawnitemonselected="unidentifiedbiologicalmaterial" allowingameediting="false" UserPos="0,-20" direction="Right" canbeselected="true" selectkey="Use" drawuserbehind="true" forceusertostayattached="true">
    <limbposition limb="Head" position="74,-40" />
    <limbposition limb="Torso" position="74,-40" />
    <limbposition limb="Waist" position="74,-40" />
    <limbposition limb="LeftHand" position="74,-40" />
    <limbposition limb="RightHand" position="74,-40" />
    <limbposition limb="RightLeg" position="74,-40" />
    <limbposition limb="LeftLeg" position="74,-40" />
    <limbposition limb="RightFoot" position="74,-40" />
    <limbposition limb="LeftFoot" position="74,-40" />
    <StatusEffect type="OnActive" targettype="Character" delay="0.1" stackable="true" indetectable="true" DisableFocusingOnEntities="true" invisibletimer="0.1" IgnoreMeleeWeapons="true" PressureProtection="6500.0" setvalue="true" />
  </Controller>
  <ConnectionPanel selectkey="Action" canbeselected="true" hudpriority="10" msg="ItemMsgRewireScrewdriver">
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
    <input name="power_in" displayname="connection.powerin" />
    <output name="condition_out" displayname="connection.conditionout" />
  </ConnectionPanel>
  <ItemContainer capacity="3" canbeselected="true" hideitems="true" hudpos="0.5, 0.4" slotsperrow="3" uilabel="" allowuioverlap="true" />
  <ItemContainer capacity="5" canbeselected="true" hideitems="true" hudpos="0.5, 0.8" slotsperrow="5" uilabel="" allowuioverlap="true" />
  [...]
</Item>
```

