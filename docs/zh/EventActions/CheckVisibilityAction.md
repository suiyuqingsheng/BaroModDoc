---
lang: zh
title: "CheckVisibilityAction"
---

# CheckVisibilityAction

检查特定实体从另一个实体的视角来看是否可见。

## 属性 {#attributes}

| 属性              | 类型       | 默认值 | 描述                                         |
| ----------------- | ---------- | ------ | -------------------------------------------- |
| EntityTag         | Identifier | ""     | 作为可见性检查起点的实体的标签。             |
| ExcludedEntityTag | Identifier | ""     | 同时带有此标签的实体将被排除。               |
| TargetTag         | Identifier | ""     | 作为可见性检查目标的实体的标签。             |
| CheckFacing       | bool       | false  | 实体是否需要面向目标？仅当实体是角色时有效。 |
| MaxDistance       | float      | 1000   | 目标之间的最大距离。                         |
| ApplyTagToEntity  | Identifier | ""     | 检查成功时，应用于看到目标的实体的标签。     |
| ApplyTagToTarget  | Identifier | ""     | 检查成功时，应用于被看到的实体的标签。       |
| AllowSameEntity   | bool       | true   | 如果观察实体与目标为同一个，是否算作成功？   |



