---
lang: zh
title: "StatTypes"
---

# StatTypes


## StatTypes
StatTypes 用于改变角色的若干特性，主要由天赋使用。
许多 StatTypes 使用“百分比”值。其工作方式是：该值默认为 0，将 1 加上 stat type 的值即可得到最终倍率。
例如，若该值设为 0.2，则加上 1 得到 1.2，并将其用作倍率。
这样一来，介于 \-100% 与 +100% 之间的值可以分别方便地表示为 \-1 和 1。例如，0.5 对应 +50% 时的 1.5，\-0.2 对应 \-20% 倍率时的 0.8。

| 值                                                  | 描述                                                                                                                                                                 |
| --------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| None                                                | 用于表示无效的 stat type。不应使用。                                                                                                                                 |
| ElectricalSkillBonus                                | 以固定数值提高电气技能。                                                                                                                                             |
| HelmSkillBonus                                      | 以固定数值提高驾驶技能。                                                                                                                                             |
| MechanicalSkillBonus                                | 以固定数值提高机械技能。                                                                                                                                             |
| MedicalSkillBonus                                   | 以固定数值提高医疗技能。                                                                                                                                             |
| WeaponsSkillBonus                                   | 以固定数值提高武器技能。                                                                                                                                             |
| HelmSkillOverride                                   | 如果角色的驾驶技能低于给定值，则将其提高到给定值。                                                                                                                   |
| MedicalSkillOverride                                | 如果角色的医疗技能低于给定值，则将其提高到给定值。                                                                                                                   |
| WeaponsSkillOverride                                | 如果角色的武器技能低于给定值，则将其提高到给定值。                                                                                                                   |
| ElectricalSkillOverride                             | 如果角色的电气技能低于给定值，则将其提高到给定值。                                                                                                                   |
| MechanicalSkillOverride                             | 如果角色的机械技能低于给定值，则将其提高到给定值。                                                                                                                   |
| MaximumHealthMultiplier                             | 按百分比提高角色的最大生命力。                                                                                                                                       |
| MovementSpeed                                       | 按百分比提高角色的行走和游泳速度。                                                                                                                                   |
| WalkingSpeed                                        | 按百分比提高角色的行走速度。                                                                                                                                         |
| SwimmingSpeed                                       | 按百分比提高角色的游泳速度。                                                                                                                                         |
| PropulsionSpeed                                     | 当角色使用推动其前进的物品（例如潜水推进器）时，按百分比提高角色的速度。                                                                                             |
| BuffDurationMultiplier                              | 按百分比缩短施加到角色身上的增益随时间衰减所需的时间。<br/>增益是 isBuff 设为 true 的病痛。                                                                          |
| DebuffDurationMultiplier                            | 按百分比缩短施加到角色身上的减益随时间衰减所需的时间。<br/>减益是 isBuff 设为 false 的病痛。                                                                         |
| MedicalItemEffectivenessMultiplier                  | 按百分比提高施加到角色身上的病痛的强度。<br/>药物是带有 "medical" 标签的物品。                                                                                       |
| FlowResistance                                      | 按百分比提高对流动水流产生的推力的抗性。该抗性不能低于 0% 或高于 100%。                                                                                              |
| AttackMultiplier                                    | 按百分比提高角色通过所有攻击造成的伤害。                                                                                                                             |
| TeamAttackMultiplier                                | 按百分比提高角色对同一队伍中其他角色造成的伤害。                                                                                                                     |
| RangedAttackSpeed                                   | 按百分比缩短角色手持远程武器的装填时间。                                                                                                                             |
| RangedAttackMultiplier                              | 按百分比提高角色手持远程武器造成的伤害。                                                                                                                             |
| TurretAttackSpeed                                   | 按百分比缩短角色操作的潜艇炮塔的装填时间。                                                                                                                           |
| TurretPowerCostReduction                            | 按百分比降低角色操作的潜艇炮塔的耗电量。                                                                                                                             |
| TurretChargeSpeed                                   | 按百分比提高角色操作的潜艇炮塔的充能速度。影响脉冲激光等炮塔。                                                                                                       |
| MeleeAttackSpeed                                    | 按百分比提高角色挥动近战武器的速度。                                                                                                                                 |
| MeleeAttackMultiplier                               | 按百分比提高角色手持近战武器造成的伤害。                                                                                                                             |
| RangedSpreadReduction                               | 按百分比降低角色手持远程武器的散布。                                                                                                                                 |
| RepairSpeed                                         | 按百分比提高角色的修理速度。                                                                                                                                         |
| MechanicalRepairSpeed                               | 按百分比提高角色修理机械物品时的修理速度。                                                                                                                           |
| ElectricalRepairSpeed                               | 按百分比提高角色修理电气物品时的修理速度。                                                                                                                           |
| DeconstructorSpeedMultiplier                        | 按百分比提高角色操作的分解器的分解速度。                                                                                                                             |
| RepairToolStructureRepairMultiplier                 | 按百分比提高修复潜艇墙壁的修理工具的修理速度。                                                                                                                       |
| RepairToolStructureDamageMultiplier                 | 按百分比提高等离子切割器等破坏潜艇墙壁的工具对墙壁的伤害。                                                                                                           |
| RepairToolDeattachTimeMultiplier                    | 按百分比提高需要工具才能从墙壁上拆下的物品（如矿物）的拆卸速度。                                                                                                     |
| MaxRepairConditionMultiplierMechanical              | 允许角色将机械物品修理到超过最大状态的程度，数值为固定百分比。例如将其设为 0.1 时，角色可将机械物品修理到 110% 状态。                                                |
| MaxRepairConditionMultiplierElectrical              | 允许角色将电气物品修理到超过最大状态的程度，数值为固定百分比。例如将其设为 0.1 时，角色可将电气物品修理到 110% 状态。                                                |
| IncreaseFabricationQuality                          | 以固定数值提高角色制作的物品的品质。<br/>可通过 CharacterAbilityGivePermanentStat 指定标签，使其仅影响具有给定标签类型的特定物品；未指定标签时，该能力影响所有物品。 |
| GeneticMaterialRefineBonus                          | 以固定数值提高角色组合的基因的状态。                                                                                                                                 |
| GeneticMaterialTaintedProbabilityReductionOnCombine | 按百分比降低组合基因时基因被污染的概率。污染概率不能低于 0% 或高于 100%。                                                                                            |
| SkillGainSpeed                                      | 按百分比提高角色获取技能的速度。                                                                                                                                     |
| ExtraLevelGain                                      | 每当角色技能升级时，额外为其增加固定数量的技能等级。                                                                                                                 |
| HelmSkillGainSpeed                                  | 按百分比提高角色获取驾驶技能的速度。                                                                                                                                 |
| WeaponsSkillGainSpeed                               | 按百分比提高角色获取武器技能的速度。                                                                                                                                 |
| MedicalSkillGainSpeed                               | 按百分比提高角色获取医疗技能的速度。                                                                                                                                 |
| ElectricalSkillGainSpeed                            | 按百分比提高角色获取电气技能的速度。                                                                                                                                 |
| MechanicalSkillGainSpeed                            | 按百分比提高角色获取机械技能的速度。                                                                                                                                 |
| MedicalItemApplyingMultiplier                       | 按百分比提高角色通过药物施加给其他角色的病痛的强度。<br/>药物是带有 "medical" 标签的物品。                                                                           |
| BuffItemApplyingMultiplier                          | 按百分比提高角色通过药物施加给其他角色的病痛的强度。<br/>仅对 isBuff 设为 true 的病痛生效。                                                                          |
| PoisonMultiplier                                    | 按百分比提高角色通过药物施加给其他角色的病痛的强度。<br/>仅对类型为 "poison" 的病痛生效。                                                                            |
| TinkeringDuration                                   | 以固定数值提高角色改装物品的时长，其中 1 = 1 秒。                                                                                                                    |
| TinkeringStrength                                   | 按百分比提高角色改装的效果。<br/>改装强度影响被改装物品的速度和效果。                                                                                                |
| TinkeringDamage                                     | 按百分比提高角色改装物品时被改装物品损失的状态值。                                                                                                                   |
| ReputationGainMultiplier                            | 按百分比提高角色获得的声望。<br/>可通过 CharacterAbilityGivePermanentStat 指定标签，使其仅影响具有给定标签类型的特定派系；未指定标签时，该能力影响所有派系。         |
| ReputationLossMultiplier                            | 按百分比提高角色损失的声望量。<br/>可通过 CharacterAbilityGivePermanentStat 指定标签，使其仅影响具有给定标签类型的特定派系；未指定标签时，该能力影响所有派系。       |
| MissionMoneyGainMultiplier                          | 按百分比提高角色从任务中获得的金钱。                                                                                                                                 |
| ExperienceGainMultiplier                            | 按百分比提高角色从所有来源获得的天赋经验。                                                                                                                           |
| MissionExperienceGainMultiplier                     | 按百分比提高角色从任务中获得的天赋经验。                                                                                                                             |
| ExtraMissionCount                                   | 以固定数值提高角色船员可同时拥有的任务数量。                                                                                                                         |
| ExtraSpecialSalesCount                              | 以固定数值提高商店特卖中物品的库存数量。                                                                                                                             |
| StoreSellMultiplier                                 | 按百分比提高向商店出售物品获得的金钱。                                                                                                                               |
| StoreBuyMultiplierAffiliated                        | 按百分比降低所属商店中物品的价格。                                                                                                                                   |
| StoreBuyMultiplier                                  | 按百分比降低所有商店中物品的价格。                                                                                                                                   |
| ShipyardBuyMultiplierAffiliated                     | 按百分比降低所属前哨站中升级和潜艇的价格。                                                                                                                           |
| ShipyardBuyMultiplier                               | 按百分比降低所有前哨站中升级和潜艇的价格。                                                                                                                           |
| MaxAttachableCount                                  | 限制同一时间潜艇墙壁上可附着的某种物品的数量。<br/>必须配合 CharacterAbilityGivePermanentStat 使用，以指定受影响物品的标签。未指定标签时不起任何作用。               |
| ExplosionRadiusMultiplier                           | 按百分比提高角色造成的爆炸半径。                                                                                                                                     |
| ExplosionDamageMultiplier                           | 按百分比提高角色造成的爆炸伤害。                                                                                                                                     |
| FabricationSpeed                                    | 按百分比缩短角色操作的制造机加工物品所需的时间。                                                                                                                     |
| BallastFloraDamageMultiplier                        | 按百分比提高角色对压载舱菌群造成的伤害。                                                                                                                             |
| HoldBreathMultiplier                                | 延长角色缺氧时昏厥所需的时间。                                                                                                                                       |
| Apprenticeship                                      | 用于将角色的学徒身份设为某个职业。<br/>由 "apprenticeship" 天赋使用，需要通过 CharacterAbilityGivePermanentStat 指定职业。                                           |
| CPRBoost                                            | 按百分比提高角色进行心肺复苏时的复苏几率。                                                                                                                           |
| LockedTalents                                       | 可通过 CharacterAbilityGivePermanentStat 指定天赋的标识符，用于阻止某些天赋被解锁。                                                                                  |
| HireCostMultiplier                                  | 用于按百分比降低或提高雇佣某些职业的费用。                                                                                                                           |
| InventoryExtraStackSize                             | 用于提高角色物品栏中物品的堆叠数量。                                                                                                                                 |
| SoundRangeMultiplier                                | 修改角色发出的声音的传播范围（可用于让怪物更容易或更难听到角色）                                                                                                     |
| SightRangeMultiplier                                | 修改角色可被看见的距离（可用于让怪物更容易或更难看到角色）                                                                                                           |
| DualWieldingPenaltyReduction                        | 按百分比降低双持惩罚。                                                                                                                                               |
| NaturalMeleeAttackMultiplier                        | 对来自天生武器（肢体）的近战攻击的倍率加成。                                                                                                                         |
| NaturalRangedAttackMultiplier                       | 对来自天生武器（肢体）的远程攻击的倍率加成。                                                                                                                         |



