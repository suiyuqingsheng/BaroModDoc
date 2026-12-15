---
lang: zh
title: "AddScoreAction"
---

# AddScoreAction

修改 PvP 模式中某个队伍的胜利分数。

## 属性 {#attributes}

| 属性      | 类型              | 默认值 | 描述                                                  |
| --------- | ----------------- | ------ | ----------------------------------------------------- |
| TargetTag | Identifier        | ""     | 目标（角色）的标签，分数将给予其所在的队伍。          |
| Team      | CharacterTeamType | None   | 要增加到哪个队伍的分数？如果设置了 TargetTag 则忽略。 |
| Amount    | int               | 1      | 分数要增加多少？也可以为负数。                        |



