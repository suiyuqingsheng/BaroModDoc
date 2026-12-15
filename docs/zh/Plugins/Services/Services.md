---
lang: zh
title: "Plugin services"
---

# Plugin services

插件服务是插件用来与游戏交互的接口。在插件中通过 `PluginServiceProvider.GetService<T>()` 获取服务，例如：

```cs
public static readonly IItemComponentRegistrar ItemComponentRegistrar =
    PluginServiceProvider.GetService<IItemComponentRegistrar>();
```

本文档根据游戏代码中的文档注释自动生成。


| 服务                                                                  | 描述                                                                                                                                                                     |
| --------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [IBarotraumaPlugin](IBarotraumaPlugin.md)                             | Barotrauma 插件的主要入口点。该接口实现了 `IDisposable`，以便在插件卸载时进行清理。                                                                                      |
| [IAIObjectiveRegistrar](IAIObjectiveRegistrar.md)                     | 允许插件为订单标识符配置创建何种 AIObjective。                                                                                                                           |
| [IContentFileRegistrar](IContentFileRegistrar.md)                     | 允许在模组中注册自定义 XML 内容的接口。                                                                                                                                  |
| [IContentPackageRetrievalService](IContentPackageRetrievalService.md) | 为插件提供一种获取其自身内容包（Content Package）并检查依赖项的方式。                                                                                                    |
| [IDebugConsole](IDebugConsole.md)                                     | 为插件提供 `DebugConsole` 的接口。允许注册命令以及向 F3 调试控制台写入消息。                                                                                             |
| [IEventActionRegistrar](IEventActionRegistrar.md)                     | 提供用于注册自定义事件动作的方法，以便在 `ScriptedEvent` 中加载。                                                                                                        |
| [IGameNetwork](IGameNetwork.md)                                       | 提供一种服务，用于在多人游戏中实现客户端与服务端之间的网络通信。                                                                                                         |
| [IGameScreen](IGameScreen.md)                                         | 提供一种服务，用于添加在分辨率变化时触发的事件。                                                                                                                         |
| [IHarmonyProvider](IHarmonyProvider.md)                               | 提供 [HarmonyX](https://github.com/BepInEx/HarmonyX) 实例，插件可用其在运行时对游戏方法打补丁，即在现有方法之前（prefix）、之后（postfix）或替代现有方法运行自己的代码。 |
| [IItemComponentRegistrar](IItemComponentRegistrar.md)                 | 提供用于注册自定义 `ItemComponent` 实现的方法，这些实现可添加到物品中。                                                                                                  |
| [ISettingsService](ISettingsService.md)                               | 允许插件创建自己的设置，这些设置可保存到磁盘、在游戏内编辑并通过网络同步。                                                                                               |
| [ISimpleHookService](ISimpleHookService.md)                           | 允许插件注册在游戏中特定时机被调用的回调函数。                                                                                                                           |
| [IStatusEffectService](IStatusEffectService.md)                       | 允许插件注册自定义状态效果动作。                                                                                                                                         |
| [Hooks](Hooks.md)                                                     | 钩子是在游戏中的特定时机被调用的回调。通过 [ISimpleHookService](ISimpleHookService.md) 的 `RegisterHook<T>()` 注册钩子，其中 `T` 是此处列出的委托类型之一。              |

