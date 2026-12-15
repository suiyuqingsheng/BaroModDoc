---
lang: zh
title: "StatusEffect"
---

# StatusEffect


## StatusEffect
状态效果是一项可用于执行各种效果的功能：以某种方式修改某个实体的状态、生成事物、播放声音、发射粒子、制造火焰与爆炸、提高角色的技能等等。它们是制作 Barotrauma 模组的关键部分：例如，物品或生物的各种自定义行为通常都是通过状态效果创建的。

有几个与状态效果相关的术语对于充分利用本文档非常重要，需要理解：

- **执行状态效果的实体** \- 每个效果总是由某个*实体*来*执行*，例如一个物品或一个角色。例如，如果你使用一把枪，它可能会执行某个发射粒子的效果。

- **类型** \- 状态效果的类型决定效果在*何时*执行。例如，当物品被穿戴或使用时、当角色在水下或受到伤害时，或始终执行。

## ActionType

| 值                     | 描述                                                                                                                                                                                         |
| ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Always                 | 无论实体处于什么状态，每一帧都会执行。                                                                                                                                                       |
| OnPicked               | 当物品被拾起时执行。仅对物品有效。                                                                                                                                                           |
| OnUse                  | 当物品被使用时执行。“使用”物品的含义取决于物品本身，但通常指手持该物品并点击鼠标左键时发生的动作。仅对物品有效。                                                                             |
| OnSecondaryUse         | 当物品被手持且按住瞄准键时执行。仅对物品有效。<br/>在某些物品组件上还有少数特殊用法：为 Turret 蓄力时、投掷 Throwable 时，以及 DockingPort 解除对接时执行。                                  |
| OnWearing              | 在物品被穿戴期间持续执行。仅对可穿戴物品有效。                                                                                                                                               |
| OnContaining           | 当特定的 Containable 位于 ItemContainer 内时持续执行。仅对在 ItemContainer 组件中定义的 Containable 有效。                                                                                   |
| OnContained            | 当物品位于某个物品栏中时持续执行。仅对物品有效。                                                                                                                                             |
| OnNotContained         | 当物品不在任何物品栏中时持续执行。仅对物品有效。                                                                                                                                             |
| OnActive               | 当物品处于激活状态时持续执行。“激活”的含义取决于物品，但通常意味着物品已开启、已通电，并正在发挥其预期用途。仅对物品有效。                                                                   |
| OnFailure              | 当使用物品因技能检定失败而失败时执行。仅对物品有效。                                                                                                                                         |
| OnBroken               | 当使用该物品使其耐久度降至 0 时执行。仅对物品有效。                                                                                                                                          |
| OnFire                 | 当实体处于火焰的伤害范围内时持续执行。对物品和角色有效。                                                                                                                                     |
| InWater                | 当实体浸没在水中时持续执行。对物品和角色有效。                                                                                                                                               |
| NotInWater             | 当实体未浸没在水中时持续执行。对物品和角色有效。                                                                                                                                             |
| OnImpact               | 当实体以足够大的力度撞击某物时执行。对于物品，阈值由 Item.ImpactTolerance 决定，<br/>对于角色则由 Ragdoll.ImpactTolerance 决定。对物品和角色有效。                                           |
| OnEating               | 当角色正在进食另一个角色或物品时持续执行；当物品被角色消耗时，也会对物品调用。                                                                                                               |
| OnDamaged              | 当实体受到来自外部来源的伤害时执行（即病痛严重程度增加或物品自行劣化不计入其中）。<br/>对物品和角色有效。                                                                                    |
| OnSevered              | 当肢体（或义肢）被切断时执行。仅对肢体、义肢和基因拼接器有效。                                                                                                                               |
| OnProduceSpawned       | 当 Items.Components.Growable 产出物品时执行（例如植物结出果实时）。仅对带 Growable 的物品有效。                                                                                              |
| OnOpen                 | 当 Items.Components.Door 被打开时执行。仅对门有效。                                                                                                                                          |
| OnClose                | 当 Items.Components.Door 被关闭时执行。仅对门有效。                                                                                                                                          |
| OnSpawn                | 当实体生成时执行。对物品和角色有效。                                                                                                                                                         |
| OnSuccess              | 当使用物品通过技能检定时执行。仅对物品有效。                                                                                                                                                 |
| OnAbility              | 当 Ability（来自天赋的效果）触发该状态效果时执行。仅在 Ability 中有效；根据 Ability 的类型，目标可以是角色或物品。                                                                           |
| OnInserted             | 当特定的 Containable 被放入 ItemContainer 时执行一次。仅对在 ItemContainer 组件中定义的 Containable 有效。如果在加载现有潜艇或角色时物品被放入容器（即物品原本就“已在”容器中），则不会执行。 |
| OnRemoved              | 当特定的 Containable 从 ItemContainer 中被取出时执行一次。仅对在 ItemContainer 组件中定义的 Containable 有效。                                                                               |
| OnDeconstructing       | 当物品/角色正在被拆解时持续执行。                                                                                                                                                            |
| OnDeconstructed        | 当物品/角色被拆解时执行一次。                                                                                                                                                                |
| Undefined              | 用于尚未从目标状态效果继承类型的状态效果覆盖定义。                                                                                                                                           |
| OnDeath                | 当角色死亡时执行。仅对角色有效。                                                                                                                                                             |
| OnTreatment            | 当物品通过健康界面（Item.ApplyTreatment）被施用时执行。<br/>与 OnSuccess 和 OnUse 不同，将物品作为近战武器挥击时不会触发此效果。                                                             |
| OnEquippedAsProsthetic | 当通过健康界面装备义肢时执行。义肢物品可能会将其与 OnSevered 一起使用，本效果部分对应后者。                                                                                                  |
| OnLatched              | 当角色使用 LatchOntoAI 吸附到某物（潜艇、关卡墙壁或角色）上时持续执行。仅对角色有效。                                                                                                        |




