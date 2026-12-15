---
lang: zh
title: "Character"
---
# Character {#character}
<sup>相关文件：[[Shared:CharacterFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/CharacterFile.cs) [[Shared:CharacterPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/CharacterPrefab.cs) [[Shared:CharacterParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Params/CharacterParams.cs) [[Shared:RagdollParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Params/Ragdoll/RagdollParams.cs) [[Shared:AnimationParams.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/Params/Animation/AnimationParams.cs)</sup>

- **核心内容包必需：** 是

本页介绍角色的 XML 特性和子元素；如果 [角色编辑器不支持你想做的事情](../Editors/CharacterEditor.md#limitations)，你可能需要用文本编辑器来编辑它们。

## 根元素特性 {#root-element-attributes}

- `SpeciesName`：用于引用角色，类似 [Item 标识符](../ContentTypes/Item.md)。
- `VariantOf`：如果定义了，会告诉游戏继承另一个物种的子元素和特性。更多详情见 [变体](#variants) 一节。
- `SpeciesTranslationOverride`：引用另一个物种。仅当我们想复用其在 [Text 文件](../ContentTypes/Text.md) 中定义的名字时使用。
- `DisplayName`：覆盖角色的名称，显示给玩家的名字。如果在 [Text 文件](../ContentTypes/Text.md) 中定义了名字（例如 `<character.crawler>Crawler</character.crawler>`），请留空！
- `Group`：如果定义了，同一组中的不同物种会互相视为友方，不会互相攻击。
- `Humanoid`：如果设为 `true`，该角色是人形生物，与非人形角色相比有不同的动画约束。
- `HasInfo`：如果设为 `true`，可以为该物种的角色分配 [职业](Jobs.md)。
- `SpecifierTags`：如果设为 `true` 且 `HasInfo` 也设为 true，可以为该物种的角色附加标签。更多详情见 [带限定符标签的角色](#characters-with-specifier-tags) 一节。
- `CanInteract`：如果设为 `true`，该角色可以与物品交互。
- `Husk`：如果设为 `true`，AI 会将该角色视为遗骸（husk）。
- `UseHuskAppendage`：如果设为 `true`，该角色变成 husk 时会使用一个附着在布偶（ragdoll）上的特殊 husk 附肢。附肢在该 husk 化物种的角色文件中定义，例如 Humanhusk.xml 中的 `<huskappendage affliction="huskinfection" path="Content/Characters/Humanhusk/Huskappendage.xml" />`。
- `NeedsAir`：如果设为 `true`，该角色需要氧气才能生存。这也使该角色在潜艇外游泳时容易受到高压伤害。
- `NeedsWater`：如果设为 `true`，该角色不在水中时会像鱼一样慢慢窒息。
- `CanSpeak`：如果设为 `true`，该角色能够在聊天中发送消息。
- `ShowHealthBar`：如果设为 `true`，角色受伤时会在其上方显示生命条。默认为 true。
- `UseBossHealthBar`：如果设为 `true`，当玩家处于与该角色相关的遭遇中时，其生命值会显示在玩家屏幕顶部。
- `Noise`：决定该角色移动时发出的声音大小，影响其他怪物能发现该角色的距离。角色的大小也会影响这一点。默认为 100。
- `Visibility`：定义该角色对其他怪物有多显眼。角色大小和移动速度也会影响怪物实际能探测到该角色的范围。默认为 100。
- `BloodDecal`：该角色流血时使用的 [贴花](Decals.md) 标识符。默认为 `blood`。
- `BleedParticleAir`：在干燥地方流血时使用的 [粒子](Particles.md) 标识符。默认为 `blooddrop`。
- `BleedParticleWater`：在水中流血时使用的 [粒子](Particles.md) 标识符。默认为 `waterblood`。
- `BleedParticleMultiplier`：增加或减少生成的流血粒子数量的倍率。
- `CanEat`：如果设为 `true`，该角色能够啃食尸体。仅对非人形生物有效。
- `EatingSpeed`：啃食尸体所需时间的倍率。默认为 10。
- `UsePathFinding`：如果设为 `true`，该角色的 AI 会使用关卡中定义的路径点来寻找通往目标的路径。默认为 `true`。
- `PathFinderPriority`：较低的值会降低高负载寻路的调用频率。对于无关紧要的生物，设为较低的值以提高性能。
- `HideInSonar`：如果设为 `true`，该角色不会出现在声呐中。
- `HideInThermalGoggles`：如果设为 `true`，使用热成像护目镜时看不到该角色。
- `SonarDisruption`：如果设为大于零的值，该角色在范围内时会在声呐上产生干扰噪声。
- `DistantSonarRange`：该角色在声呐上显示“远距离”光点时的距离（用于某些深渊怪物）。
- `DisableDistance`：如果角色距离潜艇和玩家超过此值（以像素为单位），它将被禁用。该值的一半用于触发简化物理：禁用布偶，只更新主碰撞体。
- `SoundInterval`：游戏两次播放该角色声音之间等待的时间。
- `DrawLast`：如果设为 `true`，该角色会绘制在没有设置此项的角色之上。如果角色没有可变形精灵，则当前此项无效。
- `AITurretPriority`：告诉机器人在使用潜艇武器时有多倾向于将该角色作为目标。默认为 `1`。设为 `0` 可告诉机器人完全不瞄准该角色。与目标的距离会影响决策。
- `AISlowTurretPriority`：告诉机器人在使用标记为 \"slowturret\"（例如磁轨炮）的潜艇武器时有多倾向于将该角色作为目标。该标签是任意的，可以添加到任何炮塔上，优先级同理。默认为 `1`。如果 AITurretPriority 为 0 则不使用。与目标的距离会影响决策。
- `DespawnContainer`：该角色消失时，其物品被放入的物品的标识符或标签。

## 子元素 {#child-elements}

- `ragdolls` 与 `animations`：这些元素用于确定游戏应查找该角色布偶参数和动画参数的文件夹。[角色编辑器](../Editors/CharacterEditor.md#file-structure) 会生成这些元素，通常不需要直接编辑。文件夹中可以有多个文件，但每个角色同时只能有一组动画和布偶参数处于激活状态。

- `damageemitter`、`bloodemitter` 与 `gibemitter`：这些元素分别定义该角色受伤、流血和被肢解（例如被切断）时使用的粒子。
  - 示例：

```xml
<damageemitter particle="gib" drawontop="True" particleamount="10" velocitymin="50" velocitymax="300" anglemin="0" anglemax="360" scalemin="0.25" scalemax="0.5" emitinterval="0" particlespersecond="0" highqualitycollisiondetection="False" copyentityangle="False" />
<bloodemitter particle="blood" particleamount="10" anglemin="0" anglemax="0" scalemin="1" scalemax="1" velocitymin="0" velocitymax="0" emitinterval="0" particlespersecond="0" highqualitycollisiondetection="False" copyentityangle="False" />
<bloodemitter particle="waterblood" particleamount="1" anglemin="0" anglemax="0" scalemin="1" scalemax="1" velocitymin="0" velocitymax="0" emitinterval="0" particlespersecond="0" highqualitycollisiondetection="False" copyentityangle="False" />
<gibemitter particle="gib" particleamount="20" velocitymin="200" velocitymax="700" anglemin="0" anglemax="360" scalemin="1" scalemax="1" emitinterval="0" particlespersecond="0" highqualitycollisiondetection="False" copyentityangle="False" />
```

- `health`：定义与该角色健康相关的许多属性，例如最大生命值、压碎深度和生命恢复。对于可玩角色，它还用于确定治疗 UI 的外观。注意布偶文件中每个肢体定义的 ´healthindex´ 指向这里列出的肢体（生命）定义。
  - 示例：

```xml
<health vitality="80" doesbleed="True" crushdepth="-Infinity" usehealthwindow="False" bleedingreduction="0.2" burnreduction="0" constanthealthregeneration="0" healthregenerationwheneating="10">
  <Limb name="Torso">
    <VitalityMultiplier type="damage,burn" multiplier="1.0" />
  </Limb>
  <Limb name="Head">
    <VitalityMultiplier type="damage,burn" multiplier="1.5" />
  </Limb>
  <Limb name="LeftLeg">
    <VitalityMultiplier type="damage,burn" multiplier="0.75" />
  </Limb>
  <Limb name="RightLeg">
    <VitalityMultiplier type="damage,burn" multiplier="0.75" />
  </Limb>
  <Limb>
    <!--Tail-->
    <VitalityMultiplier type="damage,burn" multiplier="0.75" />
  </Limb>
</health>
```

- `Inventory`：定义该角色物品栏拥有的槽位数量和类型。如果省略，该角色将完全没有物品栏。它既用于定义可玩角色的物品栏，也用于定义某些生物的掉落物。
  - 示例：

```xml
<Inventory slots="Any, Any" accessiblewhenalive="False" commonness="1">
  <Item identifier="crawlermask" />
  <Item identifier="alienblood" />
</Inventory>
<Inventory slots="Any, Any" accessiblewhenalive="False" commonness="50">
  <Item identifier="alienblood" />
</Inventory>
```

- `ai`：定义 AI 用于做决策的目标和优先级。这里的参数太多无法一一列出，但幸运的是你可以在角色编辑器中看到全部参数。注意其中一些只有与特定的 `attackpattern` 一起使用时才有效。另一些如 `threshold` 是通用参数，其含义取决于目标 `state`。请查看游戏文件中的示例。
  - 示例：

```xml
<ai combatstrength="100" sight="1" hearing="1.0" fleehealththreshold="10" aggressiveboarding="true" aggressiongreed="10" aggressionhurt="200" avoidgunfire="True">
  <target tag="decoy" state="Attack" priority="500" reactdistance="0" ignoreifnotinsamesub="True"/>
  <target tag="stronger" state="Avoid" priority="200" reactdistance="2000" />
  <target tag="husk" state="PassiveAggressive" priority="200" reactdistance="2000" attackdistance="500"/>
  <target tag="provocative" state="Attack" priority="100" reactdistance="0" ignoreifnotinsamesub="True"/>
  <target tag="weapon" state="Attack" priority="100" reactdistance="0" ignoreifnotinsamesub="True"/>
  <target tag="dead" state="Eat" priority="100" reactdistance="0" />
  <!-- ... -->
</ai>
```

- `StatusEffect`：定义在该角色处于以下受支持状态之一时要执行的动作：`Always`、`OnSpawn`、`OnActive`、`OnEating`、`OnImpact`、`InWater`、`NotInWater`、`OnDamaged`、`OnSevered`、`OnFire`、`OnDeath`。

  - 示例：

```xml
<StatusEffect type="OnActive" target="this">
  <Sound file="Content/Characters/Latcher/ABYSSM_movingLoop.ogg" loop="true" range="20000" dontmuffle="true" />
</StatusEffect>
```

更多信息请参阅 [状态效果](../Misc/StatusEffect.md)。

- `sound`：定义在角色处于给定状态时要播放的声音。如果定义了限定符标签，可以限制声音只在角色具有给定标签时播放。
- 示例：

```xml
<sound File="Content/Characters/Human/female_damage1.ogg" State="Damage" Range="500" Volume="1" Tags="Female" />
<sound File="Content/Characters/Human/female_damage2.ogg" State="Damage" Range="500" Volume="1" Tags="Female" />
<sound File="Content/Characters/Human/female_damage3.ogg" State="Damage" Range="500" Volume="1" Tags="Female" />
<sound File="Content/Characters/Human/female_damage4.ogg" State="Damage" Range="500" Volume="1" Tags="Female" />
<sound File="Content/Characters/Human/male_damage1.ogg" State="Damage" Range="500" Volume="1" Tags="Male" />
<sound File="Content/Characters/Human/male_damage2.ogg" State="Damage" Range="500" Volume="1" Tags="Male" />
<sound File="Content/Characters/Human/male_damage3.ogg" State="Damage" Range="500" Volume="1" Tags="Male" />
<sound File="Content/Characters/Human/male_damage4.ogg" State="Damage" Range="500" Volume="1" Tags="Male" />
```

- `huskappendage`：定义要附着到角色上的 husk 附肢。可以标记附肢只在角色患有某种病痛时才激活。
  - 示例：

```xml
<huskappendage affliction="huskinfection" path="Content/Characters/Humanhusk/Huskappendage.xml" /> 
<huskappendage affliction="naturalmeleeweapon" path="Content/Characters/Humanhusk/Mudraptorbeak.xml" onlyfromafflictions="true" />
<huskappendage affliction="naturalrangedweapon" path="Content/Characters/Humanhusk/Spinelingspine.xml" onlyfromafflictions="true" /> 
```

### 带限定符标签的角色 {#characters-with-specifier-tags}

这些子元素只能用于将 `HasInfo` 和 `SpecifierTags` 设为 `true` 的角色。

- `names`：定义一个用于加载角色名字的文件。该文件定义若干单词列表作为名字的组成部分，以及将它们连接起来的方式。

- `Vars`：定义某些标签所属的类别。原版游戏用它来定义性别。
  - 示例：

```xml
<Vars>
  <Var var="GENDER" tags="female,male" />
  <Var var="SOUNDKIND" tags="pd,metal,decay" />
  <Var var="NEUTRAL" tags="neutral" />
</Vars>
```


- `Heads`：定义创建角色时可以选择的所有头部。每个头部都必须有一组与之关联的唯一标签。

精灵使用的 `sourcerect` 与布偶文件中定义的头部肢体相同。对于原版人类，那就是 128x128 像素。然后 `sheetindex` 用于偏移精灵在贴图集中的位置，即 `sourcerect` 定义中的前两个分量（x 和 y）。因此你不需要为每个头部变体单独定义源矩形，只需标记它们在想象网格中的位置即可。
  - 示例：

```xml
<Heads>
  <Head tags="head1,male,pd,neutral" sheetindex="0,0"/>
  <Head tags="head2,male,pd,neutral" sheetindex="1,0"/>
  <Head tags="head3,male,pd,neutral" sheetindex="2,0"/>
  <Head tags="head4,male,pd,neutral" sheetindex="3,0"/>
  <Head tags="head1,female,pd,neutral" sheetindex="0,0"/>
  <Head tags="head2,female,pd,neutral" sheetindex="1,0"/>
  <Head tags="head3,female,pd,neutral" sheetindex="2,0"/>
  <Head tags="head4,female,pd,neutral" sheetindex="3,0"/>
</Heads>
```



- `MenuCategory`：定义在 `Vars` 元素中指定的类别，用于在大厅中划分角色头部的选择。
- `Pronouns`：定义在 `Vars` 元素中指定的类别，用于确定角色的代词。目前只用于与叛徒任务相关的消息。
  - 示例：

```xml
<MenuCategory var="GENDER" />
<Pronouns var="GENDER" />
```

- `HeadAttachments`：定义可以为每个标签或标签组分配的发型、胡须和面部配件。使用与头部定义相同的偏移逻辑。
  - 示例：

```xml
<HeadAttachments>
    <Wearable type="Hair" tags="male">
      <sprite name="Hair 1" texture="Content/Characters/Human/Human_male_hair.png" sheetindex="0,0" />
    </Wearable>
    <Wearable type="Hair" tags="female">
      <sprite name="Hair 1" texture="Content/Characters/Human/Human_female_hair.png" sheetindex="0,0" />
    </Wearable>
    <Wearable type="Beard" tags="male">
      <sprite name="Beard 1" texture="Content/Characters/Human/Human_beards.png" sheetindex="0,0" />
    </Wearable>
    <Wearable type="FaceAttachment" commonness="0.01">
      <sprite name="FaceAttachment 1" texture="Content/Characters/Human/Human_head_accessories.png" sheetindex="0,0" />
    </Wearable>
    <Wearable type="Husk">
      <sprite name="Husk" texture="Content/Characters/Human/Human_husk.png" hidewearablesoftype="Beard" sheetindex="0,0" />
    </Wearable>
    <Wearable type="Herpes">
      <sprite name="Herpes" texture="Content/Characters/Human/Human_karma.png" sheetindex="0,0" />
    </Wearable>
  </HeadAttachments>
  ```


### 变体 {#variants}

- 角色变体默认继承基础角色的所有定义。可以在变体定义文件中重新定义参数来覆盖它们。
  - 示例：

```xml
<Charactervariant inherit="Tigerthresher" speciesname="Tigerthresher_hatchling" speciestranslationoverride="Tigerthresher" texture="Content/Characters/Variants/Tigerthresher_hatchling/Tigerthresherhatchling.png" eatingspeed="10">
  <health vitality="75" poisonvulnerability="2"/>
  <ragdoll scalemultiplier="0.5"/>
  <attack damagemultiplier="0.5" rangemultiplier="0.5" impactmultiplier="0.5"/>
  <animations folder="Content/Characters/Variants/Tigerthresher_hatchling/Animations/" />
  <ai combatstrength="120"/>
  <inventory/>
</Charactervariant>
  ```

上面的示例使用了 `Inherit` 属性，但你也可以像 [物品](../ContentTypes/Item.md) 那样使用 `VariantOf` 作为同义词。

以下子元素只能用于角色变体。它们允许对从基础物种继承来的特性应用某些修饰符。

- `Ragdoll`：允许定义 `ScaleMultiplier` 和 `ImpactTolerance`。你也可以在这里定义 `Folder` 或 `Path` 来覆盖布偶。
- `Attack`：允许定义 `DamageMultiplier`、`RangeMultiplier` 和 `ImpactMultiplier`。
