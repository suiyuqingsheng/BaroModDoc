---
lang: zh
title: "CheckLocationAction"
---

# CheckLocationAction

检查船员对特定派系的声望是否满足某些条件（例如等于、大于或小于某个值）。

## 属性 {#attributes}

| 属性                    | 类型       | 默认值  | 描述                                                     |
| ----------------------- | ---------- | ------- | -------------------------------------------------------- |
| TargetLocation          | Target     | Default |                                                          |
| RequiredFaction         | Identifier | ""      | 若设置，当前地点的派系需要与此值匹配。                   |
| RequiredLocationType    | Identifier | ""      | 若设置，地点的类型需要与此值匹配。                       |
| MinPopulationPercentage | float      | -1.0    | 若设置，当前地点的人口需要高于此值，检查才会成功。       |
| MaxPopulationPercentage | float      | 1       | 若设置，当前地点的人口需要低于或等于此值，检查才会成功。 |



