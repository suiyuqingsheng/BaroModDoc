---
lang: zh
title: "Repairable"
---

# Repairable


## 属性 {#attributes}

| 属性                             | 类型   | 默认值 | 描述                                                                                                                                       |
| -------------------------------- | ------ | ------ | ------------------------------------------------------------------------------------------------------------------------------------------ |
| CauseDeterioration               | bool   | false  | 将其设为 true（例如通过状态效果持续设置）会使物品在短时间内劣化，如同被主动使用时一样。                                                    |
| DeteriorationSpeed               | float  | 0      | 物品状况每秒劣化的速度。                                                                                                                   |
| MinDeteriorationDelay            | float  | 0      | 物品开始劣化前的最短初始延迟。                                                                                                             |
| MaxDeteriorationDelay            | float  | 0      | 物品开始劣化前的最长初始延迟。                                                                                                             |
| MinDeteriorationCondition        | float  | 50     | 如果状况低于此值，物品不会自发劣化。例如设为 10 时，状况会自发下降到 10 然后停止下降（除非物品被外部因素进一步损坏）。为最大状况的百分比。 |
| MinSabotageCondition             | float  | 0      | 叛徒必须将物品的状况降低到多低才会使其开始损坏。                                                                                           |
| SabotageDeteriorationDuration    | float  | 60     | 物品在被蓄意破坏后会自发劣化多长时间。                                                                                                     |
| RepairThreshold                  | float  | 80     | 物品状况必须低于此值才能被修复。为最大状况的百分比。                                                                                       |
| MaxStressDeteriorationMultiplier | float  | 1      | 设备在承受压力时（例如以全速/全功率运行时）劣化速度最多能加快多少。                                                                        |
| StressDeteriorationThreshold     | float  | 0.5    | 设备必须以多高的速度/功率运行才会被视为“承受压力”。                                                                                        |
| StressDeteriorationIncreaseSpeed | float  | 0.1    | 承受压力时劣化速度增加的速度。                                                                                                             |
| StressDeteriorationDecreaseSpeed | float  | 0.1    | 未承受压力时劣化速度降低的速度。                                                                                                           |
| FixDurationLowSkill              | float  | 100    | 技能水平不足时修复物品所需的时间。                                                                                                         |
| FixDurationHighSkill             | float  | 10     | 技能水平足够时修复物品所需的时间。                                                                                                         |
| SkillRequirementMultiplier       | float  | 1      |                                                                                                                                            |
| 描述                             | string | ""     | 在修复界面中显示的所需修复的可选描述。                                                                                                     |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="op_researchterminal" tags="geneticresearchstation" width="494" height="297" texturescale="1.0,1.0" scale="0.5" category="Machine" GrabWhenSelected="false">
  <Repairable selectkey="Action" header="electricalrepairsheader" deteriorationspeed="0.0" canbeselected="true" RepairThreshold="80" fixDurationHighSkill="5" fixDurationLowSkill="25" msg="ItemMsgRepairScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.16" minsize="400,180" maxsize="480,280" anchor="Center" relativeoffset="0.0,0.27" style="ItemUI" />
    <RequiredSkill identifier="electrical" level="80" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <ParticleEmitter particle="spark" particleamount="5" emitinterval="2" particlespersecond="5" anglemax="360" distancemax="30" velocitymin="100" velocitymax="500" scalemin="0.5" scalemax="1" mincondition="0.0" maxcondition="15.0" />
  </Repairable>
  <Deconstructor canbeselected="true" showoutput="false" powerconsumption="500.0" deconstructitemssimultaneously="true" msg="ItemMsgInteractSelect" activatebuttontext="researchstation.invalidinput" infotext="researchstation.empty.infotext" infoareawidth="0.5">
    <GuiFrame relativesize="0.3,0.3" style="ItemUI" anchor="Center" />
    <sound file="Content/Items/Genetic/MACHINERY_researchStationLoop.ogg" type="OnActive" range="1000.0" volumeproperty="RelativeVoltage" loop="true" />
    <poweronsound file="Content/Items/PowerOnLight3.ogg" range="600" loop="false" />
    <StatusEffect type="InWater" target="This" condition="-0.5" />
  </Deconstructor>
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
  [...]
</Item>
```