- **状态效果的目标** \- 状态效果需要有一个*目标*。目标决定该效果影响哪个实体——它通常与执行效果的实体相同，但也可以是其他对象：例如，潜水服可能有一个*以*其内部的氧气瓶*为目标*的状态效果，使氧气瓶在穿戴潜水服时逐渐消耗。

## TargetType

| 值                        | 描述                                                                                                                                                                    |
| ------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| This                      | 定义该状态效果的实体（物品、角色、肢体）。                                                                                                                              |
| Parent                    | 对于物品，指该物品所在的容器（如果有）。对于肢体，指该肢体所属的角色。                                                                                                  |
| Character                 | 定义该状态效果的角色。对于物品和攻击，指使用该物品/攻击的角色。                                                                                                         |
| Contained                 | 定义该状态效果的实体的物品栏中所包含的物品。                                                                                                                            |
| NearbyCharacters          | 定义该状态效果的实体附近的角色。范围通过 Range 定义。                                                                                                                   |
| NearbyItems               | 定义该状态效果的实体附近的物品。范围通过 Range 定义。                                                                                                                   |
| UseTarget                 | 物品/攻击所作用的对象实体。                                                                                                                                             |
| Hull                      | 实体所在的船体。                                                                                                                                                        |
| Limb                      | 物品/攻击所作用的对象实体。对于角色，指该角色肢体中的第一个匹配项（可使用 targetLimbs 指定具体哪个肢体）。                                                              |
| AllLimbs                  | 效果所作用角色的所有肢体。                                                                                                                                              |
| LastLimb                  | 效果所作用角色的最后一个肢体。                                                                                                                                          |
| LinkedEntities            | 此物品所链接到的所有实体（物品、结构）。仅对物品有效。                                                                                                                  |
| LinkedItemComponent       | 链接到此物品的物品中，第一个符合 StatusEffect.TargetItemComponent 定义的组件。仅对物品有效。                                                                            |
| ParentLinkedItemComponent | 链接到此物品的父级（容器）的物品中，第一个符合 TargetItemComponent 定义的组件。例如，与此物品所在的装填器相连的磁轨炮中的 Turret 组件。仅当物品位于容器内时对物品有效。 |
| Undefined                 | 用于尚未从其目标状态效果继承目标的状态效果覆盖定义。                                                                                                                    |




### Examples

下面是一个简单状态效果的示例，它使物品在水下时每秒劣化 10 个单位。

```xml
<Item identifier="watersensitiveitem" name="Water-sensitive Item">
  <ItemComponent>
	<StatusEffect type="InWater" target="This" Condition="-10.0" />
  </ItemComponent>
</Item>
```

注意目标“This”：这里它指物品本身。

