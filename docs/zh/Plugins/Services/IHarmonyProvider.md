---
lang: zh
title: "IHarmonyProvider"
---

# IHarmonyProvider

```cs
public interface IHarmonyProvider : IPluginService
```

提供一个 [HarmonyX](https://github.com/BepInEx/HarmonyX) 实例，插件可用它在运行时修补游戏方法，即在现有方法之前（prefix）、之后（postfix）运行自己的代码，或取代现有方法。

## 备注 {#remarks}

每个插件都有各自的 Harmony 实例。插件卸载时，通过该实例所做的所有补丁都会被自动移除（`UnpatchSelf`），因此无需手动取消补丁。<br/><br/> 当插件服务（钩子、注册器）能覆盖你的需求时优先使用它们，不能满足时再使用 Harmony。补丁作用于已编译的代码，因此当被修补的方法在游戏更新中发生变化时补丁可能会失效，而且被 JIT 内联的方法无法可靠地修补。<br/><br/> 这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IHarmonyProvider HarmonyProvider = PluginServiceProvider.GetService<IHarmonyProvider>();
```

延伸阅读：

- [Harmony 文档](https://harmony.pardeike.net/articles/intro.html)：修补概念、prefix、postfix、transpiler 和注入参数。
- [HarmonyX wiki](https://github.com/BepInEx/HarmonyX/wiki)：HarmonyX 相较于 Harmony 的差异与新增内容。

## 示例 {#example}

使用特性进行修补，并通过 [`PatchAll`](#patchall) 应用插件程序集中的所有补丁：

```csharp
[HarmonyPatch(typeof(Character), nameof(Character.Kill))]
public static class CharacterKillPatch
{
    // Runs after Character.Kill. "__instance" is the character being killed.
    public static void Postfix(Character __instance, CauseOfDeathType causeOfDeath)
    {
        DebugConsole.NewMessage($"{__instance.Name} died ({causeOfDeath})");
    }
}
```

插件初始化：

```csharp
HarmonyProvider.PatchAll();
```

## 成员 {#members}

| Member                        | 描述                                                                                                                        |
| ----------------------------- | --------------------------------------------------------------------------------------------------------------------------- |
| [`GetHarmony()`](#getharmony) | 获取插件的 Harmony 实例，首次调用时创建它。后续调用返回同一个实例。                                                         |
| [`PatchAll()`](#patchall)     | 在插件程序集中搜索带有 `HarmonyPatch` 特性标注的类，并使用插件的 Harmony 实例应用它们（参见 [`GetHarmony`](#getharmony)）。 |

## 方法 {#methods}

### GetHarmony

```cs
Harmony GetHarmony()
```

获取插件的 Harmony 实例，首次调用时创建它。后续调用返回同一个实例。

**备注**

该实例使用唯一 id（插件程序集的全名）创建，插件卸载时通过它所做的所有补丁都会被自动移除。

**示例**

不使用特性手动修补方法：

```csharp
Harmony harmony = HarmonyProvider.GetHarmony();
harmony.Patch(
    original: AccessTools.Method(typeof(Character), nameof(Character.Kill)),
    postfix: new HarmonyMethod(typeof(MyPatches), nameof(MyPatches.KillPostfix)));
```

```csharp
public static class MyPatches
{
    public static void KillPostfix(Character __instance)
    {
        /* Do something */
    }
}
```

### PatchAll

```cs
void PatchAll()
```

在插件程序集中搜索带有 `HarmonyPatch` 特性标注的类，并使用插件的 Harmony 实例应用它们（参见 [`GetHarmony`](#getharmony)）。

**备注**

等价于 `GetHarmony().PatchAll(pluginAssembly)`
