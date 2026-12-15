---
lang: zh
title: "ISimpleHookService"
---

# ISimpleHookService

```cs
public interface ISimpleHookService : IPluginService
```

允许插件注册在游戏特定节点被调用的回调函数。

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly ISimpleHookService HookService = PluginServiceProvider.GetService<ISimpleHookService>();
```

## 成员 {#members}

| Member                                   | 描述                                                         |
| ---------------------------------------- | ------------------------------------------------------------ |
| [`RegisterHook<T>()`](#registerhook)     | 注册一个在游戏特定节点被调用的钩子。                         |
| [`DeregisterHook<T>()`](#deregisterhook) | 注销之前使用 [`RegisterHook<T>`](#registerhook) 注册的钩子。 |

## 方法 {#methods}

### RegisterHook

```cs
void RegisterHook<T>(T callback) where T : Delegate
```

注册一个在游戏特定节点被调用的钩子。

| 类型参数 | 描述                     |
| -------- | ------------------------ |
| `T`      | 要注册的钩子的委托类型。 |

| 参数       | 类型 | 描述                                          |
| ---------- | ---- | --------------------------------------------- |
| `callback` | `T`  | 要注册的钩子的方法引用、Action、Func 或委托。 |

**备注**

请确保为要注册的钩子指定正确的委托类型。可用的委托类型列表见 SharedSource\Plugins\Services\HookDelegates.cs。

**示例**

要注册钩子，需要指定委托类型以及要调用的方法。

```csharp
HookService.RegisterHook<PluginOnPreUpdateDelegate>(MyOnPreUpdate);

public static void MyOnPreUpdate(float deltaTime) { /* Do something */ }
```

也可以使用 lambda 表达式来注册钩子：

```csharp
HookService.RegisterHook<PluginOnPreUpdateDelegate>(deltaTime => { /* Do something */ });
```

以这种方式使用 lambda 时，除非将 lambda 的引用存储在变量中，否则无法自行使用 [`DeregisterHook<T>`](#deregisterhook) 手动注销该钩子，但到那时不如直接使用方法。无论如何，插件卸载时游戏仍会自动注销所有内容。

### DeregisterHook

```cs
void DeregisterHook<T>(T callback) where T : Delegate
```

注销之前使用 [`RegisterHook<T>`](#registerhook) 注册的钩子。

| 类型参数 | 描述                     |
| -------- | ------------------------ |
| `T`      | 要注销的钩子的委托类型。 |

| 参数       | 类型 | 描述                     |
| ---------- | ---- | ------------------------ |
| `callback` | `T`  | 要注销的钩子的方法引用。 |

**备注**

插件卸载时无需手动注销钩子，这会自动完成。

**示例**

要注销钩子：

```csharp
HookService.DeregisterHook(MyOnPreUpdate);
```

可以省略泛型类型，因为会使用回调的引用来查找并注销它。
