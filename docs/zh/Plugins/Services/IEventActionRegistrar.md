---
lang: zh
title: "IEventActionRegistrar"
---

# IEventActionRegistrar

```cs
public interface IEventActionRegistrar : IPluginService
```

提供用于注册可在 `ScriptedEvent` 中加载的自定义事件动作的方法。

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IEventActionRegistrar EventActionRegistrar = PluginServiceProvider.GetService<IEventActionRegistrar>();
```

## 成员 {#members}

| Member                                                  | 描述                                                      |
| ------------------------------------------------------- | --------------------------------------------------------- |
| [`RegisterEventAction<T>()`](#registereventaction)      | 注册一个自定义事件动作，使 `ScriptedEvent` 能够识别它。   |
| [`RegisterEventActions()`](#registereventactions)       | 注册多个自定义事件动作，使 `ScriptedEvent` 能够识别它们。 |
| [`RegisterAllEventActions()`](#registeralleventactions) | 注册调用插件中所有继承 `EventAction` 的类型。             |

## 方法 {#methods}

### RegisterEventAction

```cs
void RegisterEventAction<T>() where T : EventAction
```

注册一个自定义事件动作，使 `ScriptedEvent` 能够识别它。

| 类型参数 | 描述                          |
| -------- | ----------------------------- |
| `T`      | 要注册的 `EventAction` 实现。 |

**示例**

MyEventAction.cs：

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

注册多个自定义事件动作，使 `ScriptedEvent` 能够识别它们。

| 参数    | 类型     | 描述                          |
| ------- | -------- | ----------------------------- |
| `types` | `Type[]` | 要注册的 `EventAction` 类型。 |

| 异常                | 条件                               |
| ------------------- | ---------------------------------- |
| `ArgumentException` | 如果某个类型未继承 `EventAction`。 |

**示例**

MyEventAction.cs：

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

注册调用插件中所有继承 `EventAction` 的类型。

**备注**

该方法会查找调用程序集中所有继承 `EventAction` 的类型，并使用 [`RegisterEventActions`](#registereventactions) 注册它们。

**示例**

插件初始化：

```csharp
EventActionRegistrar.RegisterAllEventActions();
```
