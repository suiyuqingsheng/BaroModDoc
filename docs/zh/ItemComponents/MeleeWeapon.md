---
lang: zh
title: "MeleeWeapon"
---

# MeleeWeapon


## 属性 {#attributes}

| 属性              | 类型    | 默认值      | 描述                                                                                  |
| ----------------- | ------- | ----------- | ------------------------------------------------------------------------------------- |
| Range             | float   | 0           | 物品需要靠近目标多近才能命中的估计值。AI 角色用它来判断何时已足够接近目标以发起攻击。 |
| Reload            | float   | 0.5         | 使用者再次用该武器攻击前必须等待的时间（秒）。                                        |
| AllowHitMultiple  | bool    | false       | 武器每次挥击是否可以命中多个目标。                                                    |
| HitOnlyCharacters | bool    | false       | 禁用后，武器在与墙壁、门或其他物品碰撞时将忽略所有命中效果。                          |
| Swing             | bool    | true        |                                                                                       |
| SwingPos          | Vector2 | "2.0, 0.0"  |                                                                                       |
| SwingForce        | Vector2 | "3.0, -1.0" |                                                                                       |

此组件还支持以下组件定义的属性：[Holdable](Holdable.md), [Pickable](Pickable.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="spinelingspikeloot" category="Weapon" tags="smallitem" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light" scale="0.5" allowasextracargo="true" RequireAimToUse="True" nameidentifier="spinelingspike" translationidentifier="spinelingspike">
  <MeleeWeapon slots="Any,RightHand,LeftHand" aimpos="30,5" handle1="-20,0" holdangle="65" reload="1.0" range="50" combatpriority="10" msg="ItemMsgPickUpSelect">
    <Attack targetimpulse="2" severlimbsprobability="0.1" itemdamage="2" structuredamage="2" structuresoundtype="StructureSlash">
      <Affliction identifier="lacerations" strength="5" />
      <Affliction identifier="bleeding" strength="10" />
      <Affliction identifier="stun" strength="0.2" />
      <StatusEffect type="OnUse" target="UseTarget">
        <Conditional entitytype="eq Character" />
        <Sound file="Content/Sounds/Damage/LimbSlash1.ogg" selectionmode="random" range="500" />
        <Sound file="Content/Sounds/Damage/LimbSlash2.ogg" range="500" />
        <Sound file="Content/Sounds/Damage/LimbSlash3.ogg" range="500" />
        <Sound file="Content/Sounds/Damage/LimbSlash4.ogg" range="500" />
        <Sound file="Content/Sounds/Damage/LimbSlash5.ogg" range="500" />
        <Sound file="Content/Sounds/Damage/LimbSlash6.ogg" range="500" />
      </StatusEffect>
    </Attack>
  </MeleeWeapon>
  <LightComponent range="200" castshadows="False" drawbehindsubs="False" ison="True" blinkfrequency="0" lightcolor="200,200,255,20" isactive="True" minvoltage="0" powerconsumption="0" vulnerabletoemp="False" pickingtime="0" canbepicked="False" allowingameediting="False" msg="">
    <Sprite texture="Content/Characters/Spineling/Spineling.png" sourcerect="0,230,180,23" origin="0.5,0.6" alpha="0.5" />
  </LightComponent>
  [...]
</Item>
```

