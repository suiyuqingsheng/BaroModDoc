---
lang: zh
title: "IEventActionRegistrar"
---

# IEventActionRegistrar

```cs
public interface IEventActionRegistrar : IPluginService
```

Provides methods for registering custom event actions to be loaded in `ScriptedEvent`.

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IEventActionRegistrar EventActionRegistrar = PluginServiceProvider.GetService<IEventActionRegistrar>();
```

## 成员 {#members}

| Member                                                  | 描述                                                                         |
| ------------------------------------------------------- | ---------------------------------------------------------------------------- |
| [`RegisterEventAction<T>()`](#registereventaction)      | Registers a custom event action to be recognized by `ScriptedEvent`.         |
| [`RegisterEventActions()`](#registereventactions)       | Registers multiple custom event actions to be recognized by `ScriptedEvent`. |
| [`RegisterAllEventActions()`](#registeralleventactions) | Registers all types in the calling plugin that inherit `EventAction`.        |

## 方法 {#methods}

### RegisterEventAction

```cs
void RegisterEventAction<T>() where T : EventAction
```

Registers a custom event action to be recognized by `ScriptedEvent`.

| 类型参数 | 描述                                         |
| -------- | -------------------------------------------- |
| `T`      | Implementation of `EventAction` to register. |

**示例**

MyEventAction.cs:

```csharp
public class MyEventAction(ScriptedEvent parentEvent, ContentXElement element) : EventAction(parentEvent, element)
{
    private bool isFinished;

    public override bool IsFinished(ref string goToLabel)
        => isFinished;

    public override void Reset()
        => isFinished = false;

    public override void Update(float deltaTime)
    {
        // Do something
        isFinished = true;
    }
}
```

插件初始化：

```csharp
EventActionRegistrar.RegisterEventAction<MyEventAction>();
```

### RegisterEventActions

```cs
void RegisterEventActions(params Type[] types)
```

Registers multiple custom event actions to be recognized by `ScriptedEvent`.

| 参数    | 类型     | 描述                                |
| ------- | -------- | ----------------------------------- |
| `types` | `Type[]` | Types of `EventAction` to register. |

| 异常                | 条件                                      |
| ------------------- | ----------------------------------------- |
| `ArgumentException` | if a type does not inherit `EventAction`. |

**示例**

MyEventAction.cs:

```csharp
public class MyEventAction(ScriptedEvent parentEvent, ContentXElement element) : EventAction(parentEvent, element)
{
    private bool isFinished;

    public override bool IsFinished(ref string goToLabel)
        => isFinished;

    public override void Reset()
        => isFinished = false;

    public override void Update(float deltaTime)
    {
        // Do something
        isFinished = true;
    }
}
```

插件初始化：

```csharp
EventActionRegistrar.RegisterEventActions(typeof(MyEventAction), typeof(MyOtherEventAction));
```

### RegisterAllEventActions

```cs
void RegisterAllEventActions()
```

Registers all types in the calling plugin that inherit `EventAction`.

**备注**

The method will find all types in the calling assembly that inherit `EventAction` and register them using [`RegisterEventActions`](#registereventactions).

**示例**

插件初始化：

```csharp
EventActionRegistrar.RegisterAllEventActions();
```
