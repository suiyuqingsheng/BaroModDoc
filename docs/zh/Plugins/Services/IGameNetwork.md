---
lang: zh
title: "IGameNetwork"
---

# IGameNetwork

```cs
public interface IGameNetwork : IPluginService
```

提供服务，用于在多人游戏中进行客户端与服务端之间的网络通信。

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IGameNetwork GameNetwork = PluginServiceProvider.GetService<IGameNetwork>();
```

## 成员 {#members}

| Member                                                                             | 描述                                                                                                                                                         |
| ---------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [`RegisterNetworkHeaders<TEnum>()`](#registernetworkheaders)                       | 注册用于网络通信的标头枚举。                                                                                                                                 |
| [`RegisterAllStaticHandlers()`](#registerallstatichandlers)                        | 将扫描整个程序集，查找带有 `NetworkHandlerAttribute<T>` 特性的静态方法，并将其注册为网络处理程序。                                                           |
| [`RegisterHandlers<T>()`](#registerhandlers)                                       | 将扫描该对象实例，查找带有 `NetworkHandlerAttribute<T>` 特性的方法，并将其注册为网络处理程序。                                                               |
| [`CreateEntityEvent<TSerializable>()`](#createentityevent)                         | 为实体创建网络事件。实体事件的写入和读取方法必须通过此接口中对应的 EntityClientWrite、EntityClientRead、EntityServerWrite 和 EntityServerRead 方法进行注册。 |
| [`CreateVanillaEntityEvent<TSerializable>()`](#createvanillaentityevent)           | 使用原版实体的写入和读取方法创建网络事件。例如，当你修改原版实体的某个不会自动创建实体事件的状态时，这会很有用。                                             |
| [`RegisterCustomEntityEventHandler<TEntity>()`](#registercustomentityeventhandler) | 为特定实体注册 ClientWrite、ClientRead、ServerWrite 和 ServerRead 实体事件处理程序。                                                                         |
| [`RegisterEntityClientWrite<TSerializable>()`](#registerentityclientwrite)         | 为实体注册客户端侧的事件写入处理程序。                                                                                                                       |
| [`RegisterEntityClientRead<TSerializable>()`](#registerentityclientread)           | 为实体注册客户端侧的事件读取处理程序。                                                                                                                       |
| [`RegisterHandler<TEnum, TData>()`](#registerhandler)                              | 手动为特定网络标头注册客户端侧处理程序。                                                                                                                     |
| [`Send<TEnum, TData>()`](#send)                                                    | 向服务端发送数据。                                                                                                                                           |
| [`RegisterEntityServerWrite<TSerializable>()`](#registerentityserverwrite)         | 为实体注册服务端侧的事件写入处理程序。                                                                                                                       |
| [`RegisterEntityServerRead<TSerializable>()`](#registerentityserverread)           | 为实体注册服务端侧的事件读取处理程序。                                                                                                                       |
| [`RegisterHandler<TEnum, TData>()`](#registerhandler-1)                            | 手动为特定网络标头注册服务端侧处理程序。                                                                                                                     |
| [`Broadcast<TEnum, TData>()`](#broadcast)                                          | 向所有已连接的客户端发送数据。                                                                                                                               |
| [`SendToClient<TEnum, TData>()`](#sendtoclient)                                    | 向特定客户端发送数据。                                                                                                                                       |

## 方法 {#methods}

### RegisterNetworkHeaders

```cs
void RegisterNetworkHeaders<TEnum>() where TEnum : Enum
```

注册用于网络通信的标头枚举。

| 类型参数 | 描述               |
| -------- | ------------------ |
| `TEnum`  | 要注册的枚举类型。 |

| 异常                        | 条件                     |
| --------------------------- | ------------------------ |
| `InvalidOperationException` | 如果该插件已注册了枚举。 |

**示例**

```csharp
public enum MyNetworkHeaders
{
    ExampleHeader1,
    ExampleHeader2
}
```

```csharp
GameNetwork.RegisterNetworkHeaders<MyNetworkHeaders>();
```

### RegisterAllStaticHandlers

```cs
void RegisterAllStaticHandlers()
```

将扫描整个程序集，查找带有 `NetworkHandlerAttribute<T>` 特性的静态方法，并将其注册为网络处理程序。

### RegisterHandlers

```cs
void RegisterHandlers<T>(T module)
```

将扫描该对象实例，查找带有 `NetworkHandlerAttribute<T>` 特性的方法，并将其注册为网络处理程序。

| 参数     | 类型 | 描述                         |
| -------- | ---- | ---------------------------- |
| `module` | `T`  | 从中注册处理程序的对象实例。 |

**示例**

创建一个包含网络处理程序的类：

```csharp
public class MyNetworkHandlers
{
    [NetworkHandler<MyNetworkHeaders>(MyNetworkHeaders.ExampleHeader1)]
    public void ExampleHandler1(MyData data)
    {
        // read data from MyData
    }
}
```

静态字段：

```csharp
public static readonly MyNetworkHandlers MyHandlers = new();
```

插件初始化：

```csharp
GameNetwork.RegisterHandlers(MyHandlers);
```

### CreateEntityEvent

```cs
void CreateEntityEvent<TSerializable>(
    TSerializable serializable,
    NetEntityEvent.IData? data) where TSerializable : INetSerializable
