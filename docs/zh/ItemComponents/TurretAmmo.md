---
lang: zh
title: "TurretAmmo"
---

# TurretAmmo


## 属性 {#attributes}

| 属性                            | 类型  | 默认值 | 描述                                                                                                                                     |
| ------------------------------- | ----- | ------ | ---------------------------------------------------------------------------------------------------------------------------------------- |
| ReloadMultiplier                | float | 1      | Multiplier for the turret's reload time when firing this ammunition.                                                                     |
| MaxChargeTimeMultiplier         | float | 1      | Multiplier for the time it takes for a charge-type turret to charge up when this ammunition is loaded.                                   |
| PowerConsumptionMultiplier      | float | 1      | Multiplier for the power the turret needs to fire this ammunition.                                                                       |
| StructureFixAmountMultiplier    | float | 1      | Multiplier for the structure fix amount of the turret's RepairTool (e.g. how much a cutting laser damages walls).                        |
| DischargeRangeMultiplier        | float | 1      | Multiplier for the range of the turret's ElectricalDischarger (how far the discharge branches can travel from the main arc).             |
| DischargeRaycastRangeMultiplier | float | 1      | Multiplier for the raycast range of the turret's ElectricalDischarger (how far the main arc travels).                                    |
| DischargeDurationMultiplier     | float | 1      | Multiplier for the duration of the turret's ElectricalDischarger's discharges.                                                           |
| DischargeWallRangeMultiplier    | float | 1      | Multiplier for the RangeMultiplierInWalls of the turret's ElectricalDischarger (how much further the discharge can travel across walls). |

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

