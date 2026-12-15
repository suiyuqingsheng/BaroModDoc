---
lang: zh
title: "IBarotraumaPlugin"
---

# IBarotraumaPlugin

```cs
public interface IBarotraumaPlugin : IDisposable
```

Barotrauma 插件的主要入口点。该接口实现了 `IDisposable`，以便在插件卸载时进行清理。

## 示例 {#example}

```csharp
internal sealed class MyBarotraumaPlugin : IBarotraumaPlugin
{
    public static IDebugConsole DebugConsole = PluginServiceProvider.GetService<IDebugConsole>();

    public void Init()
    {
        DebugConsole.NewMessage("My plugin was enabled!");
        // Call services here.
    }

    public void Dispose()
    {
        DebugConsole.NewMessage("My plugin was disabled!");
        // The plugin was disabled, clean up resources if needed.
    }
}
```

## 成员 {#members}

| Member                                  | 描述                                                                           |
| --------------------------------------- | ------------------------------------------------------------------------------ |
| [`Init()`](#init)                       | 用于初始化插件。你可以在这里调用插件服务来注册事件、钩子以及你需要的其他内容。 |
| [`OnContentLoaded()`](#oncontentloaded) | 在内容包的所有内容加载完毕后调用。                                             |

## 方法 {#methods}

### Init

```cs
void Init()
```

用于初始化插件。你可以在这里调用插件服务来注册事件、钩子以及你需要的其他内容。

### OnContentLoaded

```cs
void OnContentLoaded()
```

在内容包的所有内容加载完毕后调用。
