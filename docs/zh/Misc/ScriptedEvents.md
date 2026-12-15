---
lang: zh
---

脚本化事件是一个灵活的系统，可以让各种事情在前哨站中或任务期间发生。在原版 Barotrauma 中，脚本化事件用于前哨站事件、叛徒事件、阵营事件链、教程，以及为某些任务（例如越狱任务）"增添趣味"。

脚本化事件有一个可视化的节点式编辑器，可以通过控制台命令 "eventeditor" 访问。事件也可以完全在 XML 中编辑。

## Examples

让我们直接看一个示例事件，了解它是如何工作的：

```xml
<ScriptedEvent identifier="firefighting" commonness="100">
  <TagAction criteria="player" tag="player" />
  <TagAction criteria="itemidentifier:opdeco_trashcan" tag="potentialtrashcan" submarinetype="outpost" />
  <TriggerAction target1tag="potentialtrashcan" target2tag="player" applytotarget1="selectedtrashcan" applytotarget2="triggerer_player" radius="100" />
  <ConversationAction targettag="triggerer_player" text="You notice a thin trail of smoke rising from a trash can." eventsprite="trashcan">
    <Option text="Investigate.">
      <ConversationAction targettag="triggerer_player" text="There is a lit cigarette in the trash. It seems dangerously close to igniting a larger flame.">
        <Option text="Put it out.">
          <ConversationAction targettag="triggerer_player" text="You get some minor burns when you fish the cigarette out and stomp out the fledgling fire, but nothing major." />
          <AfflictionAction targettag="triggerer_player" affliction="burn" strength="5" limbtype="rightarm" />
        </Option>
        <Option text="See what happens." endconversation="true">
          <WaitAction time="30" />
          <FireAction size="10" targettag="selectedtrashcan" />
        </Option>
      </ConversationAction>
    </Option>
    <Option text="Not my problem." endconversation="true">
      <WaitAction time="30" />
      <FireAction size="10" targettag="selectedtrashcan" />
    </Option>
  </ConversationAction>
</ScriptedEvent>
```

此事件中的第一个动作是 [TagAction](../EventActions/TagAction.html)。*打标签* 是事件系统的关键部分：它用于告诉事件应该以哪些实体为目标：在本例中，是一个玩家角色和一个前哨站的垃圾桶。标签可以应用于多个或单个实体：在本例中，事件会标记所有玩家角色和所有垃圾桶。这里还值得注意的是，标签是事件局部的；其他事件无法引用我们标记为 "potentialtrashcan" 的垃圾桶，除非它们自己进行标记。

打标签之后，我们看到了一个 [TriggerAction](../EventActions/TriggerAction.html)。此动作检查我们标记为 "potentialtrashcan" 的任何垃圾桶是否在标记为 "player" 的目标 100 像素范围内。这里需要注意我们如何为目标应用新标签："selectedtrashcan" 和 "triggerer_player"。这样我们就能引用靠近垃圾桶的具体玩家，以及那个特定的垃圾桶。标签 "player" 和 "potentialtrashcan" 仍然指代所有玩家和垃圾桶，如果我们在事件后面继续使用它们，就会导致对话提示显示给所有玩家，并且每个垃圾桶都会起火。

然后我们来到一个 [ConversationAction](../EventActions/ConversationAction.html)。到目前为止，事件按从上到下的顺序执行动作，但在这里我们通过让玩家选择如何处理他们遇到的冒烟垃圾桶，为事件引入了分支。ConversationAction 内有两个 Option 元素："Investigate." 和 "Not my problem."。

我们先看后一个选项（"Not my problem."）：其下有一个 [WaitAction](../EventActions/WaitAction.html)，它只是让事件等待 30 秒再继续下一个动作。最后，在这 30 秒过去后，一个 [FireAction](../EventActions/FireAction.html) 会在垃圾桶的位置生火。

第一个选项（"Investigate."）稍微复杂一些：这里我们有另一个 ConversationAction，为事件引入另一个分支。玩家可以选择 "Put it out"，这会使用 [AfflictionAction](../EventActions/AfflictionAction.html) 给他们施加轻微烧伤病痛。第二个分支与 "Not my problem." 相同：事件等待 30 秒，然后生火。

下面是另一个示例，展示了控制事件流程的另一种方式：

```xml
<ScriptedEvent identifier="missionevent_optionalkillmonster">
  <Label name="start" />
  <ConversationAction text="Hello. I have a mission for you, are you interested?" speakertag="outpostmanager" dialogtype="Small">
  <Option text="Yes.">
     <MissionAction missiontag="custommission" />
  </Option>  
  <Option text="No.">
     <GoTo name="start" />
  </Option>
  </ConversationAction>
</ScriptedEvent>
```

