---
lang: zh
title: "LevelResource"
---

# LevelResource


## 属性 {#attributes}

| 属性                 | 类型  | 默认值 | 描述                                                                                                               |
| -------------------- | ----- | ------ | ------------------------------------------------------------------------------------------------------------------ |
| DeattachDuration     | float | 1      | How long it takes to deattach the item from the level walls (in seconds).                                          |
| DeattachTimer        | float | 0      | How far along the item is to being deattached. When the timer goes above DeattachDuration, the item is deattached. |
| RandomOffsetFromWall | float | 1      | How much the position of the item can vary from the wall the item spawns on.                                       |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="paralyxis" category="Material" maxstacksize="32" maxstacksizecharacterinventory="8" Tags="smallitem,ore" scale="0.5" cargocontaineridentifier="metalcrate" canbepicked="true">
  <LevelResource deattachduration="4" randomoffsetfromwall="20">
    <Commonness commonness="0" cavecommonness="0" abysscommonness="0" />
    <Commonness commonness="0.1" cavecommonness="0" abysscommonness="25" leveltype="europanridge" />
    <Commonness commonness="0.2" cavecommonness="0.1" abysscommonness="50" leveltype="theaphoticplateau" />
    <Commonness commonness="0.25" cavecommonness="0.1" abysscommonness="5" leveltype="thegreatsea" />
    <Commonness commonness="0.2" cavecommonness="0.1" abysscommonness="5" leveltype="hydrothermalwastes" />
    <RequiredItem items="cuttingequipment" type="Equipped" />
  </LevelResource>
  <Holdable canBeCombined="true" removeOnCombined="true" slots="Any,RightHand,LeftHand" handle1="0,0" msg="ItemMsgPickUpSelect" attachable="true" reattachable="false">
    <!-- Remove the item when fully used -->
    <StatusEffect type="OnBroken" target="This">
      <Remove />
    </StatusEffect>
  </Holdable>
  [...]
</Item>
```

