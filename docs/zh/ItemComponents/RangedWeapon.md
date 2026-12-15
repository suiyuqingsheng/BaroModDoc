---
lang: zh
title: "RangedWeapon"
---

# RangedWeapon


## 属性 {#attributes}

| 属性                                 | 类型    | 默认值     | 描述                                                                                 |
| ------------------------------------ | ------- | ---------- | ------------------------------------------------------------------------------------ |
| BarrelPos                            | string  | "0.0,0.0"  | 枪管的位置，以相对物品中心的偏移量表示（单位：像素）。决定射弹生成的位置。           |
| Reload                               | float   | 1          | 使用者再次开火前必须等待的时间（单位：秒）。                                         |
| ReloadSkillRequirement               | float   | 0          | 以正常速度装填所需的武器技能要求。                                                   |
| ReloadNoSkill                        | float   | 1          | 技能等级为 0 时的装填时间。装填时间随技能等级提升而缩短，直至达到武器技能要求。      |
| HoldTrigger                          | bool    | false      | 指示 AI 在使用此武器时保持按住扳机                                                   |
| AIHoldAimTimer                       | float   | 0          | 指示 AI 在武器开火后继续瞄准此持续时间。                                             |
| ProjectileCount                      | int     | 1          | 武器每次开火时发射的射弹数量。                                                       |
| Spread                               | float   | 0          | 当具备足够技能使用该武器的角色使用它时，施加到射弹发射角度上的随机散布（单位：度）。 |
| UnskilledSpread                      | float   | 0          | 当技能不足以使用该武器的角色使用它时，施加到射弹发射角度上的随机散布（单位：度）。   |
| LaunchImpulse                        | float   | 0          | 施加到射弹物理体上的冲量（冲量越高，射弹发射速度越快）。取武器与射弹之和。           |
| Penetration                          | float   | 0          | 命中带护甲的身体部位（会偏转的肢体）时被忽略的伤害减免百分比。取武器与射弹之和。     |
| WeaponDamageModifier                 | float   | 1          | 武器的伤害修正系数                                                                   |
| MaxChargeTime                        | float   | 0          | 蓄力型炮塔在能够开火前所需的蓄力时间。                                               |
| DualWieldReloadTimePenaltyMultiplier | float   | 1          | 双持时对装填时间的惩罚乘数。                                                         |
| DualWieldAccuracyPenalty             | float   | 0          | 双持时对精度（散布角）的叠加惩罚。                                                   |
| ChargeSoundWindupPitchSlide          | Vector2 | "0.5, 1.5" | 音高（Pitch）在蓄力时间内从 X 滑动到 Y                                               |
| CrossHairScale                       | float   | 1          | 准星精灵图的缩放比例（如果有的话）。                                                 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="clownexosuit" category="Diving,Equipment" tags="clowngear,diving,deepdiving,deepdivinglarge,clowns,human" scale="0.5" fireproof="true" isshootable="true" allowdroppingonswapwith="diving" impactsoundtag="impact_metal_heavy" botpriority="0.5" cargocontaineridentifier="">
  <RangedWeapon barrelpos="29,11" spread="5" unskilledspread="5" combatPriority="70" drawhudwhenequipped="true" crosshairscale="0.2" reload="0.1" suitableprojectiles="bananapeelprojectile">
    <Crosshair texture="Content/Items/Weapons/Crosshairs.png" sourcerect="0,256,256,256" />
    <CrosshairPointer texture="Content/Items/Weapons/Crosshairs.png" sourcerect="256,256,256,256" />
    <Sound file="Content/Items/Weapons/GrenadeLauncherShot1.ogg" type="OnUse" selectionmode="All" />
    <Sound file="Content/Items/Weapons/honk.ogg" type="OnUse" selectionmode="All" />
    <ParticleEmitter particle="explosionsmoke" particleamount="5" velocitymin="0" velocitymax="0" />
    <StatusEffect type="OnUse" target="This">
      <SpawnItem identifier="bananapeelprojectile" spawnposition="ThisInventory" count="1" />
      <Explosion range="500.0" force="2" shockwave="false" smoke="false" flames="false" flash="true" sparks="false" underwaterbubble="false" applyfireeffects="false" camerashake="6.0" />
    </StatusEffect>
    <StatusEffect type="OnUse" target="This" reload="5.0" setvalue="true" delay="0.5" />
    <StatusEffect type="OnUse" target="This" reload="0.1" setvalue="true" delay="5.0" />
    <RequiredItems items="bananapeelprojectile" type="Contained" />
  </RangedWeapon>
  <ItemContainer capacity="0" maxstacksize="0" hideitems="true" containedstateindicatorstyle="tank" containedstateindicatorslot="0">
    <Containable items="none" />
    <SlotIcon slotindex="0" texture="Content/UI/StatusMonitorUI.png" sourcerect="64,448,64,64" origin="0.5,0.5" />
    <SlotIcon slotindex="1" texture="Content/UI/StatusMonitorUI.png" sourcerect="192,448,64,64" origin="0.5,0.5" />
    <StatusEffect type="OnWearing" target="Contained" playsoundonrequireditemfailure="true">
      <RequiredItem items="oxygensource" type="Contained" matchonempty="true" />
      <Conditional condition="lte 0.0" />
      <Sound file="Content/Items/WarningBeep.ogg" range="500" loop="true" />
    </StatusEffect>
    <SubContainer capacity="1" maxstacksize="1">
      <Containable items="oxygensource,weldingtoolfuel" />
      <Containable items="oxygensource">
        <StatusEffect type="OnWearing" target="Character" OxygenAvailable="1000.0" />
        <StatusEffect type="OnWearing" target="Contained" Condition="-0.2" comparison="And">
          <Conditional TargetContainer="true" TargetGrandparent="true" IsDead="false" />
          <Conditional TargetContainer="true" TargetGrandparent="true" DecreasedOxygenConsumption="lt 99" />
          <Conditional TargetContainer="true" TargetGrandparent="true" NeedsAir="true" />
        </StatusEffect>
        <StatusEffect type="OnWearing" target="Contained">
          <Conditional condition="lt 5.0" />
          <Sound file="Content/Items/WarningBeepSlow.ogg" range="250" loop="true" />
        </StatusEffect>
      </Containable>
      <Containable items="oxygenitetank">
        <StatusEffect type="OnWearing" target="Character" SpeedMultiplier="1.2" setvalue="true" targetslot="0" comparison="And">
          <Conditional IsDead="false" />
          <Conditional DecreasedOxygenConsumption="lt 99" />
          <Conditional NeedsAir="true" />
        </StatusEffect>
      </Containable>
      <Containable items="weldingfueltank" blameequipperfordeath="true">
        <StatusEffect type="OnWearing" target="Contained" Condition="-0.5" comparison="And">
          <Conditional TargetContainer="true" TargetGrandparent="true" IsDead="false" />
          <Conditional TargetContainer="true" TargetGrandparent="true" DecreasedOxygenConsumption="lt 99" />
          <Conditional TargetContainer="true" TargetGrandparent="true" NeedsAir="true" />
        </StatusEffect>
        <StatusEffect type="OnWearing" target="Character" OxygenAvailable="-100.0" Oxygen="-5.0" comparison="And">
          <Conditional IsDead="false" />
          <Conditional DecreasedOxygenConsumption="lt 99" />
          <Conditional NeedsAir="true" />
        </StatusEffect>
      </Containable>
      <Containable items="incendiumfueltank" blameequipperfordeath="true">
        <StatusEffect type="OnWearing" target="Contained" Condition="-0.5" comparison="And">
          <Conditional TargetContainer="true" TargetGrandparent="true" IsDead="false" />
          <Conditional TargetContainer="true" TargetGrandparent="true" DecreasedOxygenConsumption="lt 99" />
          <Conditional TargetContainer="true" TargetGrandparent="true" NeedsAir="true" />
        </StatusEffect>
        <StatusEffect type="OnWearing" target="Character" OxygenAvailable="-100.0" comparison="And" targetlimb="Torso">
          <Affliction identifier="burn" amount="20.0" />
          <Conditional IsDead="false" />
          <Conditional DecreasedOxygenConsumption="lt 99" />
          <Conditional NeedsAir="true" />
        </StatusEffect>
      </Containable>
    </SubContainer>
    <SubContainer capacity="1" maxstacksize="1">
      <Containable items="divingsuitfuel">
        <StatusEffect type="OnContaining" target="This,Character" Voltage="1.0" setvalue="true">
          <Conditional IsDead="false" />
        </StatusEffect>
      </Containable>
    </SubContainer>
  </ItemContainer>
  <ItemContainer capacity="1" maxstacksize="1" hideitems="true" spawnwithid="bananapeelprojectile">
    <Containable items="bananapeelprojectile" />
  </ItemContainer>
  [...]
</Item>
```

