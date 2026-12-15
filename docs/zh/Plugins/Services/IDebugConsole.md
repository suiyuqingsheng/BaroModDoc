---
lang: zh
title: "IDebugConsole"
---

# IDebugConsole

```cs
public interface IDebugConsole : IPluginService
```

为插件提供 `DebugConsole` 的接口。允许注册命令并向 F3 调试控制台写入消息。

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IDebugConsole DebugConsole = PluginServiceProvider.GetService<IDebugConsole>();
```

## 成员 {#members}

| Member                                      | 描述                                                                                                                                                   |
| ------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [`NewMessage()`](#newmessage)               | 向调试控制台写入标准消息。用于一般信息消息或作为命令的响应。                                                                                           |
| [`ThrowError()`](#throwerror)               | 向调试控制台写入错误消息。该消息将始终以红色显示。                                                                                                     |
| [`AddWarning()`](#addwarning)               | 向调试控制台写入警告消息。该消息将始终以黄色显示。                                                                                                     |
| [`RegisterCommand()`](#registercommand)     | 向调试控制台注册命令。                                                                                                                                 |
| [`StartTestMaps()`](#starttestmaps)         | 启动 testmap/testmaps 命令所使用的地图测试协程。生成经过验证的地图，并可选地为每个生成的地图调用回调。对于希望在地图上运行额外分析或模拟的插件很有用。 |
| [`DeregisterCommand()`](#deregistercommand) | 从调试控制台注销命令。                                                                                                                                 |
| [`RegisterCommand()`](#registercommand-1)   | 向调试控制台注册命令。                                                                                                                                 |

## 方法 {#methods}

### NewMessage

```cs
void NewMessage(string message, Color? color = null)
```

向调试控制台写入标准消息。用于一般信息消息或作为命令的响应。

| 参数      | 类型     | 描述                                                     |
| --------- | -------- | -------------------------------------------------------- |
| `message` | `string` | 要写入的消息，消息前将加上插件名称和内容包名称作为前缀。 |
| `color`   | `Color?` | 可选的消息显示颜色。如果未提供，消息将以白色显示。       |

**示例**

```csharp
[ContentPackageName][PluginName] This is a message.
```

### ThrowError

```cs
void ThrowError(string message, Exception? exception = null)
```

向调试控制台写入错误消息。该消息将始终以红色显示。

| 参数        | 类型         | 描述                                                                                                                       |
| ----------- | ------------ | -------------------------------------------------------------------------------------------------------------------------- |
| `message`   | `string`     | 要写入的消息；消息前将加上插件名称和内容包名称作为前缀。                                                                   |
| `exception` | `Exception?` | 可选的、要包含在消息中的异常。如果提供，异常消息和堆栈跟踪将追加到消息末尾，并且右键单击该消息即可将错误内容复制到剪贴板。 |

### AddWarning

```cs
void AddWarning(string message)
```

向调试控制台写入警告消息。该消息将始终以黄色显示。

| 参数      | 类型     | 描述                                                                 |
| --------- | -------- | -------------------------------------------------------------------- |
| `message` | `string` | 要写入的消息；消息前将加上 "WARNING"、插件名称和内容包名称作为前缀。 |

**示例**

```csharp
[ContentPackageName][PluginName] WARNING: This is a warning message
```

### RegisterCommand

```cs
void RegisterCommand(
    string command,
    string helpMessage,
    CommandFlags flags,
    OnCommandExecutedDelegate onCommandExecuted,
    Func<string[][]>? getValidArgs = null)
```

*仅在客户端可用。*

向调试控制台注册命令。

| 参数                | 类型                        | 描述                                                                                         |
| ------------------- | --------------------------- | -------------------------------------------------------------------------------------------- |
| `command`           | `string`                    | 要注册的命令的名称。使用 '\|' 为同一命令注册多个别名。                                       |
| `helpMessage`       | `string`                    | 对命令用途的简要描述，在使用 "help" 命令时显示。                                             |
| `flags`             | `CommandFlags`              | 修改命令行为的 [`CommandFlags`](IDebugConsole.md#commandflags)。                             |
| `onCommandExecuted` | `OnCommandExecutedDelegate` | 命令执行时调用的 [`OnCommandExecutedDelegate`](IDebugConsole.md#oncommandexecuteddelegate)。 |
| `getValidArgs`      | `Func<string[][]>?`         | 如果设置，该函数将用于返回命令的有效参数（自动补全）。                                       |

**示例**

```csharp
DebugConsole.RegisterCommand(
    command: "hello|helloworld",
    helpMessage: "Prints 'Hello, World!' to the console.",
    flags: CommandFlags.None,
    onCommandExecuted: args => DebugConsole.NewMessage("Hello, World!"));
```

### StartTestMaps

```cs
void StartTestMaps(
    string? fixedSeed = null,
    int? amount = null,
    Action<string, Map, CampaignMode>? onMapGenerated = null,
    Action? onBatchFinished = null)
