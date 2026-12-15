---
lang: zh
title: "IDebugConsole"
---

# IDebugConsole

```cs
public interface IDebugConsole : IPluginService
```

Provides an interface to `DebugConsole` for plugins. Allows registering commands and writing messages to F3 debug console.

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IDebugConsole DebugConsole = PluginServiceProvider.GetService<IDebugConsole>();
```

## 成员 {#members}

| Member                                      | 描述                                                                                                                                                                                                                                                     |
| ------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [`NewMessage()`](#newmessage)               | Writes a standard message to the debug console. Use for general information messages or as responses to commands.                                                                                                                                        |
| [`ThrowError()`](#throwerror)               | Writes an error message to the debug console. The message will always be displayed in red.                                                                                                                                                               |
| [`AddWarning()`](#addwarning)               | Writes a warning message to the debug console. The message will always be displayed in yellow.                                                                                                                                                           |
| [`RegisterCommand()`](#registercommand)     | Registers a command with the debug console.                                                                                                                                                                                                              |
| [`StartTestMaps()`](#starttestmaps)         | Starts the map testing coroutine used by the testmap/testmaps commands. Generates maps with validation, and optionally calls callbacks for each generated map. Useful for plugins that want to run additional analysis or simulations on generated maps. |
| [`DeregisterCommand()`](#deregistercommand) | Deregisters a command from the debug console.                                                                                                                                                                                                            |
| [`RegisterCommand()`](#registercommand-1)   | Registers a command with the debug console.                                                                                                                                                                                                              |

## 方法 {#methods}

### NewMessage

```cs
void NewMessage(string message, Color? color = null)
```

Writes a standard message to the debug console. Use for general information messages or as responses to commands.

| 参数      | 类型     | 描述                                                                                               |
| --------- | -------- | -------------------------------------------------------------------------------------------------- |
| `message` | `string` | Message to write, the message will be prefixed with the plugin and content package name.           |
| `color`   | `Color?` | Optional color to display the message in. If not provided, the message will be displayed in white. |

**示例**

```csharp
[ContentPackageName][PluginName] This is a message.
```

### ThrowError

```cs
void ThrowError(string message, Exception? exception = null)
```

Writes an error message to the debug console. The message will always be displayed in red.

| 参数        | 类型         | 描述                                                                                                                                                                                                                                    |
| ----------- | ------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `message`   | `string`     | Message to write; the message will be prefixed with the plugin and content package name.                                                                                                                                                |
| `exception` | `Exception?` | Optional exception to include in the message. If provided, the exception message and stack trace will be appended to the end of the message and the contents of the error can be copied to the clipboard by right-clicking the message. |

### AddWarning

```cs
void AddWarning(string message)
```

Writes a warning message to the debug console. The message will always be displayed in yellow.

| 参数      | 类型     | 描述                                                                                                     |
| --------- | -------- | -------------------------------------------------------------------------------------------------------- |
| `message` | `string` | Message to write; the message will be prefixed with "WARNING", the plugin name and content package name. |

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

Registers a command with the debug console.

| 参数                | 类型                        | 描述                                                                                                                   |
| ------------------- | --------------------------- | ---------------------------------------------------------------------------------------------------------------------- |
| `command`           | `string`                    | The name of the command to register. Use '\|' to register multiple aliases for the same command.                       |
| `helpMessage`       | `string`                    | A brief description of what the command does that is shown when using the "help" command.                              |
| `flags`             | `CommandFlags`              | [`CommandFlags`](IDebugConsole.md#commandflags) that modify the behavior of the command.                               |
| `onCommandExecuted` | `OnCommandExecutedDelegate` | [`OnCommandExecutedDelegate`](IDebugConsole.md#oncommandexecuteddelegate) that is called when the command is executed. |
| `getValidArgs`      | `Func<string[][]>?`         | If set, the function will be used to return vaild arguments (autocompletions) for the command.                         |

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

Starts the map testing coroutine used by the testmap/testmaps commands. Generates maps with validation, and optionally calls callbacks for each generated map. Useful for plugins that want to run additional analysis or simulations on generated maps.

| 参数              | 类型                                 | 描述                                                                   |
| ----------------- | ------------------------------------ | ---------------------------------------------------------------------- |
| `fixedSeed`       | `string?`                            | If set, uses this seed instead of generating random ones.              |
| `amount`          | `int?`                               | Number of maps to test. If null, runs until cancelled (by pressing C). |
| `onMapGenerated`  | `Action<string, Map, CampaignMode>?` | Called for each generated map.                                         |
| `onBatchFinished` | `Action?`                            | Called once after all maps have been tested.                           |

### DeregisterCommand

```cs
void DeregisterCommand(string command)
```

Deregisters a command from the debug console.

| 参数      | 类型     | 描述                                                                                                                                                                   |
| --------- | -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `command` | `string` | One of the aliases of the command to unregister or the '\|' separated list of aliases that was used to register the command via [`RegisterCommand`](#registercommand). |

**备注**

Only the plugin that registered the command can unregister it, so you do not need to worry about accidentally unregistering a command from another plugin with the same name.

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

Registers a command with the debug console.

| 参数                        | 类型                                 | 描述                                                                                                                                                   |
| --------------------------- | ------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `command`                   | `string`                             | The name of the command to register. Use '\|' to register multiple aliases for the same command.                                                       |
| `helpMessage`               | `string`                             | A brief description of what the command does that is shown when using the "help" command.                                                              |
| `flags`                     | `CommandFlags`                       | [`CommandFlags`](IDebugConsole.md#commandflags) that modify the behavior of the command.                                                               |
| `onCommandExecuted`         | `OnCommandExecutedDelegate`          | [`OnCommandExecutedDelegate`](IDebugConsole.md#oncommandexecuteddelegate) that is called when the command is executed.                                 |
| `onCommandExecutedByClient` | `OnCommandExecutedByClientDelegate?` | [`OnCommandExecutedByClientDelegate`](IDebugConsole.md#oncommandexecutedbyclientdelegate) that is called when a client requests executing the command. |
| `getValidArgs`              | `Func<string[][]>?`                  | If set, the function will be used to return vaild arguments (autocompletions) for the command.                                                         |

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

| 值                   | 描述                                                                                                                                                               |
| -------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `None`               |                                                                                                                                                                    |
| `IsCheat`            | Causes the command to only be executable if "enablecheats" command is used.                                                                                        |
| `DoNotRelayToServer` | Enabling this flag will cause the command to be executed on the client as-is in multiplayer instead of the default behavior of relaying the command to the server. |

### OnCommandExecutedDelegate

```cs
public delegate void OnCommandExecutedDelegate(string[] args)
```

Delegate that is called when a command is executed.

**示例**

Executing

```csharp
myCommand foo bar "baz qux"
```

will result in `args` being `["foo", "bar", "baz qux"]`.

| 参数   | 类型       | 描述                                      |
| ------ | ---------- | ----------------------------------------- |
| `args` | `string[]` | Array of arguments passed to the command. |

### OnCommandExecutedByClientDelegate

```cs
public delegate void OnCommandExecutedByClientDelegate(Client client, Vector2 cursorPos, string[] args)
```

*仅在服务端可用。*

Delegate that is called server-side when a client requests executing it.

| 参数        | 类型       | 描述                                      |
| ----------- | ---------- | ----------------------------------------- |
| `client`    | `Client`   | The client executing the command.         |
| `cursorPos` | `Vector2`  |                                           |
| `args`      | `string[]` | Array of arguments passed to the command. |