另一点需要注意的是耐久度的减少是如何定义的。状态效果可以修改目标实体的任何*属性*（有关不同种类实体的完整属性列表，请参阅[内容类型文档](../Intro/ContentTypes.html)）。这里我们修改的是物品的“Condition”属性。默认情况下，该值被视为“每秒变化多少”，在本例中即每秒减少 1 点耐久度。如果我们希望物品一浸没在水中就立即损坏，则应使用 'setvalue' 属性，如下所示：

```xml
<Item identifier="watersensitiveitem" name="Water-sensitive Item">
  <ItemComponent>
	<StatusEffect type="InWater" target="This" Condition="0.0" setvalue="true" />
  </ItemComponent>
</Item>
```

但如果我们想制造一把每次开火时耐久度减少 10 的枪呢？我们不能使用 setvalue，也不能让数值每秒减少 10：我们需要的是瞬间减少 10。可以这样实现：

```xml
<Item identifier="fragilegun" name="A Rather Poor Gun">
  <ItemComponent>
	<StatusEffect type="OnUse" target="This" Condition="-10.0" disabledeltatime="true" />
  </ItemComponent>
</Item>
```

此处的区别在于 *disabledeltatime* 属性。Delta time 指经过的时间量，在这里我们希望完全忽略它，将“-10”视为瞬时的减少量。

换言之，数值会被视为每帧的增量，而不是每秒的增量。请注意，你很可能只应在不随时间持续运行的“一次性”即时效果中使用此属性。例如，将此属性添加到前面那个对水敏感的物品上会导致奇怪的结果：物品在水下时会以每帧 10 个单位的速度不断劣化。

### 属性 {#attributes}

