---
lang: zh
title: "ModifyLocationAction"
---

# ModifyLocationAction

以某种方式修改当前地点（例如调整阵营、名称类型）。

## 属性 {#attributes}

| 属性                  | 类型       | 默认值  | 描述                                                                                     |
| --------------------- | ---------- | ------- | ---------------------------------------------------------------------------------------- |
| TargetLocation        | Target     | Default |                                                                                          |
| Faction               | Identifier | ""      | 要设置为地点主要阵营的阵营标识符（可选）。                                               |
| SecondaryFaction      | Identifier | ""      | 要设置为地点次要阵营的阵营标识符（可选）。                                               |
| ResetKilledCharacters | bool       | false   | 重置该地点先前被击杀角色的列表，这意味着可以将人口设置为特定值而不会因最近的死亡而减少。 |
| 类型                  | Identifier | ""      | 要设置为地点新类型的地点类型标识符（可选）                                               |
| TargetLocationType    | Identifier | ""      | 应更改其特定类型的地点标识符，仅当 TargetLocation 设置为 LocationType 时相关。           |
| 名称                  | Identifier | ""      | 要给地点设置的新名称（可选）。可以是名称本身，也可以是指向文本文件中某一行的标签。       |
| ClearMissions         | bool       | false   | 如果为 true，则从该地点清除所有当前可用的任务。                                          |



