---
lang: zh
title: "ISimpleHookService"
---

# ISimpleHookService

```cs
public interface ISimpleHookService : IPluginService
```

Allows plugins to register callback functions that get called at specific points in the game.

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly ISimpleHookService HookService = PluginServiceProvider.GetService<ISimpleHookService>();
```

## 成员 {#members}

| Member                                   | 描述                                                                                       |
| ---------------------------------------- | ------------------------------------------------------------------------------------------ |
| [`RegisterHook<T>()`](#registerhook)     | Registers a hook that gets called at a specific point in the game.                         |
| [`DeregisterHook<T>()`](#deregisterhook) | Deregister a hook that was previously registered using [`RegisterHook<T>`](#registerhook). |

## 方法 {#methods}

### RegisterHook

```cs
void RegisterHook<T>(T callback) where T : Delegate
```

Registers a hook that gets called at a specific point in the game.

| 类型参数 | 描述                                                |
| -------- | --------------------------------------------------- |
| `T`      | The delegate type of the hook you want to register. |

| 参数       | 类型 | 描述                                                                           |
| ---------- | ---- | ------------------------------------------------------------------------------ |
| `callback` | `T`  | A method reference, Action, Func or delegate to the hook you want to register. |

**备注**

Make sure to specify the correct delegate type for the hook you want to register. A list of available delegate types can be found in SharedSource\Plugins\Services\HookDelegates.cs.

**示例**

To register a hook, you need to specify the delegate type and the method you want to call.

```csharp
HookService.RegisterHook<PluginOnPreUpdateDelegate>(MyOnPreUpdate);

public static void MyOnPreUpdate(float deltaTime) { /* Do something */ }
```

You may also use a lambda expression to register a hook:

```csharp
HookService.RegisterHook<PluginOnPreUpdateDelegate>(deltaTime => { /* Do something */ });
```

Using a lambda this way doesn't allow you to manually deregister the hook on your own using [`DeregisterHook<T>`](#deregisterhook) unless you store a reference to the lambda in a variable, but at that point you might as well use a method. Regardless the game will still automatically deregister everything when your plugin is unloaded.

### DeregisterHook

```cs
void DeregisterHook<T>(T callback) where T : Delegate
```

Deregister a hook that was previously registered using [`RegisterHook<T>`](#registerhook).

| 类型参数 | 描述                                              |
| -------- | ------------------------------------------------- |
| `T`      | Delegate type of the hook you want to deregister. |

| 参数       | 类型 | 描述                                                   |
| ---------- | ---- | ------------------------------------------------------ |
| `callback` | `T`  | A method reference to the hook you want to deregister. |

**备注**

You do not need to manually deregister hooks when your plugin is unloaded, this is done automatically.

**示例**

To deregister a hook:

```csharp
HookService.DeregisterHook(MyOnPreUpdate);
```

You may omit the generic type as the reference to the callback is used to find and deregister it.
