---
lang: zh
title: "Hooks"
---

# Hooks

钩子是在游戏中的特定时机被调用的回调。通过 [ISimpleHookService](ISimpleHookService.md) 的 `RegisterHook<T>()` 注册钩子，其中 `T` 是此处列出的委托类型之一。

| 名称                                                                                                      | 描述                                                                                                                                           |
| --------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| [`PluginOnPreUpdateDelegate`](#pluginonpreupdatedelegate)                                                 | 在游戏主循环中、游戏逻辑更新之前调用。                                                                                                         |
| [`PluginOnPostUpdateDelegate`](#pluginonpostupdatedelegate)                                               | 在游戏主循环中、游戏逻辑更新之后调用。                                                                                                         |
| [`PluginRoundStartedDelegate`](#pluginroundstarteddelegate)                                               | 在一回合完成加载并开始后调用。                                                                                                                 |
| [`PluginRoundEndedDelegate`](#pluginroundendeddelegate)                                                   | 在一回合结束时调用。                                                                                                                           |
| [`PluginCampaignLoadDelegate`](#plugincampaignloaddelegate)                                               | 在开始或加载新战役时调用。                                                                                                                     |
| [`PluginCampaignSaveDelegate`](#plugincampaignsavedelegate)                                               | 在保存战役时调用。                                                                                                                             |
| [`PluginCampaignEndDelegate`](#plugincampaignenddelegate)                                                 | 在到达战役终点时、战役地图和元数据为下一轮循环重置之前调用。在多人游戏中服务器端和客户端都会调用。                                             |
| [`PluginGameModeUpdateDelegate`](#plugingamemodeupdatedelegate)                                           | 在游戏模式更新时调用。仅在游戏模式正在运行且未暂停时调用。                                                                                     |
| [`PluginShouldDisableJovianRadiation`](#pluginshoulddisablejovianradiation)                               |                                                                                                                                                |
| [`PluginGameModeAddToGUIUpdateListDelegate`](#plugingamemodeaddtoguiupdatelistdelegate)                   | 在将游戏模式特定的 GUI 元素添加到更新列表时调用。可用于向列表中添加自定义 GUI 元素。                                                           |
| [`PluginCampaignMapGenerationFinishedDelegate`](#plugincampaignmapgenerationfinisheddelegate)             |                                                                                                                                                |
| [`PluginLocationSaveDelegate`](#pluginlocationsavedelegate)                                               |                                                                                                                                                |
| [`PluginLocationLoadDelegate`](#pluginlocationloaddelegate)                                               |                                                                                                                                                |
| [`PluginCampaignOnLeaveOutpostDelegate`](#plugincampaignonleaveoutpostdelegate)                           | 在战役中玩家离开前哨站时调用。在没有实际前哨站 "submarine" 的前哨站关卡中不会调用。                                                            |
| [`PluginCampaignOnEnterOutpostDelegate`](#plugincampaignonenteroutpostdelegate)                           | 在战役中玩家进入前哨站时调用。在没有实际前哨站 "submarine" 的前哨站关卡中不会调用。                                                            |
| [`PluginCampaignOnOutpostNPCsChangedDelegate`](#plugincampaignonoutpostnpcschangeddelegate)               | 在一回合中前哨站 NPC 发生变化（出现新 NPC 或另一个 NPC 消失）时调用。                                                                          |
| [`PluginMultiplayerRoundStartedDelegate`](#pluginmultiplayerroundstarteddelegate)                         | 在多人游戏回合已开始并完全初始化后调用。                                                                                                       |
| [`PluginOnProgressWorldDelegate`](#pluginonprogressworlddelegate)                                         | 在战役世界推进时调用。影响每日特价、商店刷新和辐射等内容。                                                                                     |
| [`PluginOnLocationTypeChangedDelegate`](#pluginonlocationtypechangeddelegate)                             | 在某个地点改变其类型时调用。                                                                                                                   |
| [`PluginCampaignMoneySpentAtLocationDelegate`](#plugincampaignmoneyspentatlocationdelegate)               | 当玩家在当前地点因任何目的（商人、潜艇及升级、诊所、HR）花钱时调用，事件除外。                                                                 |
| [`PluginCampaignItemBuyPriceMultiplier`](#plugincampaignitembuypricemultiplier)                           | 在计算某地点物品购买价格时调用，可用于为价格添加自定义乘数。                                                                                   |
| [`PluginCampaignItemSellPriceMultiplier`](#plugincampaignitemsellpricemultiplier)                         | 在计算某地点物品出售价格时调用，可用于为价格添加自定义乘数。                                                                                   |
| [`PluginCampaignItemModifyAvailability`](#plugincampaignitemmodifyavailability)                           | 在确定某地点的物品可用性时调用，可用于修改物品可用性。                                                                                         |
| [`PluginLoadStoreDelegate`](#pluginloadstoredelegate)                                                     | 在从存档加载商店时调用。可用于加载具有自定义行为的商店，参见 `CustomStoreType`。返回 null 则让商店正常加载。                                   |
| [`PluginOnItemReplacedDelegate`](#pluginonitemreplaceddelegate)                                           | 当物品被新物品替换时调用。                                                                                                                     |
| [`PluginCanSwapItemDelegate`](#plugincanswapitemdelegate)                                                 | 在检查是否可以切换到某个潜艇物品时调用。返回 false 以禁止切换。对于已经购买的切换，或切换回物品当前预制体的情况不会调用。                      |
| [`PluginOnCharacterCreated`](#pluginoncharactercreated)                                                   | 在角色的构造函数运行后调用。                                                                                                                   |
| [`PluginModifyRequiredNPCConversationFlags`](#pluginmodifyrequirednpcconversationflags)                   | 可用于修改给定情况下强制性的对话标记。例如用于在进入前哨站时强制启用 EnterOutpost NPC 对话。                                                   |
| [`PluginModifyCharacterSpecificNPCConversationFlags`](#pluginmodifycharacterspecificnpcconversationflags) | 可用于修改分配给特定 NPC 的对话标记，以支持特定情况下的自定义对话。                                                                            |
| [`PluginSelectHighestSubmarineTierAvailable`](#pluginselecthighestsubmarinetieravailable)                 | 覆盖某个地点类型可用的最大潜艇等级。返回 1 到 3 之间的值以设置最高可用等级，或返回 -1 以使用默认等级选择逻辑。                                 |
| [`PluginHumanCPRSuccessDelegate`](#pluginhumancprsuccessdelegate)                                         | 当人类成功对另一个角色实施心肺复苏时调用。                                                                                                     |
| [`PluginHumanCPRFailedDelegate`](#pluginhumancprfaileddelegate)                                           | 当人类对另一个角色实施心肺复苏失败时调用。                                                                                                     |
| [`PluginCrewChangedDelegate`](#plugincrewchangeddelegate)                                                 | 在客户端侧将角色加入船员或从船员中移除时调用。此调用发生在船员变更网络事件处理之后。                                                           |
| [`PluginHandleEscapeKeyDelegate`](#pluginhandleescapekeydelegate)                                         | 在按下 ESC 键时、默认 ESC 处理逻辑之前调用。返回 true 以阻止默认 ESC 处理逻辑运行。                                                            |
| [`PluginGameModeDrawDelegate`](#plugingamemodedrawdelegate)                                               | 在 `Draw` 中绘制游戏模式叠加层时调用。                                                                                                         |
| [`PluginCampaignMapUpdateDelegate`](#plugincampaignmapupdatedelegate)                                     | 在 `Update` 中更新战役地图时调用。                                                                                                             |
| [`PluginCampaignMapBeforeDrawDelegate`](#plugincampaignmapbeforedrawdelegate)                             | 在战役绘制方法 `Draw` 的开头、渲染地图背景之后立即调用。可用于在地点及地图上的其他内容绘制之前，在地图上绘制自定义内容。                       |
| [`PluginCampaignMapAfterDrawDelegate`](#plugincampaignmapafterdrawdelegate)                               | 在战役绘制方法 `Draw` 的末尾、地图上所有内容绘制完毕后调用。                                                                                   |
| [`PluginCampaignMapDrawLocationDelegate`](#plugincampaignmapdrawlocationdelegate)                         |                                                                                                                                                |
| [`PluginCampaignSelectTabDelegate`](#plugincampaignselecttabdelegate)                                     |                                                                                                                                                |
| [`PluginCampaignDrawUIDelegate`](#plugincampaigndrawuidelegate)                                           |                                                                                                                                                |
| [`PluginCreateLocationInfoOverlayDelegate`](#plugincreatelocationinfooverlaydelegate)                     | 在 `CreateLocationInfoOverlay` 中为战役地图上的地点创建地图工具提示时调用。                                                                    |
| [`PluginDrawSlotBackgroundDelegate`](#plugindrawslotbackgrounddelegate)                                   | 在 `DrawSlot` 中绘制物品栏槽位中物品的背景时调用。适用于为物品栏槽位中的物品绘制自定义背景。                                                   |
| [`PluginDrawSlotForegroundDelegate`](#plugindrawslotforegrounddelegate)                                   | 在 `DrawSlot` 中绘制物品栏槽位中物品的前景时调用。适用于在物品上方绘制自定义内容。                                                             |
| [`PluginItemSlotGetTooltipDelegate`](#pluginitemslotgettooltipdelegate)                                   | 在 `GetTooltip` 中为物品栏槽位中的物品创建工具提示时调用。                                                                                     |
| [`PluginMidRoundSyncReceiveStartedDelegate`](#pluginmidroundsyncreceivestarteddelegate)                   | 当客户端开始从服务器接收回合中同步数据时调用。                                                                                                 |
| [`PluginMidRoundSyncReceiveCompletedDelegate`](#pluginmidroundsyncreceivecompleteddelegate)               | 当客户端完成从服务器接收回合中同步数据时调用。                                                                                                 |
| [`PluginClientJoinedRoundDelegate`](#pluginclientjoinedrounddelegate)                                     | 在客户端加入回合（进入游戏画面，无论是在回合中还是回合开始时）并与服务器同步完成后调用。                                                       |
| [`PluginClientDisconnectedDelegate`](#pluginclientdisconnecteddelegate)                                   | 当客户端与服务器断开连接时调用。                                                                                                               |
| [`OutpostFactionCandidate`](#outpostfactioncandidate)                                                     | 前哨站阵营分配的候选者。                                                                                                                       |
| [`PluginNewOutpostFactionCandidateDelegate`](#pluginnewoutpostfactioncandidatedelegate)                   | 当某个地点成为前哨站且需要分配阵营时调用。插件可以添加候选者参与加权选择。注意，如果插件候选者胜出，它将始终同时设置主要和次要阵营，即使为空。 |

## PluginOnPreUpdateDelegate

```cs
public delegate void PluginOnPreUpdateDelegate(float deltaTime)
```

在游戏主循环中、游戏逻辑更新之前调用。

## PluginOnPostUpdateDelegate

```cs
public delegate void PluginOnPostUpdateDelegate(float deltaTime)
```

在游戏主循环中、游戏逻辑更新之后调用。

## PluginRoundStartedDelegate

```cs
public delegate void PluginRoundStartedDelegate(GameSession gameSession)
```

在一回合完成加载并开始后调用。

## PluginRoundEndedDelegate

```cs
public delegate void PluginRoundEndedDelegate(GameSession gameSession)
```

在一回合结束时调用。

## PluginCampaignLoadDelegate

```cs
public delegate void PluginCampaignLoadDelegate(
    CampaignMode mode,
    Option<XElement> loadElement,
    CampaignSettings settings)
```

在开始或加载新战役时调用。

| 参数          | 类型               | 描述                                                   |
| ------------- | ------------------ | ------------------------------------------------------ |
| `mode`        | `CampaignMode`     | 战役模式实例。                                         |
| `loadElement` | `Option<XElement>` | 从存档文件加载的 XML 元素，如果开始了新战役则为 None。 |
| `settings`    | `CampaignSettings` | 该战役的战役设置。                                     |

## PluginCampaignSaveDelegate

```cs
public delegate void PluginCampaignSaveDelegate(CampaignMode mode, XElement save)
```

在保存战役时调用。

| 参数   | 类型           | 描述                                                                            |
| ------ | -------------- | ------------------------------------------------------------------------------- |
| `mode` | `CampaignMode` | 战役模式实例。                                                                  |
| `save` | `XElement`     | 写入存档文件的 XML 元素。如果想保存自定义数据，请将其作为子元素添加到此元素中。 |

## PluginCampaignEndDelegate

```cs
public delegate void PluginCampaignEndDelegate(CampaignMode mode)
```

在到达战役终点时、战役地图和元数据为下一轮循环重置之前调用。在多人游戏中服务器端和客户端都会调用。

| 参数   | 类型           | 描述           |
| ------ | -------------- | -------------- |
| `mode` | `CampaignMode` | 战役模式实例。 |

## PluginGameModeUpdateDelegate

```cs
public delegate void PluginGameModeUpdateDelegate(GameMode mode, float deltaTime)
```

在游戏模式更新时调用。仅在游戏模式正在运行且未暂停时调用。

| 参数        | 类型       | 描述           |
| ----------- | ---------- | -------------- |
| `mode`      | `GameMode` | 战役模式实例。 |
| `deltaTime` | `float`    |                |

## PluginShouldDisableJovianRadiation

```cs
public delegate bool PluginShouldDisableJovianRadiation(out RichString disabledTooltip)
```

## PluginGameModeAddToGUIUpdateListDelegate

```cs
public delegate void PluginGameModeAddToGUIUpdateListDelegate(GameMode mode)
```

在将游戏模式特定的 GUI 元素添加到更新列表时调用。可用于向列表中添加自定义 GUI 元素。

| 参数   | 类型       | 描述           |
| ------ | ---------- | -------------- |
| `mode` | `GameMode` | 战役模式实例。 |

## PluginCampaignMapGenerationFinishedDelegate

```cs
public delegate void PluginCampaignMapGenerationFinishedDelegate(
    CampaignMode campaign,
    Map map,
    List<Location> locations)
```

## PluginLocationSaveDelegate

```cs
public delegate void PluginLocationSaveDelegate(Location location, Map map, XElement locationElement)
```

## PluginLocationLoadDelegate

```cs
public delegate void PluginLocationLoadDelegate(
    Location location,
    CampaignMode campaign,
    XElement locationElement)
```

## PluginCampaignOnLeaveOutpostDelegate

```cs
public delegate void PluginCampaignOnLeaveOutpostDelegate(CampaignMode mode)
```

在战役中玩家离开前哨站时调用。在没有实际前哨站 "submarine" 的前哨站关卡中不会调用。

| 参数   | 类型           | 描述           |
| ------ | -------------- | -------------- |
| `mode` | `CampaignMode` | 战役模式实例。 |

## PluginCampaignOnEnterOutpostDelegate

```cs
public delegate void PluginCampaignOnEnterOutpostDelegate(
    CampaignMode mode,
    Location location,
    Submarine outpost)
```

在战役中玩家进入前哨站时调用。在没有实际前哨站 "submarine" 的前哨站关卡中不会调用。

| 参数       | 类型           | 描述                   |
| ---------- | -------------- | ---------------------- |
| `mode`     | `CampaignMode` | 战役模式实例。         |
| `location` | `Location`     | 玩家正在进入的地点。   |
| `outpost`  | `Submarine`    | 玩家正在进入的前哨站。 |

## PluginCampaignOnOutpostNPCsChangedDelegate

```cs
public delegate void PluginCampaignOnOutpostNPCsChangedDelegate(
    CampaignMode mode,
    Location location,
    Submarine outpost)
```

在一回合中前哨站 NPC 发生变化（出现新 NPC 或另一个 NPC 消失）时调用。

| 参数       | 类型           | 描述                   |
| ---------- | -------------- | ---------------------- |
| `mode`     | `CampaignMode` | 战役模式实例。         |
| `location` | `Location`     | 玩家正在进入的地点。   |
| `outpost`  | `Submarine`    | 玩家正在进入的前哨站。 |

## PluginMultiplayerRoundStartedDelegate

```cs
public delegate void PluginMultiplayerRoundStartedDelegate(GameSession gameSession)
```

在多人游戏回合已开始并完全初始化后调用。

## PluginOnProgressWorldDelegate

```cs
public delegate void PluginOnProgressWorldDelegate(Map map, CampaignMode campaign)
```

在战役世界推进时调用。影响每日特价、商店刷新和辐射等内容。

| 参数       | 类型           | 描述           |
| ---------- | -------------- | -------------- |
| `map`      | `Map`          | 战役地图实例。 |
| `campaign` | `CampaignMode` | 战役模式实例。 |

## PluginOnLocationTypeChangedDelegate

```cs
public delegate void PluginOnLocationTypeChangedDelegate(Location location, LocationType oldType)
```

在某个地点改变其类型时调用。

| 参数       | 类型           | 描述                 |
| ---------- | -------------- | -------------------- |
| `location` | `Location`     | 类型发生改变的地点。 |
| `oldType`  | `LocationType` | 该地点的旧类型。     |

## PluginCampaignMoneySpentAtLocationDelegate

```cs
public delegate void PluginCampaignMoneySpentAtLocationDelegate(int price, Location? location)
```

当玩家在当前地点因任何目的（商人、潜艇及升级、诊所、HR）花钱时调用，事件除外。

## PluginCampaignItemBuyPriceMultiplier

```cs
public delegate float PluginCampaignItemBuyPriceMultiplier(
    Location.StoreInfo storeInfo,
    ItemPrefab itemPrefab,
    PriceInfo? priceInfo = null)
```

在计算某地点物品购买价格时调用，可用于为价格添加自定义乘数。

## PluginCampaignItemSellPriceMultiplier

```cs
public delegate float PluginCampaignItemSellPriceMultiplier(
    Location.StoreInfo storeInfo,
    ItemPrefab itemPrefab,
    PriceInfo? priceInfo = null)
```

在计算某地点物品出售价格时调用，可用于为价格添加自定义乘数。

## PluginCampaignItemModifyAvailability

```cs
public delegate int PluginCampaignItemModifyAvailability(
    Location location,
    ItemPrefab itemPrefab,
    PriceInfo priceInfo,
    int currentQuantity)
```

在确定某地点的物品可用性时调用，可用于修改物品可用性。

## PluginLoadStoreDelegate

```cs
public delegate Location.StoreInfo? PluginLoadStoreDelegate(Location location, XElement savedStoreElement)
```

在从存档加载商店时调用。可用于加载具有自定义行为的商店，参见 `CustomStoreType`。返回 null 则让商店正常加载。

## PluginOnItemReplacedDelegate

```cs
public delegate void PluginOnItemReplacedDelegate(Item oldItem, Item newItem)
```

当物品被新物品替换时调用。

**备注**

避免执行任何会修改旧物品的操作，因为它已被移除，可能会引发错误。

| 参数      | 类型   | 描述                 |
| --------- | ------ | -------------------- |
| `oldItem` | `Item` | 被替换并移除的物品。 |
| `newItem` | `Item` | 新创建的物品。       |

## PluginCanSwapItemDelegate

```cs
public delegate bool PluginCanSwapItemDelegate(Item item, ItemPrefab replacement, Location? location)
```

在检查是否可以切换到某个潜艇物品时调用。返回 false 以禁止切换。对于已经购买的切换，或切换回物品当前预制体的情况不会调用。

| 参数          | 类型         | 描述                         |
| ------------- | ------------ | ---------------------------- |
| `item`        | `Item`       | 将被切换的物品。             |
| `replacement` | `ItemPrefab` | 切换后用于替换该物品的物品。 |
| `location`    | `Location?`  | 执行切换的地点。             |

## PluginOnCharacterCreated

```cs
public delegate void PluginOnCharacterCreated(Character character)
```

在角色的构造函数运行后调用。

| 参数        | 类型        | 描述       |
| ----------- | ----------- | ---------- |
| `character` | `Character` | 创建的角色 |

## PluginModifyRequiredNPCConversationFlags

```cs
public delegate void PluginModifyRequiredNPCConversationFlags(List<Identifier> flags)
```

可用于修改给定情况下强制性的对话标记。例如用于在进入前哨站时强制启用 EnterOutpost NPC 对话。

## PluginModifyCharacterSpecificNPCConversationFlags

```cs
public delegate void PluginModifyCharacterSpecificNPCConversationFlags(
    Character character,
    List<Identifier> flags)
```

可用于修改分配给特定 NPC 的对话标记，以支持特定情况下的自定义对话。

## PluginSelectHighestSubmarineTierAvailable

```cs
public delegate int PluginSelectHighestSubmarineTierAvailable(
    SubmarineClass subClass,
    Identifier locationType)
```

覆盖某个地点类型可用的最大潜艇等级。返回 1 到 3 之间的值以设置最高可用等级，或返回 -1 以使用默认等级选择逻辑。

## PluginHumanCPRSuccessDelegate

```cs
public delegate void PluginHumanCPRSuccessDelegate(
    HumanoidAnimController humanAnimController,
    Character target)
```

当人类成功对另一个角色实施心肺复苏时调用。

## PluginHumanCPRFailedDelegate

```cs
public delegate void PluginHumanCPRFailedDelegate(
    HumanoidAnimController humanAnimController,
    Character target)
```

当人类对另一个角色实施心肺复苏失败时调用。

## PluginCrewChangedDelegate

```cs
public delegate void PluginCrewChangedDelegate(Character character, bool isAdded)
```

*仅在客户端可用。*

在客户端侧将角色加入船员或从船员中移除时调用。此调用发生在船员变更网络事件处理之后。

| 参数        | 类型        | 描述                                                |
| ----------- | ----------- | --------------------------------------------------- |
| `character` | `Character` | 被添加或移除的角色。                                |
| `isAdded`   | `bool`      | 如果角色被加入船员则为 true，如果被移除则为 false。 |

## PluginHandleEscapeKeyDelegate

```cs
public delegate bool PluginHandleEscapeKeyDelegate()
```

*仅在客户端可用。*

在按下 ESC 键时、默认 ESC 处理逻辑之前调用。返回 true 以阻止默认 ESC 处理逻辑运行。

## PluginGameModeDrawDelegate

```cs
public delegate void PluginGameModeDrawDelegate(GameMode mode, SpriteBatch spriteBatch)
```

*仅在客户端可用。*

在 `Draw` 中绘制游戏模式叠加层时调用。

| 参数          | 类型          | 描述                                  |
| ------------- | ------------- | ------------------------------------- |
| `mode`        | `GameMode`    | 游戏模式实例。                        |
| `spriteBatch` | `SpriteBatch` | 可用于绘制自定义内容的 sprite batch。 |

## PluginCampaignMapUpdateDelegate

```cs
public delegate void PluginCampaignMapUpdateDelegate(CampaignMode mode, Map map, float deltaTime)
```

*仅在客户端可用。*

在 `Update` 中更新战役地图时调用。

**备注**

这与 [`PluginGameModeUpdateDelegate`](Hooks.md#plugingamemodeupdatedelegate) 不同，因为它仅在地图可见时调用，并且在单人游戏中打开地图时游戏会暂停。

| 参数        | 类型           | 描述           |
| ----------- | -------------- | -------------- |
| `mode`      | `CampaignMode` | 战役模式实例。 |
| `map`       | `Map`          | 战役地图实例。 |
| `deltaTime` | `float`        |                |

## PluginCampaignMapBeforeDrawDelegate

```cs
public delegate void PluginCampaignMapBeforeDrawDelegate(
    CampaignMode campaign,
    Map map,
    SpriteBatch spriteBatch,
    GUICustomComponent mapContainer,
    float zoom,
    MapGenerationParams generationParams)
```

*仅在客户端可用。*

在战役绘制方法 `Draw` 的开头、渲染地图背景之后立即调用。可用于在地点及地图上的其他内容绘制之前，在地图上绘制自定义内容。

## PluginCampaignMapAfterDrawDelegate

```cs
public delegate void PluginCampaignMapAfterDrawDelegate(
    CampaignMode campaign,
    Map map,
    SpriteBatch spriteBatch,
    GUICustomComponent mapContainer,
    float zoom,
    MapGenerationParams generationParams)
```

*仅在客户端可用。*

在战役绘制方法 `Draw` 的末尾、地图上所有内容绘制完毕后调用。

## PluginCampaignMapDrawLocationDelegate

```cs
public delegate void PluginCampaignMapDrawLocationDelegate(
    Location location,
    CampaignMode campaign,
    Map map,
    GUICustomComponent mapContainer,
    SpriteBatch spriteBatch,
    Vector2 mapIconPosition,
    float zoom,
    MapGenerationParams generationParams)
```

*仅在客户端可用。*

## PluginCampaignSelectTabDelegate

```cs
public delegate void PluginCampaignSelectTabDelegate(
    CampaignUI campaignUI,
    CampaignMode.InteractionType selectedTab)
```

*仅在客户端可用。*

## PluginCampaignDrawUIDelegate

```cs
public delegate void PluginCampaignDrawUIDelegate(CampaignMode campaign, CampaignUI campaignUI)
```

*仅在客户端可用。*

## PluginCreateLocationInfoOverlayDelegate

```cs
public delegate void PluginCreateLocationInfoOverlayDelegate(Location location, GUIComponent parent)
```

*仅在客户端可用。*

在 `CreateLocationInfoOverlay` 中为战役地图上的地点创建地图工具提示时调用。

| 参数       | 类型           | 描述                                                                                          |
| ---------- | -------------- | --------------------------------------------------------------------------------------------- |
| `location` | `Location`     | 工具提示所对应的地点。                                                                        |
| `parent`   | `GUIComponent` | 创建工具提示所在的 GUI 组件。如果想向工具提示添加自定义内容，请将其作为子元素添加到此组件中。 |

## PluginDrawSlotBackgroundDelegate

```cs
public delegate void PluginDrawSlotBackgroundDelegate(
    SpriteBatch spriteBatch,
    Inventory inventory,
    VisualSlot slot,
    Item item,
    int slotIndex,
    bool drawItem,
    InvSlotType type)
```

*仅在客户端可用。*

在 `DrawSlot` 中绘制物品栏槽位中物品的背景时调用。适用于为物品栏槽位中的物品绘制自定义背景。

| 参数          | 类型          | 描述                                  |
| ------------- | ------------- | ------------------------------------- |
| `spriteBatch` | `SpriteBatch` | 可用于绘制自定义内容的 sprite batch。 |
| `inventory`   | `Inventory`   | 物品所在的物品栏。                    |
| `slot`        | `VisualSlot`  | 物品所在的槽位。                      |
| `item`        | `Item`        | 槽位中的物品。                        |
| `slotIndex`   | `int`         | 槽位的索引。                          |
| `drawItem`    | `bool`        | 是否应绘制该物品。                    |
| `type`        | `InvSlotType` | 物品栏槽位的类型。                    |

## PluginDrawSlotForegroundDelegate

```cs
public delegate void PluginDrawSlotForegroundDelegate(
    SpriteBatch spriteBatch,
    Inventory inventory,
    VisualSlot slot,
    Item item,
    int slotIndex,
    bool drawItem,
    InvSlotType type)
```

*仅在客户端可用。*

在 `DrawSlot` 中绘制物品栏槽位中物品的前景时调用。适用于在物品上方绘制自定义内容。

| 参数          | 类型          | 描述                                  |
| ------------- | ------------- | ------------------------------------- |
| `spriteBatch` | `SpriteBatch` | 可用于绘制自定义内容的 sprite batch。 |
| `inventory`   | `Inventory`   | 物品所在的物品栏。                    |
| `slot`        | `VisualSlot`  | 物品所在的槽位。                      |
| `item`        | `Item`        | 槽位中的物品。                        |
| `slotIndex`   | `int`         | 槽位的索引。                          |
| `drawItem`    | `bool`        | 是否应绘制该物品。                    |
| `type`        | `InvSlotType` | 物品栏槽位的类型。                    |

## PluginItemSlotGetTooltipDelegate

```cs
public delegate void PluginItemSlotGetTooltipDelegate(
    ref LocalizedString existingTooltip,
    Item item,
    IEnumerable<Item> itemsInSlot,
    Character character)
```

*仅在客户端可用。*

在 `GetTooltip` 中为物品栏槽位中的物品创建工具提示时调用。

| 参数              | 类型                | 描述                         |
| ----------------- | ------------------- | ---------------------------- |
| `existingTooltip` | `LocalizedString`   | 原版游戏创建的现有工具提示。 |
| `item`            | `Item`              | 工具提示所对应的物品。       |
| `itemsInSlot`     | `IEnumerable<Item>` | 槽位中的物品。               |
| `character`       | `Character`         | 当前控制的角色。             |

## PluginMidRoundSyncReceiveStartedDelegate

```cs
public delegate void PluginMidRoundSyncReceiveStartedDelegate()
```

*仅在客户端可用。*

当客户端开始从服务器接收回合中同步数据时调用。

## PluginMidRoundSyncReceiveCompletedDelegate

```cs
public delegate void PluginMidRoundSyncReceiveCompletedDelegate()
```

*仅在客户端可用。*

当客户端完成从服务器接收回合中同步数据时调用。

## PluginClientJoinedRoundDelegate

```cs
public delegate void PluginClientJoinedRoundDelegate(Client client)
```

*仅在服务端可用。*

在客户端加入回合（进入游戏画面，无论是在回合中还是回合开始时）并与服务器同步完成后调用。

## PluginClientDisconnectedDelegate

```cs
public delegate void PluginClientDisconnectedDelegate(Client client)
```

*仅在服务端可用。*

当客户端与服务器断开连接时调用。

## OutpostFactionCandidate

```cs
public readonly record struct OutpostFactionCandidate(
    Faction? PrimaryFaction,
    Faction? SecondaryFaction,
    float Weight = 1f,
    bool OverrideCompletely = false)
```

前哨站阵营分配的候选者。

## PluginNewOutpostFactionCandidateDelegate

```cs
public delegate void PluginNewOutpostFactionCandidateDelegate(
    Location location,
    CampaignMode campaign,
    ICollection<OutpostFactionCandidate> candidates)
```

当某个地点成为前哨站且需要分配阵营时调用。插件可以添加候选者参与加权选择。注意，如果插件候选者胜出，它将始终同时设置主要和次要阵营，即使为空。

| 参数         | 类型                                   | 描述                                                           |
| ------------ | -------------------------------------- | -------------------------------------------------------------- |
| `location`   | `Location`                             | 正在成为前哨站的地点。                                         |
| `campaign`   | `CampaignMode`                         | 战役模式实例。                                                 |
| `candidates` | `ICollection<OutpostFactionCandidate>` | 用于添加候选者的集合。使用 null 阵营以显式指定不分配任何阵营。 |