| 属性                             | 类型                         | 默认值                               | 描述                                                                                                                                                                                                                                                                                                           |
| -------------------------------- | ---------------------------- | ------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Identifier                       | Identifier                   | ""                                   | 可选标识符，可用于覆盖特定的状态效果。例如，弹药箱可以覆盖为炮塔定义的某些状态效果。                                                                                                                                                                                                                           |
| OnlyInside                       | bool                         | false                                | 若启用，此效果只能在船体内部执行。                                                                                                                                                                                                                                                                             |
| OnlyOutside                      | bool                         | false                                | 若启用，此效果只能在船体外部执行。                                                                                                                                                                                                                                                                             |
| OnlySharedhull                   | bool                         | false                                | 若启用，此效果只会影响同一船体内的目标。仅与 Range 配合使用。                                                                                                                                                                                                                                                  |
| OnlyPlayerTriggered              | bool                         | -                                    | 若启用，仅当实体受到来自玩家角色<br/>（由人类玩家控制的角色）的伤害时效果才会执行。仅对角色以及类型为 ActionType.OnDamaged 的效果有效。                                                                                                                                                                        |
| AllowWhenBroken                  | bool                         | false                                | 当施加该状态效果的物品已损坏时，该状态效果是否仍可生效？                                                                                                                                                                                                                                                       |
| Interval                         | float                        | 0                                    | 效果的执行间隔。delay 与 interval 的区别在于：带有 delay 的效果在调用 Apply 时会立即<br/>查找目标、检查条件等，但直到延迟时间过去后才会施加效果。带有 interval 的效果在<br/>调用 Apply 时检查间隔是否已经过去，如果是则施加效果，否则什么也不做。出于性能考虑，建议使用此项。                                  |
| RandomizeInitialInterval         | bool                         | false                                | 仅在设置了 Interval 时相关。<br/>若为 true，初始间隔计时器会随机化，这意味着效果首次执行需要 0-Interval 秒。                                                                                                                                                                                                   |
| TargetContainedRecursively       | bool                         | false                                | 使 TargetType.Contained 同时递归地以子容器内的所有物品为目标。                                                                                                                                                                                                                                                 |
| Duration                         | float                        | 0                                    | 效果的持续时间（秒）。请注意，若 Stackable 为 true，<br/>同一时间可能有多个效果实例在运行。<br/>换言之，如果效果有持续时间并且每帧都会执行，你大概希望<br/>将其设为不可叠加，否则会导致大量重叠的效果同时运行。                                                                                                |
| disableDeltaTime                 | bool                         | false                                | 若设为 true，数值不会乘以经过的时间。<br/>换言之，数值会被视为每帧的增量，而不是每秒的增量。<br/>适用于只打算运行一帧的效果（例如开火、爆炸）。                                                                                                                                                                |
| setValue                         | bool                         | false                                | 若设为 true，效果会将目标的属性设为给定的值，而不是在现有值上增加给定的值。                                                                                                                                                                                                                                    |
| Stackable                        | bool                         | true                                 | 仅当效果具有持续时间或延迟时有效。如果效果已经在施加中，它是否可以再次施加到相同的目标上？                                                                                                                                                                                                                     |
| ResetDurationWhenReapplied       | bool                         | true                                 | 仅当效果不可叠加且具有持续时间时有效。如果效果在已运行期间被重新施加，是否应重置现有效果的持续时间（即让现有效果继续运行）？                                                                                                                                                                                   |
| CheckConditionalAlways           | bool                         | false                                | 仅适用于具有持续时间或延迟的状态效果。条件检查是只在效果触发时进行，<br/>还是在整个持续时间内 / 在延迟结束且效果执行时进行？换言之，若为 false，条件<br/>只在效果触发时检查一次，但此后效果可以在整个持续时间内继续运行，或者在<br/>延迟结束后必然执行。                                                       |
| TargetItemComponent              | Identifier                   | ""                                   | 若设置为目标的某个 ItemComponent 的名称，效果只作用于该组件。<br/>仅对物品有效。                                                                                                                                                                                                                               |
| TargetParticleEmitter            | Identifier                   | ""                                   | 若设置，效果只会修改目标中以该 id 定义的粒子发射器。                                                                                                                                                                                                                                                           |
| TargetSlot                       | int                          | -1                                   | 目标必须位于的槽位索引。仅当以 Contained 物品为目标时有效。                                                                                                                                                                                                                                                    |
| Range                            | float                        | 0                                    | 目标与执行效果的实体之间的距离上限。仅当以 NearbyCharacters 或 NearbyItems 为目标时适用。                                                                                                                                                                                                                      |
| Offset                           | Vector2                      | Zero                                 | 添加到效果执行位置的偏移量。仅当效果执行的内容与位置相关时才有意义，<br/>例如发射粒子或爆炸、生成物体或播放声音。                                                                                                                                                                                              |
| OffsetCopiesEntityTransform      | bool                         | false                                | Offset 是否应根据执行此效果的实体进行旋转、翻转和缩放？<br/>目前仅支持物品中的状态效果。                                                                                                                                                                                                                       |
| RandomOffset                     | float                        | 0                                    | 添加到效果执行位置的随机偏移量（随机方向）。仅当效果执行的内容与位置相关时才有意义，<br/>例如发射粒子或爆炸、生成物体或播放声音。                                                                                                                                                                              |
| CanGiveMedicalSkill              | bool                         | true                                 | 通常，使用状态效果治疗某人的病痛会根据目标恢复的生命值给予一定量的医疗技能。<br/>此项可用于禁用该行为，以防存在某些物品“治疗”了某人，却不被视为医疗物品，或不应给予医疗技能的情况。                                                                                                                            |
| randomCondition                  | Vector2                      | Zero                                 |                                                                                                                                                                                                                                                                                                                |
| EventTargetTag                   | Identifier                   | Same as triggeredEventTargetTag      | 如果该效果触发了一个脚本化事件，则此效果的目标会使用指定的标签被添加为该事件的目标。<br/>例如，物品可以有一个在用于某个角色时执行的效果，并触发一个让该角色说点什么事的事件。                                                                                                                                  |
| EventEntityTag                   | Identifier                   | Same as triggeredEventEntityTag      | 如果该效果触发了一个脚本化事件，则执行此效果的实体会使用指定的标签被添加为该事件的目标。<br/>例如，角色可以有一个在角色受到伤害时执行的效果，并触发一个让该角色说点什么事的事件。                                                                                                                              |
| EventUserTag                     | Identifier                   | Same as triggeredEventUserTag        | 如果该效果触发了一个脚本化事件，则状态效果的使用者（即导致其发生的角色，例如使用了物品的角色）会使用指定的标签被添加为该事件的目标。<br/>例如，枪可以有一个在角色使用它时执行的效果，并触发一个让该角色说点什么事的事件。                                                                                      |
| spawnItemRandomly                | bool                         | false                                | 若启用，此效果配置生成的物品中会随机选择一个，而不是全部生成。                                                                                                                                                                                                                                                 |
| spawnCharacterRandomly           | bool                         | false                                | 若启用，此效果配置生成的角色中会随机选择一个，而不是全部生成。                                                                                                                                                                                                                                                 |
| multiplyAfflictionsByMaxVitality | bool                         | false                                | 病痛强度是否应与角色的最大生命值成正比？<br/>换言之，启用后，此效果造成的病痛强度在最大生命值更高的角色身上会更高。<br/>可用于让角色无论最大生命值多少，都承受相同比例程度的伤害。                                                                                                                             |
| UnlockRecipes                    | ImmutableHashSet<Identifier> | -                                    | 可用于让效果为全体船员全局解锁一个制造配方（或多个用逗号分隔的配方）。                                                                                                                                                                                                                                         |
| SeverLimbs,severlimbsprobability | float                        | Same as defaultSeverLimbsProbability | 切断被此状态效果伤害的肢体的概率。如果效果以多个肢体为目标，则每个肢体都会以该概率被切断，直到达到 SeverLimbsCount。<br/>效果必须在肢体上施加病痛或使用 SeverLimb 子元素，此属性才会生效。仅当以角色或肢体为目标时有效。                                                                                       |
| delay                            | float                        | 0.0                                  | 可用于延迟效果的执行。例如，你可以有一个在角色受到伤害时触发的效果，<br/>但要过 5 秒后才开始产生任何作用。                                                                                                                                                                                                     |
| tags                             | string[]                     |                                      | 描述该状态效果的任意标签（或标签列表），可供条件（Conditionals）用来检查某个状态效果是否正在运行。<br/>例如，物品可以对某个角色执行一个标签为“poisoned”的状态效果，而该角色可以有一个效果，在带有该标签的效果处于激活状态时<br/>让该角色执行某些动作。                                                         |
| conditionalComparison            | Comparison                   | Or                                   | And/Or。是效果中定义的所有条件（Conditionals）都为真时效果才执行，还是其中任意一个为真时效果就执行？                                                                                                                                                                                                           |
| Any property of the target       | Any                          |                                      | 这些是状态效果的核心内容。你可以设置、增加或减少目标的任何数值，无论目标是物品、角色、肢体还是船体。<br/>默认情况下，该值会加到现有值上。如果你想直接设置该值，请使用 setValue 属性。<br/>例如，Condition="-5" 会使效果所针对的物品的耐久度每秒减少 5。如果目标没有<br/>指定名称的属性，则该属性不起任何作用。 |



