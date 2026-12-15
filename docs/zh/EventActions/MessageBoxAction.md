---
lang: zh
title: "MessageBoxAction"
---

# MessageBoxAction

显示一个消息框，或修改现有的消息框。

## 属性 {#attributes}

| 属性                    | 类型       | 默认值   | 描述                                                                                                            |
| ----------------------- | ---------- | -------- | --------------------------------------------------------------------------------------------------------------- |
| 类型                    | ActionType | Create   | 你想对消息框执行什么操作（Create、ConnectObjective、Close、Clear）？                                            |
| Identifier              | Identifier | ""       | 可选的教程“segment”标识符，可供其他事件动作引用。                                                               |
| Tag                     | string     | ""       | 赋予消息框的任意标签。仅当你打算稍后使用另一个 MessageBoxAction 关闭或清除该消息框时才需要。                    |
| Header                  | Identifier | ""       | 显示在消息框标题中的文本。可以是原样文本，也可以是指向文本文件中某一行的标签。                                  |
| Text                    | Identifier | ""       | 显示在消息框正文中的文本。可以是原样文本，也可以是指向文本文件中某一行的标签。                                  |
| IconStyle               | string     | ""       | 显示在消息框角落的图标样式（可选）。该样式必须在 UIStyle 文件中定义。                                           |
| Style                   | BoxStyle   | Tutorial | Tutorial = 从屏幕顶部滑入的消息框，Default = 屏幕中央带有一个“确定”按钮的消息框（图标和关闭按钮设置会被忽略）。 |
| HideCloseButton         | bool       | false    | 是否隐藏用于关闭消息框的按钮？如果隐藏，你必须使用另一个 MessageBoxAction 手动关闭该消息框。                    |
| TargetTag               | Identifier | ""       | 要向其显示消息框的角色的标签。                                                                                  |
| CloseOnInput            | string     | ""       | 在收到某些输入（例如 Select、Use、CrewOrders）时，消息框会自动关闭。                                            |
| CloseOnSelectTag        | Identifier | ""       | 当用户选择带有此标签的物品时，消息框会自动关闭。                                                                |
| CloseOnPickUpTag        | Identifier | ""       | 当用户拾取带有此标签的物品时，消息框会自动关闭。                                                                |
| CloseOnEquipTag         | Identifier | ""       | 当用户装备带有此标签的物品时，消息框会自动关闭。                                                                |
| CloseOnExitRoomName     | Identifier | ""       | 当用户离开具有此名称的房间时，消息框会自动关闭。                                                                |
| CloseOnInRoomName       | Identifier | ""       | 当用户处于具有此名称的房间中时，消息框会自动关闭。                                                              |
| ObjectiveTag            | Identifier | ""       | 可选的标签，用于获取屏幕上显示的目标的文本。                                                                    |
| ObjectiveCanBeCompleted | bool       | true     |                                                                                                                 |
| ParentObjectiveId       | Identifier | ""       |                                                                                                                 |