这里我们在事件开头使用 *Label*。它用于标记事件中的某个点，并在事件后面由 [GoTo](../EventActions/GoTo.html) 动作使用，让事件返回到开头——这意味着如果玩家拒绝任务，他们或其他玩家之后可以回到前哨站管理员处，再次被询问是否对该任务感兴趣。GoTo 动作可以成为实现循环以及让多个分支最终汇合到事件同一点等功能的强大工具，但我们建议谨慎使用：如果大量使用 GoTo，事件的流程很容易变得非常难以理解。

## Triggering events

制作好脚本化事件后，你需要让它在游戏的某个时刻触发。有几种方法可以做到：

### Event sets

游戏可以从预先配置的事件集中选择一轮游戏期间发生的事件。原版游戏中绝大多数脚本化事件以及怪物生成等事件就是这样配置的。

下面是一个简单事件集的示例。这个事件集会从四个事件中随机选择 2 个，集合中靠前的事件具有更高的常见度值，意味着它们比靠后的事件更有可能被选中。这些事件只能出现在前哨站关卡中的研究前哨站和军事前哨站，且难度超过 15%。

```xml
<EventSet identifier="outpostevents.custom" leveltype="outpost" locationtype="research,military" minleveldifficulty="15" maxleveldifficulty="100" allowatstart="true" chooserandom="true" eventcount="2">
    <ScriptedEvent identifier="customevent1" commonness="100" />
    <ScriptedEvent identifier="customevent2" commonness="75" />
    <ScriptedEvent identifier="customevent3" commonness="50" />
    <ScriptedEvent identifier="customevent4" commonness="25" />
</EventSet>
```

你也可以嵌套事件集。在这个示例中，从第一个子事件集中选择一个事件（a 或 b），从第二个子事件集中选择另一个（1、2 或 3）。

```xml
<EventSet identifier="outpostevents.custom" leveltype="outpost" locationtype="research,military" minleveldifficulty="15" maxleveldifficulty="100" allowatstart="true">
    <EventSet chooserandom="true">
        <ScriptedEvent identifier="customevent_a" commonness="100" />
        <ScriptedEvent identifier="customevent_b" commonness="75" />
    </EventSet>
    <EventSet chooserandom="true"">
        <ScriptedEvent identifier="customevent_1" commonness="100" />
        <ScriptedEvent identifier="customevent_2" commonness="75" />
        <ScriptedEvent identifier="super_rare_customevent_3" commonness="1" />
    </EventSet>
</EventSet>
```

那么，事件集应该放在哪里？原版脚本化事件配置在一个名为 OutpostEvents.xml 的文件中，其中包含一个庞大的多层级事件集，配置了所有不同类型前哨站的事件。覆盖和修改整个原版事件集，并使其与原版游戏保持同步会很麻烦（更不用说还要与其他模组保持兼容）。这就是叠加事件集的用武之地。

叠加事件集只是在现有事件之上添加更多事件，这通常是模组应该配置事件的方式（除非你准备好覆盖原版游戏中的所有事件）。

让事件集变为叠加的，只需将属性 "additive" 设为 true。下面的事件集会在其他事件之上创建其中一个自定义事件：

```xml
<EventSet identifier="outpostevents.custom" additive="true" leveltype="outpost" chooserandom="true" eventcount="1">
    <ScriptedEvent identifier="customevent1" commonness="100" />
    <ScriptedEvent identifier="customevent2" commonness="75" />
</EventSet>
```

### Status effects

事件也可以由任何状态效果触发，例如使用某个物品、生成或杀死某个怪物，或者玩家触碰关卡对象上的触发器时。更多详情请参阅 [状态效果文档](StatusEffect.md)。


### Missions

任务也可以在任务开始或达到某个状态时触发事件。脚本化事件是为任务增添额外风味和功能的好方法：例如原版的 "jailbreak" 任务就使用事件让前哨站安保人员对玩家的行为做出反应。

下面的内容放在任务配置中时，会在任务开始 10 秒后触发事件 "somecustommissionevent"（任务的初始状态为 0）。

```xml
<TriggerEvent state="0" delay="10" eventidentifier="somecustommissionevent" campaignonly="true"/>
```

## Event editor

Barotrauma 还内置了一个用于创建和编辑脚本化事件的编辑器。你可以使用控制台命令 "editevents" 访问该编辑器。

### Event actions

以下是所有可用事件动作的完整列表：

