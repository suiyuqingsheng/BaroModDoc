---
lang: zh
title: "IGameScreen"
---

# IGameScreen

```cs
public interface IGameScreen : IPluginService
```

Provides a service to add events that trigger on resolution change.

## 成员 {#members}

| Member                                                                  | 描述                                                                      |
| ----------------------------------------------------------------------- | ------------------------------------------------------------------------- |
| [`RegisterResolutionChangeEvent()`](#registerresolutionchangeevent)     | Registers an action to be executed when the screen resolution is changed. |
| [`DeregisterResolutionChangeEvent()`](#deregisterresolutionchangeevent) | Deregisters an event by identifier.                                       |

## 方法 {#methods}

### RegisterResolutionChangeEvent

```cs
void RegisterResolutionChangeEvent(Identifier identifier, Action onResolutionChanged)
```

Registers an action to be executed when the screen resolution is changed.

| 参数                  | 类型         | 描述                                                                                                               |
| --------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------ |
| `identifier`          | `Identifier` | Unique identifier of this resolution change event. If the identifier already exists, the old one will be replaced. |
| `onResolutionChanged` | `Action`     | An action to be executed when the screen resolution is changed.                                                    |

**示例**

```csharp
public class MyInterface : IDisposable
{
    private static readonly Identifier eventIdentifier = nameof(MyInterface).ToIdentifier();
    public MyInterface(RectTransform parent)
    {
        // build the UI...
        GameScreen.RegisterResolutionChangeEvent(eventIdentifier, OnResolutionChanged);
    }

    private void OnResolutionChanged()
    {
        // reconstruct the UI...
    }

    public void Dispose()
        => GameScreen.DeregisterResolutionChangeEvent(eventIdentifier);
}
```

### DeregisterResolutionChangeEvent

```cs
void DeregisterResolutionChangeEvent(Identifier identifier)
```

Deregisters an event by identifier.

| 参数         | 类型         | 描述                                   |
| ------------ | ------------ | -------------------------------------- |
| `identifier` | `Identifier` | Identifier of the event to be removed. |

**备注**

The service provider will automatically clear all resolution change events when the plugin is unloaded. However, it is still good practice to deregister them manually to avoid the action from hindering garbage collection, for example, while in the main menu.