### 元素 {#elements}


| 元素               | 类型                            | 描述                                                                                                                                                             |
| ------------------ | ------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| explosion          | [Explosion](Explosion.html)     | 效果触发时产生爆炸。                                                                                                                                             |
| fire               | -                               | 效果触发时引发指定大小的火灾。                                                                                                                                   |
| removeitem         | -                               | 移除效果所针对的所有物品。                                                                                                                                       |
| dropcontaineditems | -                               | 将效果所针对的物品或角色的物品栏中的所有物品掉落出来。                                                                                                           |
| dropitem           | -                               | 使效果所针对的所有物品从它们所在的物品栏中掉落。                                                                                                                 |
| removecharacter    | -                               | 移除效果所针对的所有角色；如果效果针对的是肢体，则移除这些肢体所属的角色。                                                                                       |
| breaklimb          | -                               | 切断效果所针对的所有肢体。                                                                                                                                       |
| hidelimb           | -                               | 隐藏效果所针对的所有肢体。                                                                                                                                       |
| requireditem       | [RelatedItem](RelatedItem.html) | 定义执行效果的实体必须拥有的物品。可以有多种用法：例如检查角色的物品栏或手中是否有某物、物品是否位于某种特定类型的容器内，或该物品内部是否有某种特定类型的物品。 |
| requireditems      | [RelatedItem](RelatedItem.html) | “requireditem”的别名。功能完全相同。                                                                                                                             |
| requiredaffliction | -                               | 目标必须受到哪种类型的病痛，该状态效果才会生效。仅当效果的类型为 OnDamaged 时有效。                                                                              |
| affliction         | -                               | 施加给效果所针对的角色或肢体的病痛。                                                                                                                             |
| aitrigger          | -                               | 可用于在 AI 角色身上触发某种行为变化。仅适用于敌方角色，不适用于人类。                                                                                           |
| triggeranimation   | -                               | 用于临时触发自定义动画。                                                                                                                                         |
| talenttrigger      | -                               | 可供 AbilityConditionStatusEffectIdentifier 用于对某种特定类型的状态效果触发作出反应。                                                                           |
| giveexperience     | -                               | 可用于向效果所针对的角色给予经验值。                                                                                                                             |
| giveskill          | GiveSkill                       | 可用于向效果所针对的角色给予技能点数。                                                                                                                           |
| conditional        | [Conditional](Conditional.html) | 效果执行所需满足的某种条件。更多信息请参阅 [Conditional](Conditional.html) 页面。                                                                                |

