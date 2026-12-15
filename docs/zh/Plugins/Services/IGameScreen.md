---
lang: zh
title: "IGameScreen"
---

# IGameScreen

```cs
public interface IGameScreen : IPluginService
```

提供一个用于添加在分辨率变化时触发的事件的服务。

## 成员 {#members}

| Member                                                                  | 描述                                     |
| ----------------------------------------------------------------------- | ---------------------------------------- |
| [`RegisterResolutionChangeEvent()`](#registerresolutionchangeevent)     | 注册一个在屏幕分辨率改变时要执行的动作。 |
| [`DeregisterResolutionChangeEvent()`](#deregisterresolutionchangeevent) | 按标识符注销事件。                       |

## 方法 {#methods}

### RegisterResolutionChangeEvent

```cs
void RegisterResolutionChangeEvent(Identifier identifier, Action onResolutionChanged)
```

注册一个在屏幕分辨率改变时要执行的动作。

| 参数                  | 类型         | 描述                                                                 |
| --------------------- | ------------ | -------------------------------------------------------------------- |
| `identifier`          | `Identifier` | 此分辨率变化事件的唯一标识符。如果该标识符已存在，旧的事件将被替换。 |
| `onResolutionChanged` | `Action`     | 在屏幕分辨率改变时要执行的动作。                                     |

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

按标识符注销事件。

| 参数         | 类型         | 描述                   |
| ------------ | ------------ | ---------------------- |
| `identifier` | `Identifier` | 要移除的事件的标识符。 |

**备注**

插件卸载时，服务提供程序会自动清除所有分辨率变化事件。不过，手动注销它们仍是良好的做法，可以避免该动作妨碍垃圾回收（例如在主菜单中时）。
