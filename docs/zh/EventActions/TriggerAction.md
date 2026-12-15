---
lang: zh
title: "TriggerAction"
---

# TriggerAction

等待玩家触发该动作后再继续。触发可以指进入特定的触发区域，或与特定实体进行交互。

## 属性 {#attributes}

| 属性                         | 类型        | 默认值 | 描述                                                                    |
| ---------------------------- | ----------- | ------ | ----------------------------------------------------------------------- |
| Target1Tag                   | Identifier  | ""     | 将用于触发检查的第一个实体的标签。                                      |
| Target2Tag                   | Identifier  | ""     | 将用于触发检查的第二个实体的标签。                                      |
| TargetModuleType             | Identifier  | ""     | 如果设置，第一个目标必须位于此类型的前哨站模块内。                      |
| ApplyToTarget1               | Identifier  | ""     | 触发检查成功时应用于第一个实体的标签。                                  |
| ApplyToTarget2               | Identifier  | ""     | 触发检查成功时应用于第二个实体的标签。                                  |
| 类型                         | TriggerType | Inside | 决定目标必须位于半径内还是半径外。                                      |
| Radius                       | float       | 0      | 激活触发器的范围。                                                      |
| DisableInCombat              | bool        | true   | 如果为 true，被某些敌人作为目标的角色无法触发该动作。                   |
| DisableIfTargetIncapacitated | bool        | true   | 如果为 true，死亡或昏迷的角色无法触发该动作。                           |
| WaitForInteraction           | bool        | false  | 如果为 true，一个目标必须与另一个目标交互才能触发该动作。               |
| AllowMultipleTargets         | bool        | false  | 如果为 true，与任何匹配的目标（不仅是第一个目标）交互都可以触发该动作。 |
| CheckAllTargets              | bool        | false  | 如果为 true 且使用多个目标，则所有目标都必须位于半径内/半径外。         |
| SelectOnTrigger              | bool        | false  | 如果为 true，与目标交互会使角色选中它。                                 |