### Fire
效果触发时引发指定大小的火灾。

#### 属性 {#attributes-1}

| 属性 | 类型  | 默认值 | 描述                     |
| ---- | ----- | ------ | ------------------------ |
| size | float | 10.0f  | 火焰的初始宽度（像素）。 |

### RequiredAffliction
目标必须受到哪种类型的病痛，该状态效果才会生效。仅当效果的类型为 OnDamaged 时有效。

#### 属性 {#attributes-2}

| 属性             | 类型         | 默认值 | 描述                                           |
| ---------------- | ------------ | ------ | ---------------------------------------------- |
| identifier, type | Identifier[] |        | 病痛的标识符或类型，或病痛标识符或类型的列表。 |
| minstrength      | float        | 0.0f   | 目标必须受到的最低病痛强度。                   |

### Affliction
施加给效果所针对的角色或肢体的病痛。

#### 属性 {#attributes-3}

| 属性        | 类型       | 默认值 | 描述                                                           |
| ----------- | ---------- | ------ | -------------------------------------------------------------- |
| identifier  | Identifier |        | 要施加给目标的病痛的标识符。                                   |
| strength    | float      | 0.0f   | 要施加给目标的病痛的强度。                                     |
| probability | float      | 1.0f   | 对目标施加该病痛的概率（0 = 从不，0.5 = 50% 几率，1.0 = 总是） |


### TalentTrigger
可供 AbilityConditionStatusEffectIdentifier 用于对某种特定类型的状态效果触发作出反应。

#### 属性 {#attributes-4}

| 属性             | 类型       | 默认值 | 描述                                                                 |
| ---------------- | ---------- | ------ | -------------------------------------------------------------------- |
| effectidentifier | Identifier |        | 供天赋使用 AbilityConditionStatusEffectIdentifier 检查的任意标识符。 |

### TriggerAnimation
可以通过状态效果临时触发自定义动画。除非由状态效果持续维持，否则动画会自动切回默认动画。
例如可用于物品或病痛。

#### 属性 {#attributes-5}

| 属性            | 类型          | 默认值 | 描述                                                                                             |
| --------------- | ------------- | ------ | ------------------------------------------------------------------------------------------------ |
| type            | AnimationType |        | 必须定义。可用选项：Walk、Run、SwimSlow、SwimFast、Crouch。                                      |
| filename        | string        |        | 动画文件的文件名，不带扩展名（.xml）。该文件必须位于角色的 Animations 文件夹中。                 |
| path            | ContentPath   |        | 文件的路径，例如“%ModDir%/CustomRun.xml”。可以位于任何文件夹中，也可以位于与角色不同的内容包中。 |
| priority        | float         | 0.0f   | 用于避免多个状态效果在触发动画时势均力敌地“争抢”的情况。                                         |
| expectedspecies | Identifier    |        | 用于定义应拥有这些动画的物种名称。找不到动画时会抛出错误。                                       |


### GiveExperience
可用于向效果所针对的角色给予经验值。

#### 属性 {#attributes-6}

| 属性   | 类型 | 默认值 | 描述                 |
| ------ | ---- | ------ | -------------------- |
| amount | int  |        | 要给予的经验值数量。 |


## ItemSpawnInfo
定义由效果生成的物品，以及它们的生成位置和方式。

### 属性 {#attributes-7}

