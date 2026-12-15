---
lang: zh
title: "ItemComponent"
---

# ItemComponent


## 属性 {#attributes}

| 属性                           | 类型                                    | 默认值 | 描述                                                                                                                                                                    |
| ------------------------------ | --------------------------------------- | ------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| InheritParentIsActive          | bool                                    | true   | 如果此组件是另一组件的子组件，此组件是否应继承父组件的 IsActive 状态？                                                                                                  |
| PickingTime                    | float                                   | 0      | 拾取物品所需的时间（秒）。                                                                                                                                              |
| PickingMsg                     | string                                  | ""     | 拾取此物品时在进度条上显示的内容。                                                                                                                                      |
| IsActiveConditionalComparison  | PropertyConditional.LogicalOperatorType | And    |                                                                                                                                                                         |
| CanBePicked                    | bool                                    | false  | 物品是否可以被拾取（或交互，如果拾取动作执行的是拾取物品之外的其他操作）。                                                                                              |
| DrawHudWhenEquipped            | bool                                    | false  | 装备物品时是否绘制物品的界面（如果有）。                                                                                                                                |
| LockGuiFramePosition           | bool                                    | false  |                                                                                                                                                                         |
| GuiFrameOffset                 | Point                                   | "0,0"  |                                                                                                                                                                         |
| CanBeSelected                  | bool                                    | false  | 是否可以通过与物品交互来选中它。                                                                                                                                        |
| CanBeCombined                  | bool                                    | false  | 物品是否可以与同类型的其他物品组合。                                                                                                                                    |
| RemoveOnCombined               | bool                                    | false  | 如果与其他物品组合导致此物品的耐久度降至 0，是否应移除此物品。                                                                                                          |
| CharacterUsable                | bool                                    | false  | 物品的“使用”动作是可以由角色触发，还是仅能由其他物品/状态效果触发。                                                                                                     |
| AutoActivateOnUse              | bool                                    | true   | 使用物品时是否应激活该组件（还是只能由状态效果直接作为目标来激活）。                                                                                                    |
| AllowInGameEditing             | bool                                    | true   | 组件的属性是否可以在游戏内编辑（仅当组件具有游戏内可编辑属性时适用）。                                                                                                  |
| DeleteOnUse                    | bool                                    | false  | 物品被使用时是否应被删除。                                                                                                                                              |
| Identifier                     | Identifier                              | ""     | 此特定组件实例的可选标识符。当物品包含多个同类型组件时，状态效果可用它来定位特定组件。若未设置，状态效果将回退到按组件类型名称匹配。                                    |
| Msg                            | string                                  | ""     | 物品被高亮显示时显示在其旁边的文本（通常用于提示如何与物品交互，例如“[Mouse1] 拾取”）。                                                                                 |
| CombatPriority                 | float                                   | 0      | 物品在战斗中的实用程度？AI 用它来决定应将哪个物品作为手持武器使用。为清晰起见，建议使用 0 到 100 之间的值（非强制）。请注意，所有物品预制体还有一个通用的 BotPriority。 |
| ManuallySelectedSound          | int                                     | 0      |                                                                                                                                                                         |
| IgnoreSignals                  | bool                                    | false  | 忽略此 ItemComponent 收到的所有信号。                                                                                                                                   |
| UpdateWhenBroken               | bool                                    | false  | 若为 true，则当物品耐久度降至 0 时，该组件仍保留其正常功能。                                                                                                            |
| AllowUIOverlap                 | bool                                    | false  |                                                                                                                                                                         |
| CloseByClickingOutsideGUIFrame | bool                                    | true   |                                                                                                                                                                         |
| LinkUIToComponent              | string                                  | ""     |                                                                                                                                                                         |
| HudPriority                    | int                                     | 0      |                                                                                                                                                                         |
| HudLayer                       | int                                     | 0      |                                                                                                                                                                         |




## 示例 {#example}
```xml
<Item identifier="surveillancecamera" variantof="camera" category="Electrical" Tags="smallitem,camera" focusonselected="true" offsetonselected="500" cargocontaineridentifier="metalcrate" Scale="0.5">
  <ItemComponent>
    <HUDOverlayAnimated texture="Content/UI/CameraOverlay.png" sourcerect="0,0,2048,1536" origin="0.5,0.5" alpha="1.0" animspeed="20" columns="2" rows="2" />
  </ItemComponent>
</Item>
```

