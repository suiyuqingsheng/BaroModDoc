---
lang: zh
title: "网络"
---
# 网络 {#networking}

插件通过 [`IGameNetwork`](Services/IGameNetwork.md) 服务在服务端和客户端之间发送自己的数据。本页介绍如何编写一些基础代码，在多人游戏中通过网络发送消息和同步数据。

## 服务器权威的客户端-服务端网络模型 {#authoritative-server-client-network-model}

Barotrauma 使用服务器权威的客户端-服务端网络模型，这意味着在多人游戏中，你有一个服务器和多个连接到该服务器的客户端实例，服务器持有游戏的“真实”状态，并对每个操作拥有最终决定权。

这意味着网络消息必须始终发往服务器或源自服务器。客户端不能直接向其他客户端发送网络消息。

## 单人、客户端与服务端 {#singleplayer-client-and-server}

你的插件代码可以在三种情况下运行：

| 情况 | 运行的构建 | `GameMain.NetworkMember` |
|---|---|---|
| 单人游戏 | 客户端 | `null` |
| 多人游戏，在客户端上 | 客户端 | `IsClient` 为 `true` |
| 多人游戏，在服务端上 | 服务端 | `IsServer` 为 `true` |

在多人游戏中，服务器始终是一个独立的服务器进程，即使玩家从自己的客户端主持游戏也是如此。该玩家的游戏就像其他任何客户端一样。

在单人游戏中，只有客户端构建会运行，不存在服务器。`#if SERVER` 中的代码永远不会运行，`Send` 和 `Broadcast` 什么也不做。因此不要把游戏逻辑只放在 `#if SERVER` 块中，否则它在单人游戏中将无法工作。请把它放在共享代码中，如果某段逻辑只应由对该逻辑拥有权威的一方运行，则在多人客户端上跳过它。

```cs
public void DoSomething()
{
    if (GameMain.NetworkMember is { IsClient: true })
    {
        return;
    }

    // 在单人游戏和服务端上运行
    // ...更改游戏状态...

#if SERVER
    // 把更改告知客户端
    GameNetwork.Broadcast(FooBarHeader.FooBar, new FooBar(42, true));
#endif
}
```

下面的 [物品组件示例](#item-components) 遵循相同的模式。

## 发送网络消息 {#sending-network-messages}

要在插件中发送网络消息，首先必须创建一个枚举，包含你的插件可以发送的不同消息类型：

```cs
public enum FooBarHeader 
{ 
    FooBar, 
    RequestFooBar 
}
```

然后要使用它，还需要定义网络消息将包含的数据：

```cs
[NetworkSerialize]
public readonly record struct FooBar(float Foo, bool Bar) : INetSerializableStruct;

[NetworkSerialize]
public readonly record struct RequestFooBar() : INetSerializableStruct;
```

接下来接收这些网络消息并发送它们：

```cs
public static readonly IGameNetwork GameNetwork = PluginServiceProvider.GetService<IGameNetwork>();

public void Init()
{
    GameNetwork.RegisterNetworkHeaders<FooBarHeader>();
#if SERVER
    GameNetwork.RegisterHandler<FooBarHeader, RequestFooBar>(FooBarHeader.RequestFooBar, OnFooBarRequested);
#elif CLIENT
    GameNetwork.RegisterHandler<FooBarHeader, FooBar>(FooBarHeader.FooBar, OnFooBarReceived);
#endif
}


#if SERVER
private static void OnFooBarRequested(RequestFooBar request, Client client)
{
    if (!client.HasPermission(ClientPermissions.ManageRound)) 
    { 
        return; 
    }
    
    DebugConsole.Log($"FooBar requested by {client.Name}");

    GameNetwork.Broadcast(FooBarHeader.FooBar, new FooBar(42, true));
}
#endif

#if CLIENT
private static void OnFooBarReceived(FooBar data)
{
    DebugConsole.Log($"FooBar received {data.Foo} {data.Bar}");
}

// 在客户端调用，向服务器请求一个 FooBar
public static void RequestFooBarFromServer()
{
    GameNetwork.Send(FooBarHeader.RequestFooBar, new RequestFooBar());
}
#endif

```

服务器使用 `Broadcast` 或 `SendToClient`（发给特定客户端）发送，客户端使用 `Send` 发送。

### 可网络序列化的结构体 {#network-serializable-structs}

结构体上的 `[NetworkSerialize]` 会序列化其所有字段和属性。你也可以把它放在个别成员上，并使用 `MinValueInt`/`MaxValueInt`、`MinValueFloat`/`MaxValueFloat`、`NumberOfBits` 和 `ArrayMaxSize` 等设置来减小消息体积。支持的类型有：

- 数值类型、`bool` 和 `string`
- `Identifier`、`Color`、`Vector2` 和 `AccountId`
- 枚举
- 其他 `INetSerializableStruct` 类型
- 数组和 `ImmutableArray<T>`
- `Option<T>` 和可空结构体

要引用物品或角色，请发送其 `ID`，并用 `Entity.FindEntityByID` 查找它。

## 中途加入的客户端 {#clients-joining-mid-round}

如果你需要向中途加入的客户端同步状态，可以使用 `PluginClientJoinedRoundDelegate` [钩子](Services/Hooks.md)：

```cs
public static readonly ISimpleHookService HookService = PluginServiceProvider.GetService<ISimpleHookService>();

// 在 Init() 中
#if SERVER
HookService.RegisterHook<PluginClientJoinedRoundDelegate>(client =>
    GameNetwork.SendToClient(client, FooBarHeader.FooBar, new FooBar(42, true)));
#endif
```

`PluginClientDisconnectedDelegate`（服务端）和 `PluginMidRoundSyncReceiveCompletedDelegate`（客户端）在这里也很有用。

## 物品组件 {#item-components}

[自定义物品组件](CreatingItemComponents.md) 可以实现 `IServerSerializable` 和/或 `IClientSerializable`，让组件能够发出网络事件。

```cs
public class ChargeCounter : ItemComponent, IServerSerializable
{
    [Serialize(0, IsPropertySaveable.Yes, "物品拥有的充能数。")]
    public int Charges { get; set; }

    public ChargeCounter(Item item, ContentXElement element) : base(item, element) { }

    public void AddCharge()
    {
        if (GameMain.NetworkMember is { IsClient: true }) 
        { 
            return; 
        }

        Charges++;
#if SERVER
        item.CreateServerEvent(this);
#endif
    }

#if SERVER
    public void ServerEventWrite(IWriteMessage msg, Client c, NetEntityEvent.IData? extraData = null)
    {
        msg.WriteInt32(Charges);
    }
#elif CLIENT
    public void ClientEventRead(IReadMessage msg, float sendingTime)
    {
        Charges = msg.ReadInt32();
    }
#endif
}
```

`ServerEventWrite` 在事件发送时调用，因此它总是写入当前状态，中途加入的客户端也能收到。`ClientEventRead` 必须读取与写入完全一致的内容。对于来自客户端的请求，以同样的方式实现 `IClientSerializable`（`ClientEventWrite` 和 `ServerEventRead`，通过 `item.CreateClientEvent(this)` 发送）。
