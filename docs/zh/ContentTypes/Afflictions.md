---
lang: zh
title: "AfflictionPrefab"
---

# AfflictionPrefab
<sup>相关文件： [[Shared:AfflictionsFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/AfflictionsFile.cs) [[Shared:AfflictionPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Health/Afflictions/AfflictionPrefab.cs)</sup>

- **核心内容包必需：** 是

## AfflictionPrefab
AfflictionPrefab 是一种预制体，定义了一种可以施加到角色身上的病痛类型。
病痛有多个子类型，例如 AfflictionPrefabHusk、AfflictionPsychosis 和 AfflictionBleeding，可用于实现额外的功能。
定义新病痛时，其类型由元素名称决定。
```xml
<Afflictions>
  <!-- Defines a regular affliction. -->
  <Affliction identifier="mycoolaffliction1" />
  <!-- Defines an AfflictionPrefabHusk affliction. -->
  <AfflictionPrefabHusk identifier="mycoolaffliction2" />
  <!-- Defines an AfflictionBleeding affliction. -->
  <AfflictionBleeding identifier="mycoolaffliction3" />
</Afflictions>
```

### 属性 {#attributes}

| 属性                           | 类型         | 默认值                                                                                                              | 描述                                                                                                                                                                                                                |
| ------------------------------ | ------------ | ------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 类型                           | Identifier   | ""                                                                                                                  | 用于标识病痛类型的任意字符串。                                                                                                                                                                                      |
| TranslationOverride            | Identifier   | Same as Identifier                                                                                                  | 可设为另一个病痛的标识符，使此病痛<br/>复用相同的名称和描述。                                                                                                                                                       |
| ShowDescriptionInTooltip       | bool         | true                                                                                                                | 病痛的描述是否应包含在生命条上方病痛图标的工具提示中？                                                                                                                                                              |
| IsBuff                         | bool         | false                                                                                                               | 设为 true 后，游戏会将此病痛识别为增益效果。<br/>这意味着（除其他事项外）机器人不会尝试治疗它，<br/>并且生命 UI 会将受影响的肢体渲染为绿色而非红色。                                                                |
| AffectMachines                 | bool         | true                                                                                                                | 设为 true 后，此病痛可以影响被标记为<br/>机器的角色，例如 Fractal Guardian。                                                                                                                                        |
| ShowBarInHealthMenu            | bool         | true                                                                                                                | 设为 false 后，生命 UI 不会将病痛的强度<br/>显示为其指示器下方的条。                                                                                                                                                |
| HealableInMedicalClinic        | bool         | false if the affliction is a buff or has the type "geneticmaterialbuff" or "geneticmaterialdebuff", true otherwise. | 设为 true 后，此病痛可以在医疗诊所治疗。                                                                                                                                                                            |
| HealCostMultiplier             | float        | 1                                                                                                                   | 此病痛每单位强度会增加多少<br/>在医疗诊所治疗的费用。                                                                                                                                                               |
| BaseHealCost                   | int          | 0                                                                                                                   | 在医疗诊所治疗此病痛的最低费用。                                                                                                                                                                                    |
| Duration                       | float        | 0                                                                                                                   | 病痛的持续时间，单位为秒。若设为 0，病痛不会过期。                                                                                                                                                                  |
| LimbSpecific                   | bool         | false                                                                                                               | 设为 true 后，病痛影响单个肢体。否则影响整个角色。                                                                                                                                                                  |
| HideIconAfterDelay             | bool         | false                                                                                                               | 设为 true 后，此病痛的图标将在 5 秒后从 HUD 隐藏。                                                                                                                                                                  |
| ActivationThreshold            | float        | 0                                                                                                                   | 病痛生效所需的强度阈值                                                                                                                                                                                              |
| ShowIconThreshold              | float        | max( ActivationThreshold , 0.05 )                                                                                   | 在 UI 中显示病痛图标所需的强度阈值                                                                                                                                                                                  |
| ShowIconToOthersThreshold      | float        | Same as ShowIconThreshold                                                                                           | 通过健康扫描仪或健康界面向他人显示病痛图标所需的强度阈值                                                                                                                                                            |
| MaxStrength                    | float        | 100                                                                                                                 | 此病痛可达到的最大强度。                                                                                                                                                                                            |
| GrainBurst                     | float        | 0                                                                                                                   | 当此病痛强度增加时应用的辐射颗粒效果强度。                                                                                                                                                                          |
| ShowInHealthScannerThreshold   | float        | -                                                                                                                   | 使用健康扫描仪时显示病痛图标所需的强度阈值                                                                                                                                                                          |
| TreatmentThreshold             | float        | max( ActivationThreshold , 10 )                                                                                     | 机器人尝试治疗病痛前，病痛需要达到的强度。<br/>也会影响病痛何时显示在合适治疗列表中。                                                                                                                               |
| TreatmentSuggestionThreshold   | float        | Same as TreatmentThreshold                                                                                          | 在健康界面中显示治疗建议所需的病痛强度。<br/>默认为 TreatmentThreshold。                                                                                                                                            |
| DamageOverlayAlpha             | float        | 0                                                                                                                   | 受此病痛影响的肢体上血迹伤害叠加层的透明度。1 = 满强度。                                                                                                                                                            |
| BurnOverlayAlpha               | float        | 0                                                                                                                   | 受此病痛影响的肢体上烧伤效果（更深的色调）的透明度。1 = 满强度。                                                                                                                                                    |
| KarmaChangeOnApplied           | float        | 0                                                                                                                   | 玩家将病痛施加到某人身上时业力变化的量（按病痛的强度计算）                                                                                                                                                          |
| IconColors                     | Color[]      | -                                                                                                                   | 定义根据病痛的当前强度以何种颜色渲染此病痛图标的<br/>渐变。                                                                                                                                                         |
| AfflictionOverlayAlphaIsLinear | bool         | false                                                                                                               | 设为 true 且病痛具有 AfflictionOverlay 元素时，叠加层的透明度将严格与其强度成正比。<br/>否则，叠加层的透明度将根据其激活阈值和效果确定。                                                                            |
| AchievementOnReceived          | Identifier   | ""                                                                                                                  |                                                                                                                                                                                                                     |
| AchievementOnRemoved           | Identifier   | ""                                                                                                                  | 当病痛从受控角色身上移除时获得的 Steam 成就。                                                                                                                                                                       |
| Targets                        | Identifier[] | []                                                                                                                  | 此病痛允许影响的物种列表。                                                                                                                                                                                          |
| ResetBetweenRounds             | bool         | false                                                                                                               | 设为 true 后，此病痛不会在回合之间保留。                                                                                                                                                                            |
| DamageParticles                | bool         | true                                                                                                                | 角色受到此病痛时是否应发射伤害粒子？<br/>仅当病痛的类型为 "bleeding" 或 "damage" 时相关。                                                                                                                           |
| WeaponsSkillGain               | float        | 0                                                                                                                   | 一个任意修饰符，影响你对目标施加病痛时武器技能提升多少。<br/>仅当目标为敌对时技能才会提升。                                                                                                                         |
| MedicalSkillGain               | float        | 0                                                                                                                   | 一个任意修饰符，影响你对目标施加病痛时医疗技能提升多少。<br/>如果病痛造成伤害，或属于 'poison' 或 'paralysis' 类型，则仅当目标为敌对时技能才会提升。<br/>如果病痛属于 'buff' 类型，则仅当目标为友方时技能才会提升。 |



### 元素 {#elements}

| 元素                      | 类型                              | 描述                                                                                                                                                    |
| ------------------------- | --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| icon                      | Sprite                            | UI 中用于表示此病痛的图标。                                                                                                                             |
| afflictionoverlay         | Sprite                            | 此病痛激活时覆盖受影响玩家整个屏幕的精灵。<br/>其透明度由当前生效效果的 MinAfflictionOverlayAlphaMultiplier 和 MaxAfflictionOverlayAlphaMultiplier 控制 |
| afflictionoverlayanimated | SpriteSheet                       | 此病痛激活时覆盖受影响玩家整个屏幕的精灵。<br/>其透明度由当前生效效果的 MinAfflictionOverlayAlphaMultiplier 和 MaxAfflictionOverlayAlphaMultiplier 控制 |
| description               | [Description](#description)       |                                                                                                                                                         |
| effect                    | [Effect](#effect)                 | 在不同强度级别应用的效果。<br/>任意时刻只能应用一个效果，因此它们的范围应定义为不重叠。                                                                 |
| periodiceffect            | [PeriodicEffect](#periodiceffect) | PeriodicEffect 会定期对角色应用 StatusEffect。                                                                                                          |



## AfflictionPrefabHusk
AfflictionPrefabHusk 是一种特殊类型的病痛，为 husk 感染添加了额外功能。


### 属性 {#attributes-1}

| 属性                      | 类型       | 默认值                  | 描述                                                                                                                  |
| ------------------------- | ---------- | ----------------------- | --------------------------------------------------------------------------------------------------------------------- |
| HuskedSpeciesName         | Identifier | ""                      | 当 husk 感染达到最终阶段后，用于转化受影响角色的<br/>husk 物种。                                                      |
| TransferBuffs             | bool       | true                    | 设为 true 后，husk 转化完成后所有增益效果都会转移到转化后的<br/>角色。                                                |
| SendMessages              | bool       | true                    | 设为 true 后，受影响的玩家将在屏幕上看到描述 husk 感染症状的消息，<br/>受影响的机器人也会谈论其当前的 husk 感染阶段。 |
| CauseSpeechImpediment     | bool       | true                    | 设为 true 后，一旦病痛达到休眠阶段，受影响角色的<br/>言语将受到阻碍。                                                 |
| NeedsAir                  | bool       | false                   | 设为 false 后，一旦病痛达到活跃阶段，受影响角色将不再<br/>需要空气。                                                  |
| ControlHusk               | bool       | false                   | 设为 true 后，受影响玩家在转化为 husk 后<br/>将保留对其角色的控制权。                                                 |
| DormantThreshold          | float      | 50% of MaxStrength      | husk 感染处于休眠阶段的最低强度。<br/>它必须小于或等于 ActiveThreshold。                                              |
| ActiveThreshold           | float      | 75% of MaxStrength      | husk 感染处于活跃阶段的最低强度。<br/>它必须大于或等于 DormantThreshold 且小于或等于 TransitionThreshold。            |
| TransitionThreshold       | float      | Same as MaxStrength     | husk 感染处于最终阶段的最低强度。<br/>它必须大于或等于 ActiveThreshold。                                              |
| TransformThresholdOnDeath | float      | Same as ActiveThreshold | 受影响角色死亡时转化为 husk 所需的<br/>最低病痛强度。                                                                 |



## 描述 {#description}
description 元素可用于定义病痛的描述，这些描述会在特定条件下显示；
例如仅向其他玩家显示或仅在特定强度级别显示的描述。


### 属性 {#attributes-2}

| 属性           | 类型                                                     | 默认值 | 描述                                 |
| -------------- | -------------------------------------------------------- | ------ | ------------------------------------ |
| TextIdentifier | Identifier                                               | ""     | 用于从本地化文件设置文本的文本标签。 |
| MinStrength    | float                                                    | 0      | 显示描述所需的最低强度。             |
| MaxStrength    | float                                                    | 100    | 显示描述所需的最大强度。             |
| Target         | [TargetType](#targettype "Who can see the description.") | Any    | 谁可以看到此描述。                   |
| Text           | string                                                   | ""     | 描述的原始文本。                     |



## TargetType

| 值             | 描述                                         |
| -------------- | -------------------------------------------- |
| Any            | 所有人都可以看到此描述。                     |
| Self           | 只有受影响的角色可以看到此描述。             |
| OtherCharacter | 受影响的角色看不到此描述，但其他人可以看到。 |



## Effect
效果是为病痛添加功能的主要方式。


### 属性 {#attributes-3}

| 属性                                | 类型       | 默认值                                                              | 描述                                                                                                                                     |
| ----------------------------------- | ---------- | ------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| MinStrength                         | float      | 0                                                                   | 此效果激活所需的最低病痛强度。                                                                                                           |
| MaxStrength                         | float      | 0                                                                   | 此效果将处于激活状态的最大病痛强度。                                                                                                     |
| MinVitalityDecrease                 | float      | 0                                                                   | 在此效果最低强度时损失的生命力。                                                                                                         |
| MaxVitalityDecrease                 | float      | 0                                                                   | 在此效果最高强度时损失的生命力。                                                                                                         |
| StrengthChange                      | float      | 0                                                                   | 此效果激活期间，病痛的强度每秒变化多少。                                                                                                 |
| MultiplyByMaxVitality               | bool       | false                                                               | 设为 true 后，MinVitalityDecrease 和 MaxVitalityDecrease 表示受影响角色最大生命力的一部分（1 表示 100%），而不是对所有物种使用相同的量。 |
| MinScreenBlur                       | float      | 0                                                                   | 在此效果最低强度时的模糊效果强度。                                                                                                       |
| MaxScreenBlur                       | float      | 0                                                                   | 在此效果最高强度时的模糊效果强度。                                                                                                       |
| MinScreenDistort                    | float      | 0                                                                   | 在此效果最低强度时的通用扭曲效果强度。                                                                                                   |
| MaxScreenDistort                    | float      | 0                                                                   | 在此效果最高强度时的通用扭曲效果强度。                                                                                                   |
| MinRadialDistort                    | float      | 0                                                                   | 在此效果最低强度时的径向扭曲效果强度。                                                                                                   |
| MaxRadialDistort                    | float      | 0                                                                   | 在此效果最高强度时的径向扭曲效果强度。                                                                                                   |
| MinChromaticAberration              | float      | 0                                                                   | 在此效果最低强度时的色差效果强度。                                                                                                       |
| MaxChromaticAberration              | float      | 0                                                                   | 在此效果最高强度时的色差效果强度。                                                                                                       |
| GrainColor                          | Color      | <div style="background: rgba(255,255,255,1);">255,255,255,255</div> | 辐射颗粒效果颜色。                                                                                                                       |
| MinGrainStrength                    | float      | 0                                                                   | 在此效果最低强度时的辐射颗粒效果强度。                                                                                                   |
| MaxGrainStrength                    | float      | 0                                                                   | 在此效果最高强度时的辐射颗粒效果强度。                                                                                                   |
| ScreenEffectFluctuationFrequency    | float      | 0                                                                   | 应用于此病痛效果引起的视觉效果的最大波动速率。实际波动与病痛的当前强度成正比。                                                           |
| MinAfflictionOverlayAlphaMultiplier | float      | 1                                                                   | 在此效果最低强度时病痛叠加层透明度的乘数。详情请参阅元素列表。                                                                           |
| MaxAfflictionOverlayAlphaMultiplier | float      | 1                                                                   | 在此效果最高强度时病痛叠加层透明度的乘数。详情请参阅元素列表。                                                                           |
| MinBuffMultiplier                   | float      | 1                                                                   | 在此效果最低强度时每个增益效果衰减速率的乘数。仅适用于 BuffDurationIncrease 类的病痛。                                                   |
| MaxBuffMultiplier                   | float      | 1                                                                   | 在此效果最高强度时每个增益效果衰减速率的乘数。仅适用于 BuffDurationIncrease 类的病痛。                                                   |
| MinSpeedMultiplier                  | float      | 1                                                                   | 在此效果最低强度时应用于受影响角色速度的乘数。                                                                                           |
| MaxSpeedMultiplier                  | float      | 1                                                                   | 在此效果最高强度时应用于受影响角色速度的乘数。                                                                                           |
| MinSkillMultiplier                  | float      | 1                                                                   | 在此效果最低强度时应用于受影响角色所有技能等级的乘数。                                                                                   |
| MaxSkillMultiplier                  | float      | 1                                                                   | 在此效果最高强度时应用于受影响角色所有技能等级的乘数。                                                                                   |
| MinResistance                       | float      | 0                                                                   | 在此效果最低强度时对 ResistanceFor 所指定病痛应用的抗性量。                                                                              |
| MaxResistance                       | float      | 0                                                                   | 在此效果最高强度时对 ResistanceFor 所指定病痛应用的抗性量。                                                                              |
| DialogFlag                          | Identifier | ""                                                                  | AI 用于确定此效果激活时要说的对话行的标识符。                                                                                            |
| Tag                                 | Identifier | ""                                                                  | 此效果激活时，敌人 AI 可用于将受影响角色作为目标的标签。                                                                                 |
| MinFaceTint                         | Color      | <div style="background: rgba(0,0,0,0);">0,0,0,0</div>               | 在此效果最低强度时给受影响角色面部着色的颜色。Alpha 通道用于确定给角色面部着色的程度。                                                   |
| MaxFaceTint                         | Color      | <div style="background: rgba(0,0,0,0);">0,0,0,0</div>               | 在此效果最高强度时给受影响角色面部着色的颜色。Alpha 通道用于确定给角色面部着色的程度。                                                   |
| MinBodyTint                         | Color      | <div style="background: rgba(0,0,0,0);">0,0,0,0</div>               | 在此效果最低强度时给受影响角色全身着色的颜色。Alpha 通道用于确定给角色着色的程度。                                                       |
| MaxBodyTint                         | Color      | <div style="background: rgba(0,0,0,0);">0,0,0,0</div>               | 在此效果最高强度时给受影响角色全身着色的颜色。Alpha 通道用于确定给角色着色的程度。                                                       |
| ThermalOverlayRange                 | float      | 0                                                                   | 由此病痛启用的“热成像护目镜叠加层”的范围。                                                                                               |
| ThermalOverlayColor                 | Color      | <div style="background: rgba(255,0,0,1);">255,0,0,255</div>         | 由此病痛启用的“热成像护目镜叠加层”的颜色。仅当 ThermalOverlayRange 大于 0 时才有效果。                                                   |
| ConvulseAmount                      | float      | 0                                                                   | 此效果激活时对角色布娃娃的抽搐/痉挛效果的乘数。                                                                                          |



### 元素 {#elements-1}

| 元素         | 类型                                             | 描述                                               |
| ------------ | ------------------------------------------------ | -------------------------------------------------- |
| statuseffect | [StatusEffect](../Misc/StatusEffect.md) | 病痛激活时施加在角色身上的 statuseffect            |
| abilityflag  | [AppliedAbilityFlag](#appliedabilityflag)        | 只要效果处于激活状态，就会在角色上启用指定的标志。 |



## AppliedAbilityFlag
只要效果处于激活状态，就会为角色启用的标志。
```xml
<Effect minstrength="0" maxstrength="100">
  <!-- Grants pressure immunity to the character while the effect is active. -->
  <AbilityFlag flagtype="ImmuneToPressure" />
</Effect>
```

### 属性 {#attributes-4}

| 属性     | 类型         | 默认值 | 描述                 |
| -------- | ------------ | ------ | -------------------- |
| FlagType | AbilityFlags | None   | 要启用哪个能力标志。 |



## AppliedStatValue
效果激活时应用于受影响角色的 StatType，其大小与效果的强度成正比。
```xml
<Effect minstrength="0" maxstrength="100">
  <!-- Walking speed will be increased by 10% at strength 0, 20% at 50 and 30% at 100 -->
  <StatValue stattype="WalkingSpeed" minvalue="0.1" maxvalue="0.3" />
  <!-- Maximum health will be increased by 20% regardless of the effect strength -->
  <StatValue stattype="MaximumHealthMultiplier" value="0.2" />
</Effect>
```

### 属性 {#attributes-5}

| 属性     | 类型      | 默认值        | 描述                                                       |
| -------- | --------- | ------------- | ---------------------------------------------------------- |
| 值       | float     | 0             | 要应用的常量值，如果设置了 MinValue 或 MaxValue 则会被忽略 |
| StatType | StatTypes | None          | 要应用哪个 StatType                                        |
| MinValue | float     | Same as Value | 要应用的最小值                                             |
| MaxValue | float     | Same as Value | 要应用的最大值                                             |



## PeriodicEffect
PeriodicEffect 会定期对角色应用 StatusEffect。


### 属性 {#attributes-6}

| 属性        | 类型  | 默认值 | 描述                                                                            |
| ----------- | ----- | ------ | ------------------------------------------------------------------------------- |
| Interval    | float | 1.0    | 应用状态效果的频率，单位为秒。<br/>设置此属性会将最小和最大间隔都设为指定的值。 |
| MinInterval | float | 1.0    | 应用状态效果之间的最小间隔，单位为秒。                                          |
| MaxInterval | float | 1.0    | 应用状态效果之间的最大间隔，单位为秒。                                          |



### 元素 {#elements-2}

| 元素         | 类型                                    | 描述 |
| ------------ | --------------------------------------- | ---- |
| StatusEffect | [StatusEffect](../Misc/StatusEffect.md) |      |


