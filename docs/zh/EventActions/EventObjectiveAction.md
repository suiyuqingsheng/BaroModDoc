---
lang: zh
title: "EventObjectiveAction"
---

# EventObjectiveAction

在屏幕右上角显示一个目标，或以某种方式修改现有目标。

## 属性 {#attributes}

| 属性              | 类型              | 默认值 | 描述                                                                                     |
| ----------------- | ----------------- | ------ | ---------------------------------------------------------------------------------------- |
| 类型              | SegmentActionType | Add    | 该动作是添加新目标，还是对现有目标执行某些操作？                                         |
| Identifier        | Identifier        | ""     | 分配给该目标的任意标识符。后续可用于完成/移除/使该目标失败。还用于从文本文件中获取文本。 |
| ObjectiveTag      | Identifier        | ""     | 旧版兼容支持。在信息框片段中作为目标显示的文本的标签。                                   |
| CanBeCompleted    | bool              | true   | 旧版兼容支持。如果该目标用于信息框片段，它是否可以被完成。                               |
| ParentObjectiveId | Identifier        | ""     | 父目标的标识符。如果设置，此目标将作为子目标显示在父目标之下。                           |
| AutoPlayVideo     | bool              | false  | 旧版兼容支持。由 VideoFile 定义的视频应自动播放，还是等待用户手动播放。                  |
| TextTag           | Identifier        | ""     | 旧版兼容支持。在信息框片段中显示的主文本的标签。                                         |
| VideoFile         | string            | ""     | 旧版兼容支持。在信息框片段中显示的视频文件路径。                                         |
| Width             | int               | 450    | 旧版兼容支持。信息框片段的宽度。                                                         |
| Height            | int               | 80     | 旧版兼容支持。信息框片段的高度。                                                         |
| TargetTag         | Identifier        | ""     | 要向其显示目标的角色的标签。                                                             |



