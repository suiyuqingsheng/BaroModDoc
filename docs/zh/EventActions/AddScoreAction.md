---
lang: zh
title: "AddScoreAction"
---

# AddScoreAction

Modifies the win score of a team in the PvP mode.

## 属性 {#attributes}

| 属性      | 类型              | 默认值 | 描述                                                                 |
| --------- | ----------------- | ------ | -------------------------------------------------------------------- |
| TargetTag | Identifier        | ""     | Tag of a target (character) whose team the score should be given to. |
| Team      | CharacterTeamType | None   | Which team's score to add to? Ignored if TargetTag is set.           |
| Amount    | int               | 1      | How much to add to the score? Can also be negative.                  |



