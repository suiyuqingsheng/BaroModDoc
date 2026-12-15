---
lang: zh
title: "SpawnAction"
---

# SpawnAction

生成一个实体（例如物品、NPC、怪物）。

## 属性 {#attributes}

| 属性                    | 类型              | 默认值      | 描述                                                                                                                                                   |
| ----------------------- | ----------------- | ----------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| SpeciesName             | Identifier        | ""          | 要生成的角色物种名称。                                                                                                                                 |
| NPCSetIdentifier        | Identifier        | ""          | 供选择的 NPC 集合的标识符。                                                                                                                            |
| NPCIdentifier           | Identifier        | ""          | NPC 的标识符。                                                                                                                                         |
| LootingIsStealing       | bool              | true        | 拿走该 NPC 的物品是否应被视为偷窃？                                                                                                                    |
| DisableCreatureSaving   | bool              | false       | 如果这是生物，是否应为此角色禁用战役文件中的生物保存功能？                                                                                             |
| ItemIdentifier          | Identifier        | ""          | 要生成的物品的标识符。                                                                                                                                 |
| ItemTag                 | Identifier        | ""          | 要生成的物品的标签。                                                                                                                                   |
| TargetTag               | Identifier        | ""          | 生成的实体将被赋予此标签。该标签可供事件的其他动作引用该实体。                                                                                         |
| TargetInventory         | Identifier        | ""          | 拥有物品栏的实体的标签，物品将被生成到该物品栏中。                                                                                                     |
| SpawnLocation           | SpawnLocationType | Any         | 实体应在何处生成？可以使用其他出生点选项进一步限制。                                                                                                   |
| SpawnPointType          | SpawnType         | Human       | 生成实体时的出生点类型。如果设置了 SpawnPointTag，则忽略此项。                                                                                         |
| SpawnPointTag           | Identifier        | ""          | 生成实体所在的出生点的标签。                                                                                                                           |
| TeamID                  | CharacterTeamType | FriendlyNPC | 要生成的 NPC 的队伍。仅在生成角色时有效。                                                                                                              |
| IgnoreOwnSubmarine      | bool              | true        | 生成的生物是否应忽略其生成所在的潜艇以及所有与其相连的潜艇？                                                                                           |
| IgnoreOutpost           | bool              | false       | 生成的生物是否应忽略前哨站潜艇以及与其相连的所有潜艇？                                                                                                 |
| IgnoreSubmarineTeam     | CharacterTeamType | None        | 使生物忽略具有指定队伍的所有潜艇。                                                                                                                     |
| MinDistanceFromOutpost  | float             | 0           | 允许生物生成处与前哨站之间的最小距离。                                                                                                                 |
| RequireSpawnPointTag    | bool              | false       | 即使找不到标签匹配的出生点，是否仍应生成实体？                                                                                                         |
| AllowDuplicates         | bool              | true        | 如果为 false，当已生成具有相同标识符的角色时，不会再生成另一个角色。                                                                                   |
| Amount                  | int               | 1           | 要生成的实体数量。                                                                                                                                     |
| SpawnIfInventoryFull    | bool              | true        | 即使目标物品栏已满，是否仍应生成该物品（仅将其生成在目标所在位置）？仅在将物品生成到物品栏中时有效。                                                   |
| Offset                  | float             | 100         | 添加到生成位置的随机偏移量。                                                                                                                           |
| PosOffset               | Vector2           | "default"   | 要添加到生成位置的位置偏移量。                                                                                                                         |
| AllowedSlots            | InvSlotType       | None        | 指定在物品栏内生成物品时，物品允许放入的槽位。                                                                                                         |
| TargetModuleTags        | string            | ""          | 实体偏好生成在带有哪些标签的前哨站模块中。                                                                                                             |
| IgnoreByAI              | bool              | false       | AI 是否应忽略此物品。这可以防止前哨站 NPC 清理或以其他方式使用原本要留给玩家的关键物品。                                                               |
| AllowInPlayerView       | bool              | true        | 如果禁用，该动作会在有可用位置时选择一个远离玩家视野的生成位置。                                                                                       |
| ContinueIfFailedToSpawn | bool              | false       | 即使实体因某种原因生成失败，事件是否仍应继续？                                                                                                         |
| ForceFriendlyWithGroup  | Identifier        | ""          | 强制生成的角色对指定群组保持友好。注意：正常的队伍友好逻辑仍然适用。                                                                                   |
| MultiplayerOnly         | bool              | false       | 如果为 true，则仅在多人游戏中生成，该动作在单人游戏中不起作用。例如，可用于在多人游戏的某些事件中生成更多敌人。                                        |
| MinPlayerCount          | int               | 0           | 仅当服务器中至少有这么多玩家时才会生成。选择旁观/AFK 的玩家不计入。在单人游戏中，玩家数量假定为 1，任何大于 1 的值都意味着该动作在单人游戏中不起作用。 |



