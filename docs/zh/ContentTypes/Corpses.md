---
lang: zh
title: "Corpses"
---

# Corpses
<sup>相关文件： [[Shared:CorpsesFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/CorpsesFile.cs) [[Shared:CorpsePrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/CorpsePrefab.cs) [[Shared:HumanPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Characters/HumanPrefab.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 是



## 属性 {#attributes}

| 属性                          | 类型                         | 默认值           | 描述                                                                                                                                                                                                                                        |
| ----------------------------- | ---------------------------- | ---------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| SpawnPosition                 | Level.PositionType           | Wreck            |                                                                                                                                                                                                                                             |
| MinMoney                      | int                          | 0                |                                                                                                                                                                                                                                             |
| MaxMoney                      | int                          | 0                |                                                                                                                                                                                                                                             |
| Job                           | Identifier                   | "any"            |                                                                                                                                                                                                                                             |
| Commonness                    | float                        | 1                |                                                                                                                                                                                                                                             |
| HealthMultiplier              | float                        | 1                |                                                                                                                                                                                                                                             |
| HealthMultiplierInMultiplayer | float                        | 1                |                                                                                                                                                                                                                                             |
| AimSpeed                      | float                        | 1                |                                                                                                                                                                                                                                             |
| AimAccuracy                   | float                        | 1                |                                                                                                                                                                                                                                             |
| SkillMultiplier               | float                        | 1                |                                                                                                                                                                                                                                             |
| ExperiencePoints              | int                          | 0                |                                                                                                                                                                                                                                             |
| BaseSalary                    | int                          | 0                |                                                                                                                                                                                                                                             |
| SalaryMultiplier              | float                        | 1                |                                                                                                                                                                                                                                             |
| Tags                          | string                       | ""               |                                                                                                                                                                                                                                             |
| ModuleFlags                   | string                       | ""               | NPC 偏好生成在带有哪些前哨站模块标签的模块中。                                                                                                                                                                                              |
| SpawnPointTags                | string                       | ""               | NPC 偏好生成的出生点的标签。                                                                                                                                                                                                                |
| RequireSpawnPointTag          | bool                         | false            | 如果启用，当找不到指定的出生点标签时，NPC 将不会生成。                                                                                                                                                                                      |
| CampaignInteractionType       | CampaignMode.InteractionType | None             |                                                                                                                                                                                                                                             |
| Behavior                      | AIObjectiveIdle.BehaviorType | Passive          |                                                                                                                                                                                                                                             |
| Hearing                       | float                        | 1                | 影响角色能听到带有 ProvocativeToHumanAI 标签的 AI 目标所产生声音的距离。用作目标声音范围的乘数，例如值为 0.5 意味着声音范围为 1000 的目标需要处于 500 单位以内，该角色才能听到。仅影响 "fight intruders" 目标，该目标会让角色前去检查噪音。 |
| ReportRange                   | float                        | PositiveInfinity |                                                                                                                                                                                                                                             |
| FindWeaponsRange              | float                        | PositiveInfinity |                                                                                                                                                                                                                                             |
| Faction                       | Identifier                   | ""               |                                                                                                                                                                                                                                             |
| Group                         | Identifier                   | ""               |                                                                                                                                                                                                                                             |
| AllowDraggingIndefinitely     | bool                         | false            |                                                                                                                                                                                                                                             |