| 属性                   | 类型              | 默认值             | 描述                                                                                                                       |
| ---------------------- | ----------------- | ------------------ | -------------------------------------------------------------------------------------------------------------------------- |
| SpawnIfInventoryFull   | bool              | false              | 即使容器已经满了，是否仍然生成该物品？                                                                                     |
| SpawnIfNotInInventory  | bool              | false              | 即使此物品不在物品栏中，是否仍然生成该物品？仅当 SpawnPosition 设为 SpawnPositionType.SameInventory 时有效。默认为 false。 |
| SpawnIfCantBeContained | bool              | true               | 即使容器无法容纳该类型的物品或已经满了，是否仍然生成该物品？                                                               |
| Impulse                | float             | -                  | 物品生成时施加给它的冲量（即物品被推出的速度）。                                                                           |
| 条件                   | float             | 1                  | 物品生成时的耐久度（1.0 = 最大）。                                                                                         |
| InheritCondition       | bool              | false              | 若启用，该物品将继承生成它的物品的耐久度。                                                                                 |
| Rotation               | float             | 0                  |                                                                                                                            |
| MinCount               | int               | Same as fixedCount | 要生成的物品的最小数量。使用“Count”可生成固定数量的物品。                                                                  |
| MaxCount               | int               | Same as fixedCount | 要生成的物品的最大数量。使用“Count”可生成固定数量的物品。                                                                  |
| Probability            | float             | 1                  | 生成物品的概率。0-1。                                                                                                      |
| Spread                 | float             | 0                  | 添加到生成位置的随机偏移量（像素）。                                                                                       |
| AimSpread              | float             | 0                  | 物品初始旋转的随机变化量（度）。                                                                                           |
| Equip                  | bool              | false              | 物品生成时是否自动装备？仅当物品生成在角色的物品栏中时有效。                                                               |
| SpawnPosition          | SpawnPositionType | This               | 物品应在何处生成？                                                                                                         |
| InheritEventTags       | bool              | false              |                                                                                                                            |



### SpawnPositionType

| 值                 | 描述                                                                       |
| ------------------ | -------------------------------------------------------------------------- |
| This               | 定义该状态效果的实体（物品、角色、肢体）的位置。                           |
| ThisInventory      | 定义该状态效果的实体（物品、角色、肢体）的物品栏。                         |
| SameInventory      | 状态效果的目标实体所在的同一物品栏。仅当目标是物品时有效。                 |
| ContainedInventory | 状态效果的目标实体的物品栏中某个物品的物品栏（例如角色物品栏中的容器）     |
| Target             | 状态效果所针对的实体的位置。如果有多个目标，则会在每个目标处生成一个物品。 |



### SpawnRotationType

| 值       | 描述                                                       |
| -------- | ---------------------------------------------------------- |
| None     | 中立（0）旋转。可以使用 Rotation 属性进一步旋转。          |
| This     | 执行该状态效果的实体的旋转                                 |
| Target   | 从被生成实体位置指向状态效果目标的旋转                     |
| Limb     | 执行该状态效果的肢体的旋转，或该状态效果所针对的肢体的旋转 |
| MainLimb | 执行该状态效果的角色主肢体（通常为躯干）的旋转             |
| Collider | 执行该状态效果的角色的碰撞体的旋转                         |
| Random   | 0 到 360 度之间的随机旋转。                                |



## AbilityStatusEffectIdentifier
可供 AbilityConditionStatusEffectIdentifier 用于检查某个特定的状态效果是否正在运行。

### 属性 {#attributes-8}

| 属性             | 类型       | 默认值 | 描述                             |
| ---------------- | ---------- | ------ | -------------------------------- |
| EffectIdentifier | identifier |        | Ability 可用于检查的任意标识符。 |



## GiveTalentInfo
效果执行时解锁一个或多个天赋。仅当目标是角色或肢体时有效。

### 属性 {#attributes-9}

| 属性              | 类型         | 默认值 | 描述                                                             |
| ----------------- | ------------ | ------ | ---------------------------------------------------------------- |
| TalentIdentifiers | Identifier[] | []     | 应解锁的天赋的标识符。                                           |
| GiveRandom        | bool         | false  | 若为 true 且定义了多个标识符，则会随机选择一个，而不是解锁全部。 |



## GiveSkill
效果执行时提高角色的技能。仅当目标是角色或肢体时有效。

### 属性 {#attributes-10}

| 属性                  | 类型       | 默认值 | 描述                                                                                        |
| --------------------- | ---------- | ------ | ------------------------------------------------------------------------------------------- |
| SkillIdentifier       | Identifier | ""     | 要提升的技能标识符。                                                                        |
| Amount                | float      | 0      | 技能提升的幅度。                                                                            |
| TriggerTalents        | bool       | true   | 角色获得技能时触发的天赋是否应由该效果触发？                                                |
| UseDeltaTime          | bool       | false  | 数值是否应乘以 delta time？如果你想每帧给予技能增长，这会很有用。                           |
| Proportional          | bool       | false  | 数值是否应与当前技能等级成反比？<br/>即技能等级越高，技能增长越少。                         |
| AlwayShowNotification | bool       | false  | 无论技能提升多少，是否总是显示技能提升弹窗？<br/>通常只有当技能达到下一个整数值时才会显示。 |



