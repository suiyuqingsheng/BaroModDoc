---
lang: zh
title: "Door"
---

# Door


## 属性 {#attributes}

| 属性                     | 类型      | 默认值            | 描述                                                                                                                                          |
| ------------------------ | --------- | ----------------- | --------------------------------------------------------------------------------------------------------------------------------------------- |
| IsStuck                  | bool      | false             |                                                                                                                                               |
| Stuck                    | float     | 0                 | 门的卡住程度（百分比）。若百分比达到 100，则需要将门切开才能使其重新可用。                                                                    |
| OpeningSpeed             | float     | 3                 | 门打开的速度。                                                                                                                                |
| ClosingSpeed             | float     | 3                 | 门关闭的速度。                                                                                                                                |
| ToggleCoolDown           | float     | 1                 | 在另一个角色打开/关闭门之后，这段时间内该门无法被打开/关闭。                                                                                  |
| Window                   | Rectangle | "0.0,0.0,0.0,0.0" | 门上窗户的位置和大小。左上角为 0,0。如果不想让门有窗户，请将宽度和高度设为 0。                                                                |
| IsOpen                   | bool      | false             | 门当前是否处于打开状态。                                                                                                                      |
| HasIntegratedButtons     | bool      | false             | 如果门带有集成按钮，可以直接与其交互来打开（而不是使用连接到门的按钮）。                                                                      |
| ToggleWhenClicked        | bool      | true              | 如果门带有集成按钮，点击它时是否执行开门的默认操作？可与 "activate_out" 输出配合使用，在有人尝试打开/关闭门时向电路传递信号而不切换门的状态。 |
| Impassable               | bool      | false             | 角色和物品无法穿过不可通行的门。适用于诸如只允许水和空气通过的管道等。                                                                        |
| UseBetweenOutpostModules | bool      | true              |                                                                                                                                               |
| BotsShouldKeepOpen       | bool      | false             | 若为 true，机器人不会尝试关上身后的这扇门。                                                                                                   |

此组件还支持以下组件定义的属性：[Pickable](Pickable.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="door" tags="door,weldable" category="misc" subcategory="doorsandhatches" scale="0.5" health="100" damagedbyrepairtools="true" damagedbymonsters="true" damagedbyexplosions="true" damagedbyprojectiles="true" damagedbymeleeweapons="true" ShowNameInHealthBar="false" explosiondamagemultiplier="0.1" allowrotatingineditor="false" allowedlinks="structure,item" ondamagedthreshold="2" linkable="true">
  <Door canbeselected="true" canbepicked="true" pickkey="Action" msg="ItemMsgForceOpenCrowbar" PickingTime="7.5" shadowscale="0.7,1">
    <Upgrade gameversion="0.22.0.0" PickingTime="7.5" />
    <RequiredItem items="crowbar" type="Equipped" />
    <Sprite texture="door.png" sourcerect="158,0,42,416" depth="0.05" origin="0.5,0.0" />
    <WeldedSprite texture="door.png" sourcerect="203,0,65,377" depth="0.0" origin="0.5,0.5" />
    <BrokenSprite texture="door.png" sourcerect="271,0,121,416" depth="0.509" origin="0.5,0.0" scale="true" />
    <sound file="Content/Items/Door/Door1.ogg" type="OnUse" range="500.0" />
    <sound file="Content/Items/Door/Door2.ogg" type="OnUse" range="500.0" />
    <sound file="Content/Items/Door/Door3.ogg" type="OnUse" range="500.0" />
    <sound file="Content/Items/Door/Door4.ogg" type="OnUse" range="500.0" />
    <sound file="Content/Items/Tools/Crowbar.ogg" type="OnPicked" range="2000.0" onlyinsamesub="true" />
    <sound file="Content/Items/Door/Duct1.ogg" type="OnFailure" selectionmode="Random" range="300" />
    <sound file="Content/Items/Door/Duct2.ogg" type="OnFailure" range="300" />
    <sound file="Content/Items/Door/DoorBreak1.ogg" type="OnBroken" selectionmode="Random" range="2000" />
    <sound file="Content/Items/Door/DoorBreak2.ogg" type="OnBroken" range="2000" />
    <StatusEffect type="OnDamaged" target="This">
      <sound file="Content/Items/Door/DoorBreak1.ogg" selectionmode="Random" range="800" />
      <sound file="Content/Items/Door/DoorBreak2.ogg" range="800" />
    </StatusEffect>
  </Door>
  <Repairable selectkey="Action" header="mechanicalrepairsheader" fixDurationHighSkill="10" fixDurationLowSkill="25" msg="ItemMsgRepairWrench" hudpriority="10">
    <GuiFrame relativesize="0.2,0.16" minsize="400,180" maxsize="480,280" anchor="Center" relativeoffset="0.0,0.27" style="ItemUI" />
    <RequiredSkill identifier="mechanical" level="40" />
    <RequiredItem items="wrench" type="equipped" />
  </Repairable>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="toggle" displayname="connection.togglestate" />
    <input name="set_state" displayname="connection.setstate" />
    <output name="state_out" displayname="connection.stateout" fallbackdisplayname="connection.signalout" />
    <output name="condition_out" displayname="connection.conditionout" />
    <output name="activate_out" displayname="connection.activateout" />
  </ConnectionPanel>
  [...]
</Item>
```

