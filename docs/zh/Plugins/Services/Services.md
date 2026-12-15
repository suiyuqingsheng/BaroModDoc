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


| 服务                                                                  | 描述                                                                                                                                                                                                                |
| --------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [IBarotraumaPlugin](IBarotraumaPlugin.md)                             | The main entry point for a Barotrauma plugin. The interface implements `IDisposable` to allow for cleanup when the plugin is unloaded.                                                                              |
| [IAIObjectiveRegistrar](IAIObjectiveRegistrar.md)                     | Allows plugins to configure what AIObjective is created for an order identifier.                                                                                                                                    |
| [IContentFileRegistrar](IContentFileRegistrar.md)                     | Interface that allows registering custom XML content in your mod.                                                                                                                                                   |
| [IContentPackageRetrievalService](IContentPackageRetrievalService.md) | Provides a way for plugins to get their own Content Package and check for dependencies.                                                                                                                             |
| [IDebugConsole](IDebugConsole.md)                                     | Provides an interface to `DebugConsole` for plugins. Allows registering commands and writing messages to F3 debug console.                                                                                          |
| [IEventActionRegistrar](IEventActionRegistrar.md)                     | Provides methods for registering custom event actions to be loaded in `ScriptedEvent`.                                                                                                                              |
| [IGameNetwork](IGameNetwork.md)                                       | Provides a service to allow client and server side network communication in multiplayer.                                                                                                                            |
| [IGameScreen](IGameScreen.md)                                         | Provides a service to add events that trigger on resolution change.                                                                                                                                                 |
| [IHarmonyProvider](IHarmonyProvider.md)                               | Provides a [HarmonyX](https://github.com/BepInEx/HarmonyX) instance that plugins can use to patch game methods at runtime, i.e. run their own code before (prefix), after (postfix) or instead of existing methods. |
| [IItemComponentRegistrar](IItemComponentRegistrar.md)                 | Provides methods for registering custom implementations of `ItemComponent` that can be added to items.                                                                                                              |
| [ISettingsService](ISettingsService.md)                               | Allows plugins to create their own settings that can be saved to disk, edited in game and networked.                                                                                                                |
| [ISimpleHookService](ISimpleHookService.md)                           | Allows plugins to register callback functions that get called at specific points in the game.                                                                                                                       |
| [IStatusEffectService](IStatusEffectService.md)                       | Allows plugins to register custom status effect actions.                                                                                                                                                            |
| [Hooks](Hooks.md)                                                     | Hooks are callbacks that get called at specific points in the game. Register one with [ISimpleHookService](ISimpleHookService.md)'s `RegisterHook<T>()`, where `T` is one of the delegate types listed here.        |