## CharacterSpawnInfo
定义由效果生成的角色，以及它们的生成位置和方式。

### 属性 {#attributes-11}

| 属性                    | 类型       | 默认值 | 描述                                                                                                                       |
| ----------------------- | ---------- | ------ | -------------------------------------------------------------------------------------------------------------------------- |
| SpeciesName             | Identifier | ""     | 要生成的角色的物种名称（标识符）。                                                                                         |
| Count                   | int        | 1      | 要生成的角色数量。                                                                                                         |
| TransferBuffs           | bool       | false  | 执行效果的角色的增益是否应转移给生成的角色？适用于通过删除角色并在其位置生成新角色来将角色“转化”为其他事物的效果。         |
| TransferAfflictions     | bool       | false  | 执行效果的角色的病痛是否应转移给生成的角色？适用于通过删除角色并在其位置生成新角色来将角色“转化”为其他事物的效果。         |
| TransferInventory       | bool       | false  | 执行效果的角色的物品是否应转移给生成的角色？适用于通过删除角色并在其位置生成新角色来将角色“转化”为其他事物的效果。         |
| TotalMaxCount           | int        | 0      | 在当前关卡中，每个队伍中允许存在的给定物种、给定队伍的此类生物的最大数量；达到该数量后，此状态效果将停止继续生成。         |
| Stun                    | int        | 0      | 施加给生成角色的眩晕量。                                                                                                   |
| AfflictionOnSpawn       | Identifier | ""     | 施加给生成角色的病痛。                                                                                                     |
| AfflictionStrength      | int        | 1      | 施加给生成角色的病痛的强度。仅当定义了 AfflictionOnSpawn 时相关。                                                          |
| TransferControl         | bool       | false  | 控制执行效果的角色的玩家是否应获得生成角色的控制权？适用于通过删除角色并在其位置生成新角色来将角色“转化”为其他事物的效果。 |
| RemovePreviousCharacter | bool       | false  | 效果执行时是否应移除执行该效果的角色？适用于通过删除角色并在其位置生成新角色来将角色“转化”为其他事物的效果。               |
| Spread                  | float      | 0      | 添加到生成位置的随机散布量。如果效果会生成多个角色，可用于防止所有角色都在完全相同的位置生成。                             |
| Offset                  | Vector2    | "0,0"  | 添加到生成位置的偏移量。例如可用于使生成的角色位于执行效果的物品中心稍上方。                                               |
| InheritEventTags        | bool       | false  |                                                                                                                            |
| InheritTeam             | bool       | false  | 角色的队伍是否应继承自拥有该状态效果的实体？                                                                               |
| ForceFriendlyWithGroup  | Identifier | ""     | 强制生成的角色对指定群体友好。注意：正常的队伍友好逻辑仍然适用。                                                           |



## AITrigger
可用于在 AI 角色身上触发某种行为变化。仅适用于敌方角色，不适用于人类。

### 属性 {#attributes-12}

| 属性                | 类型    | 默认值 | 描述                                                                                  |
| ------------------- | ------- | ------ | ------------------------------------------------------------------------------------- |
| State               | AIState | Idle   | 角色应切换到的 AI 状态。                                                              |
| Duration            | float   | 0      | 角色应在指定状态中停留多久？若为 0，则该效果是永久的（除非被另一个 AITrigger 覆盖）。 |
| Probability         | float   | 1      | 此效果执行时 AI 切换状态的几率是多少？1 = 总是，0.5 = 50% 几率，0 = 从不。            |
| MinDamage           | float   | 0      | 角色必须受到多少伤害，此 AITrigger 才会激活？检查最近一次攻击对角色造成的伤害量。     |
| AllowToOverride     | bool    | true   | 此 AITrigger 能否覆盖其他处于激活状态的 AITrigger？                                   |
| AllowToBeOverridden | bool    | true   | 此 AITrigger 能否被其他 AITrigger 覆盖？                                              |


