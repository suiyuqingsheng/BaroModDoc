---
lang: zh
title: "Item"
has_toc: true
---
# Item {#item}
<sup>相关文件：[[Shared:ItemFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/ItemFile.cs) [[Shared:ItemPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Items/ItemPrefab.cs)</sup>
- **核心内容包必需：** 是

此内容类型用于定义各种可交互对象，即机械装置和可以拾取的物品。

## 属性 {#attributes}
每个定义物品的 XML 元素至少必须包含以下特性：
- `identifier`：用于引用该物品，以及确定在 [覆盖](../Intro/Overrides.md) 时要移除什么。如果没有定义 `nameidentifier` 和 `name`，它还会被用于通过标签 `entityname.[identifier]` 和 `entitydescription.[identifier]` 从 [Text 内容文件](Text.md) 中获取物品的名称和描述。

还可以定义以下特性：
- `nameidentifier`：如果定义了，这是用于获取物品名称的标签。
- `fallbacknameidentifier`：如果定义了，当 `nameidentifier` 指定的标签在当前语言下没有定义时，将其用作回退。
- `descriptionidentifier`：如果定义了，这是用于获取物品描述的标签。
- `name`：如果定义了，并且前面的可选标识符均未定义，且在 Text 文件中找不到标识符，则直接使用此字符串作为玩家物品栏中显示的名称。
- `aliases`：可用于引用此物品的附加标识符列表。列表中的每一项以逗号分隔。几乎不需要用到它；在原版内容中，它用于在旧物品被移除并替换为使用不同标识符的物品时提供向后兼容。
- `tags`：可用于对物品分组的字符串列表。例如，[角色](Character.md) 用它们来选择目标，容器用它们来确定哪些物品可以放入其中，机器人用它们来判断物品是什么以及应该放在哪里。
- `category`：在商店和 [潜艇编辑器](../Editors/SubmarineEditor.md) 中操作时物品所属的类别。可以是以下一个或多个：
  - Decorative（装饰）
  - Machine（机械）
  - Medical（医疗）
  - Weapon（武器）
  - Diving（潜水）
  - Equipment（装备）
  - Fuel（燃料）
  - Electrical（电气）
  - Material（材料）
  - Alien（外星）
  - Wrecked（残骸）
  - Misc（杂项）
- `allowasextracargo`：此物品是否可以在服务器设置中作为额外货物选择。可以是 `true` 或 `false`。
- `InteractDistance` : `float`
- `InteractPriority` : `float`
- `InteractThroughWalls` : `bool`
- `HideConditionBar` : `bool`
- `HideConditionInTooltip` : `bool`
- `RequireBodyInsideTrigger` : `bool`
- `RequireCursorInsideTrigger` : `bool`
- `RequireCampaignInteract` : `bool`
- `FocusOnSelected` : `bool`
- `OffsetOnSelected` : `float`
- `Health` : `float`
- `AllowSellingWhenBroken` : `bool`
- `Indestructible` : `bool`
- `DamagedByExplosions` : `bool`
- `ExplosionDamageMultiplier` : `float`
- `DamagedByProjectiles` : `bool`
- `DamagedByMeleeWeapons` : `bool`
- `DamagedByRepairTools` : `bool`
- `DamagedByMonsters` : `bool`
- `FireProof` : `bool`
- `WaterProof` : `bool`
- `ImpactTolerance` : `float`
- `OnDamagedThreshold` : `float`
- `SonarSize` : `float`
- `UseInHealthInterface` : `bool`
- `DisableItemUsageWhenSelected` : `bool`
- `CargoContainerIdentifier` : `string`
- `UseContainedSpriteColor` : `bool`
- `UseContainedInventoryIconColor` : `bool`
- `AddedRepairSpeedMultiplier` : `float`
- `AddedPickingSpeedMultiplier` : `float`
- `CannotRepairFail` : `bool`
- `EquipConfirmationText` : `string`
- `AllowRotatingInEditor` : `bool`
- `ShowContentsInTooltip` : `bool`
- `CanFlipX` : `bool`
- `CanFlipY` : `bool`
- `IsDangerous` : `bool`
- `MaxStackSize` : `int`
- `AllowDroppingOnSwap` : `bool`
- `ResizeHorizontal` : `bool`
- `ResizeVertical` : `bool`
- `Description` : `LocalizedString`
- `AllowedUpgrades` : `string`
- `HideInMenus` : `bool`
- `Subcategory` : `string`
- `Linkable` : `bool`
- `SpriteColor` : `Color`
- `Scale` : `float`

## 子元素 {#child-elements}
每个定义物品的 XML 元素可以包含以下子元素：
- `sprite`：定义物品在游戏中绘制什么以及如何绘制。`texture` 指定贴图文件的路径。`sourcerect` 定义贴图中使用的区域，单位为像素（x, y, 宽度, 高度）。`depth` 用于确定哪些对象绘制在前面、哪些在后面。深度范围为 0 到 1，0 在最前面，1 在最后面。`origin` 定义精灵相对于物品位置的中心点。
  - 示例：

```xml
<Item identifier="alienwrench" name="Alien Wrench" variantof="wrench" scale="0.2">
  <Sprite texture="%ModDir%/alienwrench.png" sourcerect="0,0,256,112" depth="0.55" origin="0.5,0.1" scale="0.1" />
  <!-- ... -->
```

- `price`：此物品在战役商店中的定价信息。
- `preferredcontainer`：此物品应放入哪些容器？优先使用标签，但也支持标识符。用于自动放置物品、生成掉落物，以及机器人决定物品放置位置。注意每个 `preferredcontainer` 元素在生成物品时会分别处理：它们是叠加的。但是同一元素中的多个标签（或标识符）是可选的，意味着匹配这些标签的任意容器物品都会被接受，物品可以生成在其中任何一个中。[TODO：添加关于可叠加物品配置的说明，并引用初始物品]
  - 示例：

```xml
<Item name="" identifier="shotgunshell" category="Weapon" maxstacksize="12" interactthroughwalls="true" cargocontaineridentifier="metalcrate" tags="smallitem,shotgunammo" Scale="0.5" impactsoundtag="impact_metal_light">
  <PreferredContainer primary="shotgun" amount="6" spawnprobability="1"/>
  <PreferredContainer primary="autoshotgun" amount="8" spawnprobability="1"/>
  <PreferredContainer primary="shotgununique" amount="2" spawnprobability="1"/>
  <PreferredContainer primary="secarmcab" minamount="6" maxamount="12" spawnprobability="1" notcampaign="true"/>
  <PreferredContainer primary="outpostsecarmcab" minamount="1" maxamount="6" spawnprobability="0.5"/>
  <PreferredContainer secondary="wreckarmcab,wrecksecarmcab,abandonedarmcab,abandonedsecarmcab" minamount="1" maxamount="3" spawnprobability="0.2"/>
  <PreferredContainer primary="armcab" secondary="locker"/>
  <Price baseprice="40">
    <Price storeidentifier="merchantoutpost" sold="false" multiplier="1.5" />
    <Price storeidentifier="merchantcity" multiplier="1.25" minavailable="4" sold="true"/>
    <Price storeidentifier="merchantresearch" sold="false" multiplier="1.25" />
    <Price storeidentifier="merchantmilitary" multiplier="0.9" minavailable="12" />
    <Price storeidentifier="merchantmine" sold="false" multiplier="1.25" />
    <Price storeidentifier="merchantarmory" multiplier="0.9" minavailable="12" />
  </Price>
  <!-- ... -->
```

- `fabricate`：此物品的制作配方，以及适用制作台的标识符或标签列表。
- `deconstruct`：拆解此物品的结果。
  - 示例：

```xml
<Item identifier="toolbelt" category="Equipment" tags="smallitem,mobilecontainer,tool" cargocontaineridentifier="metalcrate" showcontentsintooltip="true" Scale="0.5" fireproof="true" description="" impactsoundtag="impact_soft">
  <Deconstruct time="10">
    <Item identifier="organicfiber" />
  </Deconstruct>
  <Fabricate suitablefabricators="fabricator" requiredtime="20">
    <Item identifier="organicfiber" />
  </Fabricate>
  <!-- ... -->
```

- `swappableitem`：在战役中升级潜艇时此物品可以替换成的物品列表。
  - 示例：

```xml
<Item identifier="coilgun" Tags="turret" category="Machine,Weapon" interactthroughwalls="true" Scale="0.5" interactdistance="10" spritecolor="1.0,1.0,1.0,1.0" focusonselected="true" offsetonselected="750" linkable="true" allowedlinks="coilgunequipment">
  <SwappableItem price="5000" replacementonuninstall="turrethardpoint" origin="128,215" swapidentifier="basicturret">
    <SchematicSprite texture="Content/UI/WeaponUI.png" sourcerect="256,0,256,389" />
    <SwapConnectedItem tag="periscope" swapto="periscope" />
    <SwapConnectedItem tag="turretammosource" swapto="coilgunloader" />
  </SwappableItem>
  <!-- ... -->
```

- `trigger`：定义一个矩形区域，角色必须位于其中才能与物品交互。
  - 示例：

```xml
<Item identifier="ladder" tags="ladder" resizevertical="true" scale="0.5" allowrotatingineditor="false">
  <Ladder canbeselected="true" msg="ItemMsgClimbSelect">
    <BackgroundSprite texture="Content/Items/Ladder/ladder.png" depth="0.05" sourcerect="8,8,26,240" origin="1.0,0.0"/>
  </Ladder>
  <trigger x="-40" y="20" width="90"/>
  <!-- ... -->
```

- `suitabletreatment`：告诉游戏此物品适合治疗哪些 [病痛](Afflictions.md)。用于确定在健康界面中把哪些物品列为合适的治疗手段，以及机器人判断哪些物品适合治疗角色。
  - 示例：

```xml
<Item identifier="tonicliquid" category="Medical" maxstacksize="8" cargocontaineridentifier="chemicalcrate" Tags="smallitem,chem,medical" description="" useinhealthinterface="true" scale="0.5" impactsoundtag="impact_metal_light" RequireAimToUse="True">
  <SuitableTreatment type="damage" suitability="1" />
  <SuitableTreatment type="burn" suitability="-10" />
  <SuitableTreatment identifier="opiateoverdose" suitability="-10" />
  <SuitableTreatment identifier="oxygenlow" suitability="-10" />
  <SuitableTreatment identifier="opiatewithdrawal" suitability="-10" />
  <!-- ... -->
```

### 物品组件类型 {#item-component-types}
除了前面提到的子元素之外，物品还由一个或多个“物品组件”组成，它们决定物品的功能。例如，一个物品可以有一个 "[Holdable](../ItemComponents/Holdable.md)" 组件，使其可以被拿在手中，以及一个 "[ItemContainer](../ItemComponents/ItemContainer.md)" 组件，让你可以在其中存放其他物品。

如果你熟悉 Unity，可以把物品看作 Unity 的 GameObject，把物品组件看作附加到 GameObject 上的 Component。

自 v1.15.38.0 起，游戏支持以下物品组件类型：
- [ItemComponent](../ItemComponents/ItemComponent.md)
- [AdderComponent](../ItemComponents/AdderComponent.md)
- [DivideComponent](../ItemComponents/DivideComponent.md)
- [MultiplyComponent](../ItemComponents/MultiplyComponent.md)
- [SubtractComponent](../ItemComponents/SubtractComponent.md)
- [AndComponent](../ItemComponents/AndComponent.md)
- [OrComponent](../ItemComponents/OrComponent.md)
- [XorComponent](../ItemComponents/XorComponent.md)
- [ButtonTerminal](../ItemComponents/ButtonTerminal.md)
- [CircuitBox](../ItemComponents/CircuitBox.md)
- [ColorComponent](../ItemComponents/ColorComponent.md)
- [ConnectionPanel](../ItemComponents/ConnectionPanel.md)
- [DemultiplexerComponent](../ItemComponents/DemultiplexerComponent.md)
- [MultiplexerComponent](../ItemComponents/MultiplexerComponent.md)
- [Controller](../ItemComponents/Controller.md)
- [CustomInterface](../ItemComponents/CustomInterface.md)
- [DelayComponent](../ItemComponents/DelayComponent.md)
- [DockingPort](../ItemComponents/DockingPort.md)
- [EntitySpawnerComponent](../ItemComponents/EntitySpawnerComponent.md)
- [EqualsComponent](../ItemComponents/EqualsComponent.md)
- [GreaterComponent](../ItemComponents/GreaterComponent.md)
- [ExponentiationComponent](../ItemComponents/ExponentiationComponent.md)
- [FunctionComponent](../ItemComponents/FunctionComponent.md)
- [GeneticMaterial](../ItemComponents/GeneticMaterial.md)
- [Growable](../ItemComponents/Growable.md)
- [ItemContainer](../ItemComponents/ItemContainer.md)
- [ItemLabel](../ItemComponents/ItemLabel.md)
- [Ladder](../ItemComponents/Ladder.md)
- [LevelResource](../ItemComponents/LevelResource.md)
- [LinkedControllerCharacterComponent](../ItemComponents/LinkedControllerCharacterComponent.md)
- [MemoryComponent](../ItemComponents/MemoryComponent.md)
- [ModuloComponent](../ItemComponents/ModuloComponent.md)
- [MotionSensor](../ItemComponents/MotionSensor.md)
- [NameTag](../ItemComponents/NameTag.md)
- [NotComponent](../ItemComponents/NotComponent.md)
- [OscillatorComponent](../ItemComponents/OscillatorComponent.md)
- [OutpostTerminal](../ItemComponents/OutpostTerminal.md)
- [OxygenDetector](../ItemComponents/OxygenDetector.md)
- [Pickable](../ItemComponents/Pickable.md)
- [Door](../ItemComponents/Door.md)
- [Holdable](../ItemComponents/Holdable.md)
- [MeleeWeapon](../ItemComponents/MeleeWeapon.md)
- [Throwable](../ItemComponents/Throwable.md)
- [IdCard](../ItemComponents/IdCard.md)
- [Planter](../ItemComponents/Planter.md)
- [Wearable](../ItemComponents/Wearable.md)
- [Powered](../ItemComponents/Powered.md)
- [Deconstructor](../ItemComponents/Deconstructor.md)
- [ElectricalDischarger](../ItemComponents/ElectricalDischarger.md)
- [Engine](../ItemComponents/Engine.md)
- [Fabricator](../ItemComponents/Fabricator.md)
- [LightComponent](../ItemComponents/LightComponent.md)
- [MiniMap](../ItemComponents/MiniMap.md)
- [OxygenGenerator](../ItemComponents/OxygenGenerator.md)
- [PowerContainer](../ItemComponents/PowerContainer.md)
- [PowerTransfer](../ItemComponents/PowerTransfer.md)
- [PowerDistributor](../ItemComponents/PowerDistributor.md)
- [RelayComponent](../ItemComponents/RelayComponent.md)
- [Pump](../ItemComponents/Pump.md)
- [Reactor](../ItemComponents/Reactor.md)
- [Sonar](../ItemComponents/Sonar.md)
- [SonarTransducer](../ItemComponents/SonarTransducer.md)
- [Steering](../ItemComponents/Steering.md)
- [Turret](../ItemComponents/Turret.md)
- [Projectile](../ItemComponents/Projectile.md)
- [Propulsion](../ItemComponents/Propulsion.md)
- [Quality](../ItemComponents/Quality.md)
- [RangedWeapon](../ItemComponents/RangedWeapon.md)
- [Sprayer](../ItemComponents/Sprayer.md)
- [RegExFindComponent](../ItemComponents/RegExFindComponent.md)
- [RemoteController](../ItemComponents/RemoteController.md)
- [Repairable](../ItemComponents/Repairable.md)
- [RepairTool](../ItemComponents/RepairTool.md)
- [Rope](../ItemComponents/Rope.md)
- [Scanner](../ItemComponents/Scanner.md)
- [SelectiveColliderComponent](../ItemComponents/SelectiveColliderComponent.md)
- [SignalCheckComponent](../ItemComponents/SignalCheckComponent.md)
- [SmokeDetector](../ItemComponents/SmokeDetector.md)
- [StatusHUD](../ItemComponents/StatusHUD.md)
- [ConcatComponent](../ItemComponents/ConcatComponent.md)
- [SwappableProsthetic](../ItemComponents/SwappableProsthetic.md)
- [Terminal](../ItemComponents/Terminal.md)
- [TriggerComponent](../ItemComponents/TriggerComponent.md)
- [TrigonometricFunctionComponent](../ItemComponents/TrigonometricFunctionComponent.md)
- [TurretAmmo](../ItemComponents/TurretAmmo.md)
- [Vent](../ItemComponents/Vent.md)
- [WaterDetector](../ItemComponents/WaterDetector.md)
- [WifiComponent](../ItemComponents/WifiComponent.md)
- [Wire](../ItemComponents/Wire.md)