```

为实体创建网络事件。实体事件的写入和读取方法必须通过此接口中对应的 EntityClientWrite、EntityClientRead、EntityServerWrite 和 EntityServerRead 方法进行注册。

| 类型参数        | 描述                                 |
| --------------- | ------------------------------------ |
| `TSerializable` | 实现 `INetSerializable` 的实体类型。 |

| 参数           | 类型                    | 描述                                              |
| -------------- | ----------------------- | ------------------------------------------------- |
| `serializable` | `TSerializable`         | 要为其创建事件的实体。                            |
| `data`         | `NetEntityEvent.IData?` | 传递给实体事件的额外数据。如果不需要可以为 null。 |

**示例**

```csharp
item.GetExtraField<MyCustomData>("CustomData").Foo = Bar;
GameNetwork.CreateEntityEvent(item, null);
```

### CreateVanillaEntityEvent

```cs
void CreateVanillaEntityEvent<TSerializable>(
    TSerializable serializable,
    NetEntityEvent.IData? data) where TSerializable : INetSerializable
```

使用原版实体的写入和读取方法创建网络事件。例如，当你修改原版实体的某个不会自动创建实体事件的状态时，这会很有用。

| 类型参数        | 描述                                 |
| --------------- | ------------------------------------ |
| `TSerializable` | 实现 `INetSerializable` 的实体类型。 |

| 参数           | 类型                    | 描述                                              |
| -------------- | ----------------------- | ------------------------------------------------- |
| `serializable` | `TSerializable`         | 要为其创建事件的实体。                            |
| `data`         | `NetEntityEvent.IData?` | 传递给实体事件的额外数据。如果不需要可以为 null。 |

### RegisterCustomEntityEventHandler

```cs
void RegisterCustomEntityEventHandler<TEntity>(
    ICustomSerializable<TEntity> handler) where TEntity : IClientSerializable, IServerSerializable
```

为特定实体注册 ClientWrite、ClientRead、ServerWrite 和 ServerRead 实体事件处理程序。

| 类型参数  | 描述                                                             |
| --------- | ---------------------------------------------------------------- |
| `TEntity` | 同时注册 `IClientSerializable` 和 `IServerSerializable` 的实体。 |

| 参数      | 类型                           | 描述                                                         |
| --------- | ------------------------------ | ------------------------------------------------------------ |
| `handler` | `ICustomSerializable<TEntity>` | 实现 `ICustomSerializable<T>` 的自定义实体事件处理程序实例。 |

**示例**

客户端项目：

```csharp
public class CustomItemHandler : ICustomSerializable<Item>
{
    public void ClientWrite(Item item, IWriteMessage msg, NetEntityEvent.IData? extraData)
    {
        MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
        msg.WriteInt32(data.Foo);
    }