## AbilityFlags
AbilityFlags 是一组可应用于角色的可切换标志。

| 值                                    | 描述                                                                                                  |
| ------------------------------------- | ----------------------------------------------------------------------------------------------------- |
| None                                  | 用于表示错误的 ability flag。不应使用。                                                               |
| MustWalk                              | 角色将无法奔跑。                                                                                      |
| ImmuneToPressure                      | 角色免疫压力。                                                                                        |
| IgnoredByEnemyAI                      | 角色不会成为敌方 AI 的目标。                                                                          |
| MoveNormallyWhileDragging             | 角色拖拽尸体时不会受到移动速度惩罚。                                                                  |
| CanTinker                             | 角色可以对物品进行改装。                                                                              |
| CanTinkerFabricatorsAndDeconstructors | 角色可以对制造机和分解器进行改装。                                                                    |
| TinkeringPowersDevices                | 使角色改装过的物品不消耗电力。                                                                        |
| GainSkillPastMaximum                  | 允许角色将技能提升到超过 100。                                                                        |
| RetainExperienceForNewCharacter       | 允许角色在作为新角色重生时保留经验。                                                                  |
| AllowSecondOrderedTarget              | 允许 CharacterAbilityApplyStatusEffectsToLastOrderedCharacter 影响最后被下令的 2 个角色。             |
| AlwaysStayConscious                   | 即使角色的生命力降到 0 以下，角色也会保持清醒。                                                       |
| CanNotDieToAfflictions                | 防止角色身上的病痛使角色的生命力降到致死阈值以下。<br/>角色仍可能因被压力压碎或头部被切断等原因死亡。 |


