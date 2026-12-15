---
lang: zh
title: "TurretAmmo"
---

# TurretAmmo


## 属性 {#attributes}

| 属性                            | 类型  | 默认值 | 描述                                                                                         |
| ------------------------------- | ----- | ------ | -------------------------------------------------------------------------------------------- |
| ReloadMultiplier                | float | 1      | 发射此弹药时炮塔装填时间的倍率。                                                             |
| MaxChargeTimeMultiplier         | float | 1      | 装填此弹药时蓄力型炮塔蓄力时间的倍率。                                                       |
| PowerConsumptionMultiplier      | float | 1      | 炮塔发射此弹药所需功率的倍率。                                                               |
| StructureFixAmountMultiplier    | float | 1      | 炮塔的 RepairTool 结构修复量的倍率（例如切割激光对墙壁造成的伤害量）。                       |
| DischargeRangeMultiplier        | float | 1      | 炮塔的 ElectricalDischarger 范围的倍率（放电分支可从主电弧传播多远）。                       |
| DischargeRaycastRangeMultiplier | float | 1      | 炮塔的 ElectricalDischarger 射线检测范围的倍率（主电弧传播多远）。                           |
| DischargeDurationMultiplier     | float | 1      | 炮塔的 ElectricalDischarger 放电持续时间的倍率。                                             |
| DischargeWallRangeMultiplier    | float | 1      | 炮塔的 ElectricalDischarger 的 RangeMultiplierInWalls 的倍率（放电穿过墙壁可额外传播多远）。 |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="pulselaserammobox_emp" scale="0.5" tags="pulselaserequipment,pulselaserammo,ammobox" category="Weapon" linkable="true" impactsoundtag="impact_metal_heavy" botpriority="0.2" cargocontaineridentifier="">
  <TurretAmmo>
    <ParticleEmitterColor id="laser_flarebubbles" color="200,200,255,255" />
    <ParticleEmitterColor id="laser_pulselasermist" color="200,200,255,255" />
    <ParticleEmitterColor id="laser_glowdot" color="100,100,255,255" />
    <ParticleEmitterColor id="laser_chargepulselaser" color="100,100,255,255" />
  </TurretAmmo>
  [...]
</Item>
```