    public void ClientRead(Item item, IReadMessage msg, float sendingTime)
    {
        MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
        data.Foo = msg.ReadInt32();
    }
}
```

服务端项目：

```csharp
public class CustomItemHandler : ICustomSerializable<Item>
{
    public void ServerWrite(Item item, IWriteMessage msg, Client client, NetEntityEvent.IData? extraData)
    {
        MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
        msg.WriteInt32(data.Foo);
    }

    public void ServerRead(Item item, IReadMessage msg, Client client)
    {
        MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
        data.Foo = msg.ReadInt32();
    }
}
```

在共享项目中注册该处理程序：

```csharp
GameNetwork.RegisterCustomEntityEventHandler<Item>(new CustomItemHandler());
```

### RegisterEntityClientWrite

```cs
void RegisterEntityClientWrite<TSerializable>(
    EntityEventClientWriteDelegate<TSerializable> handler) where TSerializable : IClientSerializable
```

*仅在客户端可用。*

为实体注册客户端侧的事件写入处理程序。

| 类型参数        | 描述                                                                |
| --------------- | ------------------------------------------------------------------- |
| `TSerializable` | 我们正在为其注册处理程序的、实现 `IClientSerializable` 的实体类型。 |

| 参数      | 类型                                            | 描述                             |
| --------- | ----------------------------------------------- | -------------------------------- |
| `handler` | `EntityEventClientWriteDelegate<TSerializable>` | 创建实体事件时调用的方法或委托。 |

**备注**

服务端必须为该实体注册对应的 ServerRead 处理程序。

**示例**

```csharp
GameNetwork.RegisterEntityClientWrite<Item>((item, msg, extraData) =>
{
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    msg.WriteInt32(data.Foo);
});
```

或通过方法获取：

```csharp
GameNetwork.RegisterEntityClientWrite<Item>(WriteItem);
```

```csharp
public void WriteItem(Item item, IWriteMessage msg, NetEntityEvent.IData? extraData)
{
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    msg.WriteInt32(data.Foo);
}
```

### RegisterEntityClientRead

```cs
void RegisterEntityClientRead<TSerializable>(
    EntityEventClientReadDelegate<TSerializable> handler) where TSerializable : IServerSerializable
```

*仅在客户端可用。*

为实体注册客户端侧的事件读取处理程序。

| 类型参数        | 描述                                                                |
| --------------- | ------------------------------------------------------------------- |
| `TSerializable` | 我们正在为其注册处理程序的、实现 `IServerSerializable` 的实体类型。 |

| 参数      | 类型                                           | 描述                             |
| --------- | ---------------------------------------------- | -------------------------------- |
| `handler` | `EntityEventClientReadDelegate<TSerializable>` | 收到实体事件时调用的方法或委托。 |

**备注**

服务端应为该实体注册对应的 ServerWrite 处理程序。

**示例**

```csharp
GameNetwork.RegisterEntityClientRead<Item>((item, msg, sendingTime) =>
{
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    data.Foo = msg.ReadInt32();
});
```

或通过方法获取：

```csharp
GameNetwork.RegisterEntityClientRead<Item>(ReadItem);
```

```csharp
public void ReadItem(Item item, IReadMessage msg, float sendingTime)
{
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    data.Foo = msg.ReadInt32();
}
```

### RegisterHandler

```cs
void RegisterHandler<TEnum, TData>(
    TEnum header,
    ClientNetworkHandlerDelegate<TData> handler) where TEnum : Enum where TData : INetSerializableStruct