```

启动 testmap/testmaps 命令所使用的地图测试协程。生成经过验证的地图，并可选地为每个生成的地图调用回调。对于希望在地图上运行额外分析或模拟的插件很有用。

| 参数              | 类型                                 | 描述                                                             |
| ----------------- | ------------------------------------ | ---------------------------------------------------------------- |
| `fixedSeed`       | `string?`                            | 如果设置，将使用此种子而不是生成随机种子。                       |
| `amount`          | `int?`                               | 要测试的地图数量。如果为 null，则一直运行直到被取消（按 C 键）。 |
| `onMapGenerated`  | `Action<string, Map, CampaignMode>?` | 为每个生成的地图调用。                                           |
| `onBatchFinished` | `Action?`                            | 在所有地图测试完成后调用一次。                                   |

### DeregisterCommand

```cs
void DeregisterCommand(string command)
```

从调试控制台注销命令。

| 参数      | 类型     | 描述                                                                                                            |
| --------- | -------- | --------------------------------------------------------------------------------------------------------------- |
| `command` | `string` | 要注销的命令的某个别名，或通过 [`RegisterCommand`](#registercommand) 注册该命令时使用的以 '\|' 分隔的别名列表。 |

**备注**

只有注册该命令的插件才能注销它，因此你不必担心会意外注销另一个插件中同名的命令。

**示例**

```csharp
DebugConsole.DeregisterCommand("hello");
DebugConsole.DeregisterCommand("helloworld");
DebugConsole.DeregisterCommand("hello|helloworld");
```

### RegisterCommand

```cs
void RegisterCommand(
    string command,
    string helpMessage,
    CommandFlags flags,
    OnCommandExecutedDelegate onCommandExecuted,
    OnCommandExecutedByClientDelegate? onCommandExecutedByClient = null,
    Func<string[][]>? getValidArgs = null)
```

*仅在服务端可用。*

向调试控制台注册命令。

| 参数                        | 类型                                 | 描述                                                                                                                     |
| --------------------------- | ------------------------------------ | ------------------------------------------------------------------------------------------------------------------------ |
| `command`                   | `string`                             | 要注册的命令的名称。使用 '\|' 为同一命令注册多个别名。                                                                   |
| `helpMessage`               | `string`                             | 对命令用途的简要描述，在使用 "help" 命令时显示。                                                                         |
| `flags`                     | `CommandFlags`                       | 修改命令行为的 [`CommandFlags`](IDebugConsole.md#commandflags)。                                                         |
| `onCommandExecuted`         | `OnCommandExecutedDelegate`          | 命令执行时调用的 [`OnCommandExecutedDelegate`](IDebugConsole.md#oncommandexecuteddelegate)。                             |
| `onCommandExecutedByClient` | `OnCommandExecutedByClientDelegate?` | 当客户端请求执行命令时调用的 [`OnCommandExecutedByClientDelegate`](IDebugConsole.md#oncommandexecutedbyclientdelegate)。 |
| `getValidArgs`              | `Func<string[][]>?`                  | 如果设置，该函数将用于返回命令的有效参数（自动补全）。                                                                   |

**示例**

```csharp
DebugConsole.RegisterCommand(
    command: "hello|helloworld",
    helpMessage: "Prints 'Hello, World!' to the console.",
    flags: CommandFlags.None,
    onCommandExecuted: args => DebugConsole.NewMessage("Hello, World!"),
    onCommandExecutedByClient: (client, cursorPos, args) => { GameMain.Server.SendChatMessage($"Hello, {client.Name}!", ChatMessageType.Console); });
```

## 相关类型 {#related-types}

### CommandFlags

```cs
public enum CommandFlags
```

| 值                   | 描述                                                                                               |
| -------------------- | -------------------------------------------------------------------------------------------------- |
| `None`               |                                                                                                    |
| `IsCheat`            | 使该命令仅在使用了 "enablecheats" 命令时才可执行。                                                 |
| `DoNotRelayToServer` | 启用此标志后，在多人游戏中该命令将直接在客户端原样执行，而不是采用默认的将命令转发到服务端的行为。 |

### OnCommandExecutedDelegate

```cs
public delegate void OnCommandExecutedDelegate(string[] args)
```

命令执行时调用的委托。

**示例**

Executing

```csharp
myCommand foo bar "baz qux"
```

将导致 `args` 为 `["foo", "bar", "baz qux"]`。

| 参数   | 类型       | 描述                   |
| ------ | ---------- | ---------------------- |
| `args` | `string[]` | 传递给命令的参数数组。 |

### OnCommandExecutedByClientDelegate

```cs
public delegate void OnCommandExecutedByClientDelegate(Client client, Vector2 cursorPos, string[] args)
```

*仅在服务端可用。*

当客户端请求执行命令时在服务端调用的委托。

| 参数        | 类型       | 描述                   |
| ----------- | ---------- | ---------------------- |
| `client`    | `Client`   | 执行命令的客户端。     |
| `cursorPos` | `Vector2`  |                        |
| `args`      | `string[]` | 传递给命令的参数数组。 |
