---
lang: zh
title: "DockingPort"
---

# DockingPort


## 属性 {#attributes}

| 属性                  | 类型          | 默认值      | 描述                                                                                                                                                                                                |
| --------------------- | ------------- | ----------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| DistanceTolerance     | Vector2       | "32.0,32.0" | 对接端口必须与另一个端口多近才能对接。                                                                                                                                                              |
| DockedDistance        | float         | 32          | 对接时对接端口被强制靠拢的距离。                                                                                                                                                                    |
| IsHorizontal          | bool          | true        | 端口是否水平。                                                                                                                                                                                      |
| MainDockingPort       | bool          | false       | 若设为 true，生成与某前哨站对接的潜艇时会使用此对接端口（如果可行）。                                                                                                                               |
| ApplyEffectsOnDocking | bool          | true        | 对接时是否触发 OnUse 状态效果（在原版对接端口上，这些效果会发射粒子并播放声音）。                                                                                                                   |
| ForceDockingDirection | DirectionType | None        | 允许端口对接的方向。例如，"Top" 表示该端口可以与其上方的另一个端口对接。<br/>通常无需改动此设置，但如果你发现对接位置不正确（例如由于某些没有船体或门的异常对接端口配置），可以用它来强制指定方向。 |
| WasDocked             | bool          | false       | 对接端口在上一回合结束时是否处于对接状态。                                                                                                                                                          |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="dockingport" tags="dock" category="misc" subcategory="doorsandhatches" linkable="true" indestructible="true" scale="0.5" requirecursorinsidetrigger="true" requirebodyinsidetrigger="false">
  <DockingPort IsHorizontal="true" DistanceTolerance="200,64" DockedDistance="172">
    <StatusEffect type="OnSecondaryUse" target="This">
      <sound file="Content/Items/Door/DockingPort2.ogg" range="15000.0" />
    </StatusEffect>
    <StatusEffect type="OnUse" target="This">
      <Explosion range="5000.0" camerashake="5" stun="0" force="0.0" flames="false" shockwave="false" sparks="true" underwaterbubble="false" />
      <sound file="Content/Items/Door/DockingPort1.ogg" range="15000.0" />
    </StatusEffect>
    <StatusEffect type="OnBroken" target="This">
      <sound file="Content/Items/Door/DoorBreak2.ogg" range="3000" />
    </StatusEffect>
  </DockingPort>
  <Wire />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem identifier="screwdriver" type="Equipped" />
    <input name="toggle" displayname="connection.togglestate" />
    <input name="set_state" displayname="connection.setstate" />
    <output name="power" displayname="connection.power" maxwires="6" maxplayerconnectablewires="5" />
    <output name="state_out" displayname="connection.stateout" fallbackdisplayname="connection.signalout" />
    <output name="proximity_sensor" displayname="connection.dockingproximitysensor" fallbackdisplayname="label.readytodock" />
    <output name="on_dock" displayname="connection.ondock" />
    <output name="on_undock" displayname="connection.onundock" />
  </ConnectionPanel>
  [...]
</Item>
```