```

*仅在客户端可用。*

手动为特定网络标头注册客户端侧处理程序。

| 类型参数 | 描述                                                                             |
| -------- | -------------------------------------------------------------------------------- |
| `TData`  | 从接收到的数据中反序列化的、实现 `INetSerializableStruct` 的结构。               |
| `TEnum`  | 通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册的枚举类型。 |

| 参数      | 类型                                  | 描述                           |
| --------- | ------------------------------------- | ------------------------------ |
| `header`  | `TEnum`                               | 要为其注册处理程序的标头。     |
| `handler` | `ClientNetworkHandlerDelegate<TData>` | 收到该标头时调用的方法或委托。 |

| 异常                        | 条件                                           |
| --------------------------- | ---------------------------------------------- |
| `InvalidOperationException` | 该标头的处理程序已注册，或者该枚举标头未注册。 |

**示例**

```csharp
GameNetwork.RegisterHandler(MyNetworkHeaders.ExampleHeader1, (MyData myData) =>
{
    // read data from MyData
});
```

或通过方法获取：

```csharp
GameNetwork.RegisterHandler(MyNetworkHeaders.ExampleHeader1, MyHandler);
```

```csharp
public void MyHandler(MyData myData)
{
    // read data from MyData
}
```

### Send

```cs
void Send<TEnum, TData>(TEnum header, TData data) where TEnum : Enum where TData : INetSerializableStruct
```

*仅在客户端可用。*

向服务端发送数据。

| 类型参数 | 描述                                                                             |
| -------- | -------------------------------------------------------------------------------- |
| `TData`  | 要序列化并发送的、实现 `INetSerializableStruct` 的结构。                         |
| `TEnum`  | 通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册的枚举类型。 |

| 参数     | 类型    | 描述                     |
| -------- | ------- | ------------------------ |
| `header` | `TEnum` | 用于标识数据的网络标头。 |
| `data`   | `TData` | 要发送的数据。           |

| 异常                        | 条件                                                                                   |
| --------------------------- | -------------------------------------------------------------------------------------- |
| `InvalidOperationException` | 给定的枚举标头未通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册。 |

**备注**

服务端需要为该枚举标头注册处理程序才能接收数据。

**示例**

```csharp
[NetworkSerialize]
public readonly record struct MyData(int Foo) : INetSerializableStruct;
```

```csharp
GameNetwork.Send(MyNetworkHeaders.ExampleHeader1, new MyData(42));
```

### RegisterEntityServerWrite

```cs
void RegisterEntityServerWrite<TSerializable>(
    EntityEventServerWriteDelegate<TSerializable> handler) where TSerializable : IServerSerializable
```

*仅在服务端可用。*

为实体注册服务端侧的事件写入处理程序。

| 类型参数        | 描述                                                                |
| --------------- | ------------------------------------------------------------------- |
| `TSerializable` | 我们正在为其注册处理程序的、实现 `IServerSerializable` 的实体类型。 |

| 参数      | 类型                                            | 描述                             |
| --------- | ----------------------------------------------- | -------------------------------- |
| `handler` | `EntityEventServerWriteDelegate<TSerializable>` | 创建实体事件时调用的方法或委托。 |

**备注**

客户端必须为该实体注册对应的 ClientRead 处理程序。

**示例**

```csharp
GameNetwork.RegisterEntityServerWrite<Item>((item, msg, client, extraData) =>
{
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    msg.WriteInt32(data.Foo);
});
```

或通过方法获取：

```csharp
GameNetwork.RegisterEntityServerWrite<Item>(WriteItem);
```

```csharp
public void WriteItem(Item item, IWriteMessage msg, Client client, NetEntityEvent.IData? extraData)
{
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    msg.WriteInt32(data.Foo);
}
```

### RegisterEntityServerRead

```cs
void RegisterEntityServerRead<TSerializable>(
    EntityEventServerReadDelegate<TSerializable> handler) where TSerializable : IClientSerializable