- [AddScoreAction](../EventActions/AddScoreAction.md)
- [AfflictionAction](../EventActions/AfflictionAction.md)
- [CheckAfflictionAction](../EventActions/CheckAfflictionAction.md)
- [CheckConditionalAction](../EventActions/CheckConditionalAction.md)
- [CheckConnectionAction](../EventActions/CheckConnectionAction.md)
- [CheckDataAction](../EventActions/CheckDataAction.md)
- [CheckReputationAction](../EventActions/CheckReputationAction.md)
- [CheckDifficultyAction](../EventActions/CheckDifficultyAction.md)
- [CheckFireAction](../EventActions/CheckFireAction.md)
- [CheckItemAction](../EventActions/CheckItemAction.md)
- [CheckLocationAction](../EventActions/CheckLocationAction.md)
- [CheckMissionAction](../EventActions/CheckMissionAction.md)
- [CheckMoneyAction](../EventActions/CheckMoneyAction.md)
- [CheckObjectiveAction](../EventActions/CheckObjectiveAction.md)
- [CheckOrderAction](../EventActions/CheckOrderAction.md)
- [CheckPurchasedItemsAction](../EventActions/CheckPurchasedItemsAction.md)
- [CheckSelectedAction](../EventActions/CheckSelectedAction.md)
- [CheckTalentAction](../EventActions/CheckTalentAction.md)
- [CheckTraitorEventStateAction](../EventActions/CheckTraitorEventStateAction.md)
- [CheckTraitorVoteAction](../EventActions/CheckTraitorVoteAction.md)
- [CheckVisibilityAction](../EventActions/CheckVisibilityAction.md)
- [CountTargetsAction](../EventActions/CountTargetsAction.md)
- [RNGAction](../EventActions/RNGAction.md)
- [SkillCheckAction](../EventActions/SkillCheckAction.md)
- [CancelEventAction](../EventActions/CancelEventAction.md)
- [ClearTagAction](../EventActions/ClearTagAction.md)
- [CombatAction](../EventActions/CombatAction.md)
- [ConversationAction](../EventActions/ConversationAction.md)
- [DamageBeaconStationAction](../EventActions/DamageBeaconStationAction.md)
- [EventLogAction](../EventActions/EventLogAction.md)
- [EventObjectiveAction](../EventActions/EventObjectiveAction.md)
- [FireAction](../EventActions/FireAction.md)
- [ForceSayAction](../EventActions/ForceSayAction.md)
- [GiveExpAction](../EventActions/GiveExpAction.md)
- [GiveSkillExpAction](../EventActions/GiveSkillExpAction.md)
- [GodModeAction](../EventActions/GodModeAction.md)
- [GoTo](../EventActions/GoTo.md)
- [HighlightAction](../EventActions/HighlightAction.md)
- [InventoryHighlightAction](../EventActions/InventoryHighlightAction.md)
- [Label](../EventActions/Label.md)
- [LayerAction](../EventActions/LayerAction.md)
- [MessageBoxAction](../EventActions/MessageBoxAction.md)
- [MissionAction](../EventActions/MissionAction.md)
- [MissionStateAction](../EventActions/MissionStateAction.md)
- [ModifyLocationAction](../EventActions/ModifyLocationAction.md)
- [MoneyAction](../EventActions/MoneyAction.md)
- [NPCChangeTeamAction](../EventActions/NPCChangeTeamAction.md)
- [NPCFollowAction](../EventActions/NPCFollowAction.md)
- [NPCOperateItemAction](../EventActions/NPCOperateItemAction.md)
- [NPCWaitAction](../EventActions/NPCWaitAction.md)
- [OnRoundEndAction](../EventActions/OnRoundEndAction.md)
- [RemoveItemAction](../EventActions/RemoveItemAction.md)
- [ReputationAction](../EventActions/ReputationAction.md)
- [SetEventStateAction](../EventActions/SetEventStateAction.md)
- [SetPriceMultiplierAction](../EventActions/SetPriceMultiplierAction.md)
- [SpawnAction](../EventActions/SpawnAction.md)
- [StatusEffectAction](../EventActions/StatusEffectAction.md)
- [TagAction](../EventActions/TagAction.md)
- [TeleportAction](../EventActions/TeleportAction.md)
- [TriggerAction](../EventActions/TriggerAction.md)
- [TriggerEventAction](../EventActions/TriggerEventAction.md)
- [TutorialCompleteAction](../EventActions/TutorialCompleteAction.md)
- [TutorialIconAction](../EventActions/TutorialIconAction.md)
- [UIHighlightAction](../EventActions/UIHighlightAction.md)
- [UnhideSubmarineEncounterAction](../EventActions/UnhideSubmarineEncounterAction.md)
- [UnlockPathAction](../EventActions/UnlockPathAction.md)
- [WaitAction](../EventActions/WaitAction.md)
- [WaitForItemFabricatedAction](../EventActions/WaitForItemFabricatedAction.md)
- [WaitForItemUsedAction](../EventActions/WaitForItemUsedAction.md)

