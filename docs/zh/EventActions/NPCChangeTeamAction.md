---
lang: zh
title: "NPCChangeTeamAction"
---

# NPCChangeTeamAction

更改 NPC 的队伍。最常见的用途是将角色添加到船员中，或通过将 NPC 的队伍更改为敌对队伍来使其对船员敌对。

## 属性 {#attributes}

| 属性           | 类型              | 默认值 | 描述                                                                                                                                        |
| -------------- | ----------------- | ------ | ------------------------------------------------------------------------------------------------------------------------------------------- |
| NPCTag         | Identifier        | ""     | 要更改其队伍的 NPC 的标签。                                                                                                                 |
| TeamID         | CharacterTeamType | None   | 要将 NPC 移动到的队伍。None = 未指定，Team1 = 玩家船员，Team2 = 与 Team1 对立的队伍（= 对玩家船员敌对），FriendlyNPC = 对所有其他队伍友好。 |
| AddToCrew      | bool              | false  | 是否应将 NPC 添加到玩家船员中？                                                                                                             |
| RemoveFromCrew | bool              | false  | 是否应将 NPC 从玩家船员中移除？                                                                                                             |