```

*仅在服务端可用。*

为实体注册服务端侧的事件读取处理程序。

| 类型参数        | 描述                                                                |
| --------------- | ------------------------------------------------------------------- |
| `TSerializable` | 我们正在为其注册处理程序的、实现 `IClientSerializable` 的实体类型。 |

| 参数      | 类型                                           | 描述                             |
| --------- | ---------------------------------------------- | -------------------------------- |
| `handler` | `EntityEventServerReadDelegate<TSerializable>` | 收到实体事件时调用的方法或委托。 |

**备注**

客户端应为该实体注册对应的 ClientWrite 处理程序。

**示例**

```csharp
GameNetwork.RegisterEntityServerRead<Item>((item, msg, client) =>
{
    // check if the client is allowed to do this first
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    data.Foo = msg.ReadInt32();
});
```

或通过方法获取：

```csharp
GameNetwork.RegisterEntityServerRead<Item>(ReadItem);
```

```csharp
public void ReadItem(Item item, IReadMessage msg, Client client)
{
    // check if the client is allowed to do this first
    MyCustomData data = item.GetExtraField<MyCustomData>("CustomData");
    data.Foo = msg.ReadInt32();
}
```

### RegisterHandler

```cs
void RegisterHandler<TEnum, TData>(
    TEnum header,
    ServerNetworkHandlerDelegate<TData> handler) where TEnum : Enum where TData : INetSerializableStruct
```

*仅在服务端可用。*

手动为特定网络标头注册服务端侧处理程序。

| 类型参数 | 描述                                                                             |
| -------- | -------------------------------------------------------------------------------- |
| `TData`  | 从接收到的数据中反序列化的、实现 `INetSerializableStruct` 的结构。               |
| `TEnum`  | 通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册的枚举类型。 |

| 参数      | 类型                                  | 描述                           |
| --------- | ------------------------------------- | ------------------------------ |
| `header`  | `TEnum`                               | 要为其注册处理程序的标头。     |
| `handler` | `ServerNetworkHandlerDelegate<TData>` | 收到该标头时调用的方法或委托。 |

| 异常                        | 条件                                           |
| --------------------------- | ---------------------------------------------- |
| `InvalidOperationException` | 该标头的处理程序已注册，或者该枚举标头未注册。 |

**示例**

```csharp
GameNetwork.RegisterHandler(MyNetworkHeaders.ExampleHeader1, (MyData myData, Client client) =>
{
    // read data from MyData
});
```

或通过方法获取：

```csharp
GameNetwork.RegisterHandler(MyNetworkHeaders.ExampleHeader1, MyHandler);
```

```csharp
public void MyHandler(MyData myData, Client client)
{
    // read data from MyData
}
```

### Broadcast

```cs
void Broadcast<TEnum, TData>(TEnum header, TData data) where TEnum : Enum where TData : INetSerializableStruct
```

*仅在服务端可用。*

向所有已连接的客户端发送数据。

| 类型参数 | 描述                                                                             |
| -------- | -------------------------------------------------------------------------------- |
| `TEnum`  | 通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册的枚举类型。 |
| `TData`  | 要序列化并发送的、实现 `INetSerializableStruct` 的结构。                         |

| 参数     | 类型    | 描述                     |
| -------- | ------- | ------------------------ |
| `header` | `TEnum` | 用于标识数据的网络标头。 |
| `data`   | `TData` | 要发送的数据。           |

| 异常                        | 条件                                                                                   |
| --------------------------- | -------------------------------------------------------------------------------------- |
| `InvalidOperationException` | 给定的枚举标头未通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册。 |

**备注**

客户端需要为该枚举标头注册处理程序才能接收数据。

**示例**

```csharp
[NetworkSerialize]
public readonly record struct MyData(int Foo) : INetSerializableStruct;
```

```csharp
GameNetwork.Broadcast(MyNetworkHeaders.ExampleHeader1, new MyData(42));
```

### SendToClient

```cs
void SendToClient<TEnum, TData>(
    Client client,
    TEnum header,
    TData data) where TEnum : Enum where TData : INetSerializableStruct
```

*仅在服务端可用。*

向特定客户端发送数据。

| 类型参数 | 描述                                                                             |
| -------- | -------------------------------------------------------------------------------- |
| `TEnum`  | 通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册的枚举类型。 |
| `TData`  | 要序列化并发送的、实现 `INetSerializableStruct` 的结构。                         |

| 参数     | 类型     | 描述                     |
| -------- | -------- | ------------------------ |
| `client` | `Client` | 要发送数据的客户端。     |
| `header` | `TEnum`  | 用于标识数据的网络标头。 |
| `data`   | `TData`  | 要发送的数据。           |

| 异常                        | 条件                                                                                   |
| --------------------------- | -------------------------------------------------------------------------------------- |
| `InvalidOperationException` | 给定的枚举标头未通过 [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders) 注册。 |

**备注**

客户端需要为该枚举标头注册处理程序才能接收数据。

**示例**

```csharp
[NetworkSerialize]
public readonly record struct MyRequest(int Foo) : INetSerializableStruct;

