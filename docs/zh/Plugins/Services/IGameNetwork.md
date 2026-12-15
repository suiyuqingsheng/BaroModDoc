---
lang: zh
title: "IGameNetwork"
---

# IGameNetwork

```cs
public interface IGameNetwork : IPluginService
```

Provides a service to allow client and server side network communication in multiplayer.

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IGameNetwork GameNetwork = PluginServiceProvider.GetService<IGameNetwork>();
```

## 成员 {#members}

| Member                                                                             | 描述                                                                                                                                                                                                                            |
| ---------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [`RegisterNetworkHeaders<TEnum>()`](#registernetworkheaders)                       | Registers the header enum to be used for network communication.                                                                                                                                                                 |
| [`RegisterAllStaticHandlers()`](#registerallstatichandlers)                        | Will scan the entire assembly for static methods with the `NetworkHandlerAttribute<T>` attribute and register them as network handlers.                                                                                         |
| [`RegisterHandlers<T>()`](#registerhandlers)                                       | Will scan the object instance for methods with the `NetworkHandlerAttribute<T>` attribute and register them as network handlers.                                                                                                |
| [`CreateEntityEvent<TSerializable>()`](#createentityevent)                         | Creates a network event for an entity. Write and read methods for the entity event must be registered via the respective EntityClientWrite, EntityClientRead, EntityServerWrite and EntityServerRead methods in this interface. |
| [`CreateVanillaEntityEvent<TSerializable>()`](#createvanillaentityevent)           | Creates a network event using the vanilla entity write and read methods. Useful for example if you are editing a state of a vanilla entity that doesn't automatically create entity events.                                     |
| [`RegisterCustomEntityEventHandler<TEntity>()`](#registercustomentityeventhandler) | Registers ClientWrite, ClientRead, ServerWrite and ServerRead entity event handlers for a specific entity.                                                                                                                      |
| [`RegisterEntityClientWrite<TSerializable>()`](#registerentityclientwrite)         | Registers a client side event write handler for an entity.                                                                                                                                                                      |
| [`RegisterEntityClientRead<TSerializable>()`](#registerentityclientread)           | Registers a client side event read handler for an entity.                                                                                                                                                                       |
| [`RegisterHandler<TEnum, TData>()`](#registerhandler)                              | Manually register a client side handler for a specific network header.                                                                                                                                                          |
| [`Send<TEnum, TData>()`](#send)                                                    | Sends data to the server.                                                                                                                                                                                                       |
| [`RegisterEntityServerWrite<TSerializable>()`](#registerentityserverwrite)         | Registers a server side event write handler for an entity.                                                                                                                                                                      |
| [`RegisterEntityServerRead<TSerializable>()`](#registerentityserverread)           | Registers a server side event read handler for an entity.                                                                                                                                                                       |
| [`RegisterHandler<TEnum, TData>()`](#registerhandler-1)                            | Manually register a server side handler for a specific network header.                                                                                                                                                          |
| [`Broadcast<TEnum, TData>()`](#broadcast)                                          | Sends data to all connected clients.                                                                                                                                                                                            |
| [`SendToClient<TEnum, TData>()`](#sendtoclient)                                    | Sends data to a specific client.                                                                                                                                                                                                |

## 方法 {#methods}

### RegisterNetworkHeaders

```cs
void RegisterNetworkHeaders<TEnum>() where TEnum : Enum
```

Registers the header enum to be used for network communication.

| 类型参数 | 描述                   |
| -------- | ---------------------- |
| `TEnum`  | Enum type to register. |

| 异常                        | 条件                                             |
| --------------------------- | ------------------------------------------------ |
| `InvalidOperationException` | If an enum is already registered for the plugin. |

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

Will scan the entire assembly for static methods with the `NetworkHandlerAttribute<T>` attribute and register them as network handlers.

### RegisterHandlers

```cs
void RegisterHandlers<T>(T module)
```

Will scan the object instance for methods with the `NetworkHandlerAttribute<T>` attribute and register them as network handlers.

| 参数     | 类型 | 描述                                       |
| -------- | ---- | ------------------------------------------ |
| `module` | `T`  | Object instance to register handlers from. |

**示例**

Create a class that contains network handlers:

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

Static field:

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

Creates a network event for an entity. Write and read methods for the entity event must be registered via the respective EntityClientWrite, EntityClientRead, EntityServerWrite and EntityServerRead methods in this interface.

| 类型参数        | 描述                                         |
| --------------- | -------------------------------------------- |
| `TSerializable` | Entity type implementing `INetSerializable`. |

| 参数           | 类型                    | 描述                                                               |
| -------------- | ----------------------- | ------------------------------------------------------------------ |
| `serializable` | `TSerializable`         | Entity to create the event for.                                    |
| `data`         | `NetEntityEvent.IData?` | Extra data to pass to the entity event. Can be null if not needed. |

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

Creates a network event using the vanilla entity write and read methods. Useful for example if you are editing a state of a vanilla entity that doesn't automatically create entity events.

| 类型参数        | 描述                                         |
| --------------- | -------------------------------------------- |
| `TSerializable` | Entity type implementing `INetSerializable`. |

| 参数           | 类型                    | 描述                                                               |
| -------------- | ----------------------- | ------------------------------------------------------------------ |
| `serializable` | `TSerializable`         | Entity to create the event for.                                    |
| `data`         | `NetEntityEvent.IData?` | Extra data to pass to the entity event. Can be null if not needed. |

### RegisterCustomEntityEventHandler

```cs
void RegisterCustomEntityEventHandler<TEntity>(
    ICustomSerializable<TEntity> handler) where TEntity : IClientSerializable, IServerSerializable
