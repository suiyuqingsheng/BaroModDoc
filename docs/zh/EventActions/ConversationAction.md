---
lang: zh
title: "ConversationAction"
---

# ConversationAction

触发一个带有文本并支持不同分支选项的“对话弹窗”。

## 属性 {#attributes}

| 属性                         | 类型        | 默认值  | 描述                                                                                                                                                                                                                                                                      |
| ---------------------------- | ----------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Text                         | string      | ""      | 提示中显示的文本。可以是文本本身，也可以是指向文本文件中某一行的标签。                                                                                                                                                                                                    |
| ForceSay                     | bool        | false   | 若启用，说话者将在聊天中发送 Text；如果 ForceSayText 不为空，则改为发送它。注意：需要定义有效的 SpeakerTag。                                                                                                                                                              |
| ForceSayInRadio              | bool        | false   | 若启用，说话者在聊天中发送的消息将改为通过无线电聊天发送。                                                                                                                                                                                                                |
| ForceSayText                 | string      | ""      | 说话者在聊天中发送的消息；若为空，则改用 Text。                                                                                                                                                                                                                           |
| ForceSayRemoveQuotes         | bool        | true    | 聊天消息是否应去除所有引号字符？                                                                                                                                                                                                                                          |
| ForceSayEvenIfCantSpeak      | bool        | false   | 若启用，即使角色通常无法说话，也会说出该台词。                                                                                                                                                                                                                            |
| ForceSayRemoveSquareBrackets | bool        | true    | 聊天消息是否应去除方括号之间的所有文本（包括方括号本身）？                                                                                                                                                                                                                |
| ForceSayOnlyShowToOthers     | bool        | true    | 聊天消息是否只发送给其他玩家（在单人游戏中这意味着强制说话被禁用；在多人游戏中，除与 NPC 交互的玩家之外的所有人都能看到这些消息）                                                                                                                                         |
| SpeakerTag                   | Identifier  | ""      | 说话角色的标签。会在角色上方显示一个对话气泡图标，表示你可以与其交谈，并在对话触发时使角色停在原地。此外，若说话者在对话中途死亡或失去行动能力，对话也可以被打断。                                                                                                        |
| TargetTag                    | Identifier  | ""      | 对话显示给的目标玩家的标签。若为空，则对话显示给所有人。若定义了 SpeakerTag，则对话始终只显示给与说话者交互的玩家；若此时 TargetTag 为空，该玩家同时也是用于检查中断（死亡、失去行动能力、距离等）的对象。                                                                |
| WaitForInteraction           | bool        | true    | 是否需要有人与说话者交互才能触发对话？                                                                                                                                                                                                                                    |
| InvokerTag                   | Identifier  | ""      | 分配给触发对话者的标签。                                                                                                                                                                                                                                                  |
| FadeToBlack                  | bool        | false   | 对话进行时屏幕是否应淡入黑屏？                                                                                                                                                                                                                                            |
| EndEventIfInterrupted        | bool        | true    | 如果对话被中断（例如说话者在对话中途死亡或失去意识），事件是否应结束。默认为 true。                                                                                                                                                                                       |
| InterruptedGotoLabel         | string      | "_end"  | 如果 EndEventIfInterrupted 为 true，则事件被中断时该动作跳转到的标签。默认跳转到事件的末尾。                                                                                                                                                                              |
| EventSprite                  | string      | ""      | 要在对话提示框角落显示的事件精灵图的标识符。                                                                                                                                                                                                                              |
| DialogType                   | DialogTypes | Regular | 对话提示框的类型。                                                                                                                                                                                                                                                        |
| ContinueConversation         | bool        | false   | 此对话是否在此 ConversationAction 之后继续？如果你有多个连续的 ConversationAction，中间可能穿插着一些其他动作，你可以启用此项以防止对话提示框在各动作之间关闭。如果 ConversationAction 相互嵌套则无需启用：嵌套的动作始终被视为同一对话的一部分，并显示在同一个提示框中。 |
| ContinueAutomatically        | bool        | false   | 若启用，事件不会停下来等待对话被关闭。                                                                                                                                                                                                                                    |
| IgnoreInterruptDistance      | bool        | false   | 如果定义了 SpeakerTag，当说话者与目标距离过远时，默认会中断对话。此项可用于禁用该行为，使对话提示框无论距离多远都保持打开。                                                                                                                                               |
| Priority                     | int         | 1       | 此对话的优先级。如果说话者被分配到一个尚未打开的较低优先级对话，此对话可以接管（相同或更高优先级的对话、或已经打开的对话将保持当前对话）。默认为 1，而前哨站服务对话被显式设置为 0，因此默认情况下其他事件会优先于它们。                                                  |
| DisableCloseButton           | bool        | false   | 仅适用于没有任何选项的对话，在没有选项时禁用关闭按钮，以防止玩家关闭对话。                                                                                                                                                                                                |
| OnlyInterruptInDialogue      | bool        | true    | 是否只有在对话开始后才认为对话被中断（忽略说话者在对话开始前死亡的情况）。                                                                                                                                                                                                |