[NetworkSerialize]
public readonly record struct MyResponse(int Bar) : INetSerializableStruct;
```

在网络处理程序中响应客户端：

```csharp
GameNetwork.RegisterHandler(MyNetworkHeaders.ExampleHeader1, (MyRequest request, Client client) =>
{
    MyResponse response = new(request.Foo * 2);
    GameNetwork.SendToClient(client, MyNetworkHeaders.ExampleHeader2, response);
});
```

## 相关类型 {#related-types}

### ClientNetworkHandlerDelegate

```cs
public delegate void ClientNetworkHandlerDelegate<in T>(T data) where T : INetSerializableStruct
```

客户端侧网络处理程序的委托。

| 参数   | 类型 | 描述                   |
| ------ | ---- | ---------------------- |
| `data` | `T`  | 从服务端接收到的数据。 |

### ServerNetworkHandlerDelegate

```cs
public delegate void ServerNetworkHandlerDelegate<in T>(
    T data,
    Client client) where T : INetSerializableStruct
```

服务端侧网络处理程序的委托。

| 参数     | 类型     | 描述                   |
| -------- | -------- | ---------------------- |
| `data`   | `T`      | 从客户端接收到的数据。 |
| `client` | `Client` | 发送数据的客户端。     |

### EntityEventClientReadDelegate

```cs
public delegate void EntityEventClientReadDelegate<in TNetSerializable>(
    TNetSerializable entity,
    IReadMessage msg,
    float sendingTime) where TNetSerializable : INetSerializable
```

### EntityEventServerReadDelegate

```cs
public delegate void EntityEventServerReadDelegate<in TNetSerializable>(
    TNetSerializable entity,
    IReadMessage msg,
    Client client) where TNetSerializable : INetSerializable
```

### EntityEventClientWriteDelegate

```cs
public delegate void EntityEventClientWriteDelegate<in TNetSerializable>(
    TNetSerializable entity,
    IWriteMessage msg,
    NetEntityEvent.IData? extraData) where TNetSerializable : INetSerializable
```

### EntityEventServerWriteDelegate

```cs
public delegate void EntityEventServerWriteDelegate<in TNetSerializable>(
    TNetSerializable entity,
    IWriteMessage msg,
    Client client,
    NetEntityEvent.IData? extraData) where TNetSerializable : INetSerializable
```

### ICustomSerializable

```cs
public interface ICustomSerializable<in T> where T : IClientSerializable, IServerSerializable
```

用于为实体实现双向序列化的接口，可通过 [`IGameNetwork.RegisterCustomEntityEventHandler<TSerializable>`](IGameNetwork.md#registercustomentityeventhandler) 注册。

#### ClientWrite

```cs
void ClientWrite(T entity, IWriteMessage msg, NetEntityEvent.IData? extraData)
```

*仅在客户端可用。*

#### ClientRead

```cs
void ClientRead(T entity, IReadMessage msg, float sendingTime)
```

*仅在客户端可用。*

#### ServerWrite

```cs
void ServerWrite(T entity, IWriteMessage msg, Client client, NetEntityEvent.IData? extraData)
```

*仅在服务端可用。*

#### ServerRead

```cs
void ServerRead(T entity, IReadMessage msg, Client client)
```

*仅在服务端可用。*

### NetworkHandlerAttribute

```cs
public class NetworkHandlerAttribute<T>
```

用于为网络处理程序方法分配标头的特性。

**示例**

```csharp
[NetworkHandler<MyNetworkHeaders>(MyNetworkHeaders.ExampleHeader1)]
public static void ExampleHandler1(MyData data) { }
```