```

Registers ClientWrite, ClientRead, ServerWrite and ServerRead entity event handlers for a specific entity.

| 类型参数  | 描述                                                                        |
| --------- | --------------------------------------------------------------------------- |
| `TEntity` | Entity that registers both `IClientSerializable` and `IServerSerializable`. |

| 参数      | 类型                           | 描述                                                                             |
| --------- | ------------------------------ | -------------------------------------------------------------------------------- |
| `handler` | `ICustomSerializable<TEntity>` | Instance of a custom entity event handler implementing `ICustomSerializable<T>`. |

**示例**

Client project:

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

Server project:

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

Register the handler in shared project:

```csharp
GameNetwork.RegisterCustomEntityEventHandler<Item>(new CustomItemHandler());
```

### RegisterEntityClientWrite

```cs
void RegisterEntityClientWrite<TSerializable>(
    EntityEventClientWriteDelegate<TSerializable> handler) where TSerializable : IClientSerializable
```

*仅在客户端可用。*

Registers a client side event write handler for an entity.

| 类型参数        | 描述                                                                               |
| --------------- | ---------------------------------------------------------------------------------- |
| `TSerializable` | Entity type implementing `IClientSerializable` we are registering the handler for. |

| 参数      | 类型                                            | 描述                                                        |
| --------- | ----------------------------------------------- | ----------------------------------------------------------- |
| `handler` | `EntityEventClientWriteDelegate<TSerializable>` | Method or delegate to call when an entity event is created. |

**备注**

The server must have corresponding ServerRead handler registered for the entity.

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

Registers a client side event read handler for an entity.

| 类型参数        | 描述                                                                               |
| --------------- | ---------------------------------------------------------------------------------- |
| `TSerializable` | Entity type implementing `IServerSerializable` we are registering the handler for. |

| 参数      | 类型                                           | 描述                                                         |
| --------- | ---------------------------------------------- | ------------------------------------------------------------ |
| `handler` | `EntityEventClientReadDelegate<TSerializable>` | Method or delegate to call when an entity event is received. |

**备注**

The server should have corresponding ServerWrite handler registered for the entity.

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

Manually register a client side handler for a specific network header.

| 类型参数 | 描述                                                                                    |
| -------- | --------------------------------------------------------------------------------------- |
| `TData`  | Struct implementing `INetSerializableStruct` to be deserialized from the received data. |
| `TEnum`  | Enum type registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders).    |

| 参数      | 类型                                  | 描述                                                    |
| --------- | ------------------------------------- | ------------------------------------------------------- |
| `header`  | `TEnum`                               | Header to register the handler for.                     |
| `handler` | `ClientNetworkHandlerDelegate<TData>` | Method or delegate to call when the header is received. |

| 异常                        | 条件                                                                                 |
| --------------------------- | ------------------------------------------------------------------------------------ |
| `InvalidOperationException` | A handler for the header is already registered or the enum header is not registered. |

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

Sends data to the server.

| 类型参数 | 描述                                                                                 |
| -------- | ------------------------------------------------------------------------------------ |
| `TData`  | Struct implementing `INetSerializableStruct` to be serialized and sent.              |
| `TEnum`  | Enum type registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders). |

| 参数     | 类型    | 描述                                 |
| -------- | ------- | ------------------------------------ |
| `header` | `TEnum` | Network header to identify the data. |
| `data`   | `TData` | Data to send.                        |

| 异常                        | 条件                                                                                                |
| --------------------------- | --------------------------------------------------------------------------------------------------- |
| `InvalidOperationException` | Given enum header is not registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders). |

**备注**

The server needs to have a handler registered for the enum header to receive the data.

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

Registers a server side event write handler for an entity.

| 类型参数        | 描述                                                                               |
| --------------- | ---------------------------------------------------------------------------------- |
| `TSerializable` | Entity type implementing `IServerSerializable` we are registering the handler for. |

| 参数      | 类型                                            | 描述                                                        |
| --------- | ----------------------------------------------- | ----------------------------------------------------------- |
| `handler` | `EntityEventServerWriteDelegate<TSerializable>` | Method or delegate to call when an entity event is created. |

**备注**

The client must have corresponding ClientRead handler registered for the entity.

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

Registers a server side event read handler for an entity.

| 类型参数        | 描述                                                                               |
| --------------- | ---------------------------------------------------------------------------------- |
| `TSerializable` | Entity type implementing `IClientSerializable` we are registering the handler for. |

| 参数      | 类型                                           | 描述                                                         |
| --------- | ---------------------------------------------- | ------------------------------------------------------------ |
| `handler` | `EntityEventServerReadDelegate<TSerializable>` | Method or delegate to call when an entity event is received. |

**备注**

The client should have corresponding ClientWrite handler registered for the entity.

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

Manually register a server side handler for a specific network header.

| 类型参数 | 描述                                                                                    |
| -------- | --------------------------------------------------------------------------------------- |
| `TData`  | Struct implementing `INetSerializableStruct` to be deserialized from the received data. |
| `TEnum`  | Enum type registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders).    |

| 参数      | 类型                                  | 描述                                                    |
| --------- | ------------------------------------- | ------------------------------------------------------- |
| `header`  | `TEnum`                               | Header to register the handler for.                     |
| `handler` | `ServerNetworkHandlerDelegate<TData>` | Method or delegate to call when the header is received. |

| 异常                        | 条件                                                                                 |
| --------------------------- | ------------------------------------------------------------------------------------ |
| `InvalidOperationException` | A handler for the header is already registered or the enum header is not registered. |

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

Sends data to all connected clients.

| 类型参数 | 描述                                                                                 |
| -------- | ------------------------------------------------------------------------------------ |
| `TEnum`  | Enum type registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders). |
| `TData`  | Struct implementing `INetSerializableStruct` to be serialized and sent.              |

| 参数     | 类型    | 描述                                 |
| -------- | ------- | ------------------------------------ |
| `header` | `TEnum` | Network header to identify the data. |
| `data`   | `TData` | Data to send.                        |

| 异常                        | 条件                                                                                                |
| --------------------------- | --------------------------------------------------------------------------------------------------- |
| `InvalidOperationException` | Given enum header is not registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders). |

**备注**

The client needs to have a handler registered for the enum header to receive the data.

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

Sends data to a specific client.

| 类型参数 | 描述                                                                                 |
| -------- | ------------------------------------------------------------------------------------ |
| `TEnum`  | Enum type registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders). |
| `TData`  | Struct implementing `INetSerializableStruct` to be serialized and sent.              |

| 参数     | 类型     | 描述                                 |
| -------- | -------- | ------------------------------------ |
| `client` | `Client` | Client to send the data to.          |
| `header` | `TEnum`  | Network header to identify the data. |
| `data`   | `TData`  | Data to send.                        |

| 异常                        | 条件                                                                                                |
| --------------------------- | --------------------------------------------------------------------------------------------------- |
| `InvalidOperationException` | Given enum header is not registered via [`RegisterNetworkHeaders<TEnum>`](#registernetworkheaders). |

**备注**

The client needs to have a handler registered for the enum header to receive the data.

**示例**

```csharp
[NetworkSerialize]
public readonly record struct MyRequest(int Foo) : INetSerializableStruct;

[NetworkSerialize]
public readonly record struct MyResponse(int Bar) : INetSerializableStruct;
```

Respond to client in a network handler:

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

Delegate for client side network handlers.

| 参数   | 类型 | 描述                           |
| ------ | ---- | ------------------------------ |
| `data` | `T`  | Data received from the server. |

### ServerNetworkHandlerDelegate

```cs
public delegate void ServerNetworkHandlerDelegate<in T>(
    T data,
    Client client) where T : INetSerializableStruct
```

Delegate for server side network handlers.

| 参数     | 类型     | 描述                           |
| -------- | -------- | ------------------------------ |
| `data`   | `T`      | Data received from the client. |
| `client` | `Client` | Client that sent the data.     |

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

Interface for implementing bidirectional serialization for entities to be registered via [`IGameNetwork.RegisterCustomEntityEventHandler<TSerializable>`](IGameNetwork.md#registercustomentityeventhandler).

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

Attribute to assign a header to a network handler method.

**示例**

```csharp
[NetworkHandler<MyNetworkHeaders>(MyNetworkHeaders.ExampleHeader1)]
public static void ExampleHandler1(MyData data) { }
```
