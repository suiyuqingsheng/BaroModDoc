---
lang: zh
title: "ItemContainer"
---

# ItemContainer


## 属性 {#attributes}

| 属性                                            | 类型    | 默认值    | 描述                                                                                                                                                                                                                                       |
| ----------------------------------------------- | ------- | --------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Capacity                                        | int     | 5         | 此物品内部可容纳多少物品。                                                                                                                                                                                                                 |
| MaxStackSize                                    | int     | 64        | 单个槽位中可堆叠多少物品。不会增加物品本身的最大堆叠数量，例如，一堆子弹的最大堆叠数量可能是 8，但特定武器中的子弹数量可能被限制为 6。                                                                                                     |
| HideItems                                       | bool    | true      | 是否隐藏此物品内部容纳的物品。若设为 false，应使用 ItemPos 和 ItemInterval 属性来确定这些物品的渲染位置。                                                                                                                                  |
| ItemPos                                         | Vector2 | "0.0,0.0" | 容纳物品的绘制位置（以像素为单位，相对于精灵左上角的偏移量）。                                                                                                                                                                             |
| ItemInterval                                    | Vector2 | "0.0,0.0" | 容纳物品彼此之间的间隔（以像素为单位）。                                                                                                                                                                                                   |
| ItemsPerRow                                     | int     | 100       | 每行放置多少个物品后另起一行。                                                                                                                                                                                                             |
| ItemsUseInventoryPlacement                      | bool    | false     | 是否根据物品在物品栏中的位置来绘制物品？                                                                                                                                                                                                   |
| DrawInventory                                   | bool    | true      | 选中此物品时，是否显示其物品栏。注意，这不会阻止将物品拖放到该物品上。                                                                                                                                                                     |
| AllowDragAndDrop                                | bool    | true      | 允许通过拖放物品将其存入此物品栏。                                                                                                                                                                                                         |
| AllowSwappingContainedItems                     | bool    | true      | 是否可以通过将另一个物品拖放到此容器上来替换其中已有的物品？若为 false，则需要先取出容器内的物品。                                                                                                                                         |
| ShowSortButton                                  | bool    | true      | 是否在容器的 UI 面板中显示用于按字母顺序排序物品的按钮？                                                                                                                                                                                   |
| ShowMergeButton                                 | bool    | true      | 是否在容器的 UI 面板中显示用于将物品合并成堆的按钮？                                                                                                                                                                                       |
| ShowContainerType                               | bool    | false     | 是否在容器 UI 面板的标签下方显示容器类型（基于物品的容器标签）？若容器容量为 8 或更大，默认为 true，否则为 false。                                                                                                                         |
| QuickUseMovesItemsInside                        | bool    | true      | 当此物品已装备，且你对另一个可装备物品执行“快速使用”（双击 / 装备按钮）时，游戏是否应尝试将该物品移入此物品内？                                                                                                                            |
| AutoInteractWithContained                       | bool    | false     | 若设为 true，与此物品交互时会使角色与其中容纳的物品交互，若这些物品可被拾取则自动拾取。                                                                                                                                                    |
| AutoInteractWithContainedTags                   | string  | ""        | 与此容器交互时，会自动与具有这些标签之一的容纳物品交互。仅当 AutoInteractWithContained 设为 true 时有效。                                                                                                                                  |
| AllowAccess                                     | bool    | true      | 容器是否在一般情况下可访问。                                                                                                                                                                                                               |
| AccessOnlyWhenBroken                            | bool    | false     | 容器是否仅在损坏时可访问。不适用于编辑器。                                                                                                                                                                                                 |
| AllowAccessWhenDropped                          | bool    | true      | 容器在掉落时是否可访问。                                                                                                                                                                                                                   |
| SlotsPerRow                                     | int     | 5         | 物品栏每行有多少个物品栏槽位。                                                                                                                                                                                                             |
| ContainableRestrictions                         | string  | ""        | 定义机器人应放入此容器内的物品（按标识符或标签）。若为空，则不应用任何限制。                                                                                                                                                               |
| AutoFill                                        | bool    | true      | 此容器是否应自动填充物品？                                                                                                                                                                                                                 |
| ItemRotation                                    | float   | 0         | 容纳精灵的绘制旋转角度（以度为单位）。                                                                                                                                                                                                     |
| SpawnWithId                                     | string  | ""        | 指定容器生成时携带的一个物品（或多个以逗号分隔的物品）。                                                                                                                                                                                   |
| SpawnWithIdWhenBroken                           | bool    | false     | 若此物品损坏，是否仍生成通过 SpawnWithId 配置的物品。                                                                                                                                                                                      |
| SpawnWithIdOnce                                 | bool    | false     | 通过 SpawnWithId 配置的物品是否仅生成一次（即物品首次生成时，若你将其取出并保存再重新加载，该物品不会再次出现）。                                                                                                                          |
| AutoInject                                      | bool    | false     | 是否将物品注射进使用者体内。                                                                                                                                                                                                               |
| AutoInjectThreshold                             | float   | 0.5       | 使用者必须达到的生命值阈值，以激活自动注射。                                                                                                                                                                                               |
| RemoveContainedItemsOnDeconstruct               | bool    | false     |                                                                                                                                                                                                                                            |
| ContainedSpriteDepth                            | float   | -1.0      | 容纳精灵的绘制深度。若未设置，则使用物品精灵的原始深度。                                                                                                                                                                                   |
| UILabel                                         | string  | -         | 显示在物品物品栏上方的可选文本。                                                                                                                                                                                                           |
| ContainedStateIndicatorStyle                    | string  | -         |                                                                                                                                                                                                                                            |
| ContainedStateIndicatorSlot                     | int     | -1        | 可用于使容纳状态指示器显示特定槽位中物品的状况，即使容器容量大于 1。                                                                                                                                                                       |
| ShowContainedStateIndicator                     | bool    | true      | 是否在此物品的物品栏槽位上显示指示器以显示容纳物品的状态。若此物品只能容纳一个物品，指示器将显示容纳物品的状况，否则将指示物品的装满程度。                                                                                                 |
| ShowConditionInContainedStateIndicator          | bool    | false     | 若启用，则此物品的状况会显示在通常用于显示容纳物品状态的指示器中。对于弹药箱和弹匣等按需生成投射物、并使用状况来决定总共可生成多少投射物的物品可能有用。                                                                                   |
| ShowTotalStackCapacityInContainedStateIndicator | bool    | false     | 若为 true，容纳状态指示器根据可堆叠在其中的物品总量而非占用的物品栏槽位数量来计算物品的装满程度。注意，只统计主容器或子容器中的物品，具体取决于找到第一个可容纳物品匹配项的容器。用于确定此值的物品可通过 ContainedStateIndicatorSlot 定义 |
| KeepOpenWhenEquipped                            | bool    | false     | 当物品被角色装备时，是否保持此物品的物品栏打开。                                                                                                                                                                                           |
| MovableFrame                                    | bool    | false     | 玩家是否可以在屏幕上移动此物品的物品栏。                                                                                                                                                                                                   |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="alienitemcontainermedium" category="Alien" subcategory="containers" tags="aliencontainer" linkable="true" pickdistance="150" scale="0.5">
  <ItemContainer capacity="8" canbeselected="true" hideitems="true" msg="ItemMsgInteractSelect" slotsperrow="4">
    <GuiFrame relativesize="0.2,0.22" anchor="Center" style="ItemUI" />
    <Containable items="smallitem,mediumitem,alienartifact" />
  </ItemContainer>
  [...]
</Item>
```

