---
lang: zh
title: "IItemComponentRegistrar"
---

# IItemComponentRegistrar

```cs
public interface IItemComponentRegistrar : IPluginService
```

Provides methods for registering custom implementations of `ItemComponent` that can be added to items.

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IItemComponentRegistrar ItemComponentRegistrar = PluginServiceProvider.GetService<IItemComponentRegistrar>();
```

## 成员 {#members}

| Member                                                      | 描述                                                                    |
| ----------------------------------------------------------- | ----------------------------------------------------------------------- |
| [`RegisterItemComponent<T>()`](#registeritemcomponent)      | Registers a custom item component to be recognized by the game.         |
| [`RegisterItemComponents()`](#registeritemcomponents)       | Registers multiple custom item components to be recognized by the game. |
| [`RegisterAllItemComponents()`](#registerallitemcomponents) | Registers all types in the calling plugin that inherit `ItemComponent`. |
| [`AddItemComponentToItem()`](#additemcomponenttoitem)       | Adds a custom item component to an already existing item.               |

## 方法 {#methods}

### RegisterItemComponent

```cs
void RegisterItemComponent<T>() where T : ItemComponent
```

Registers a custom item component to be recognized by the game.

| 类型参数 | 描述                                           |
| -------- | ---------------------------------------------- |
| `T`      | Implementation of `ItemComponent` to register. |

**示例**

MyItemComponent.cs:

```csharp
public class MyItemComponent(Item item, ContentXElement element) : ItemComponent(item, element)
{
    [Serialize(0, IsPropertySaveable.Yes, description: "My custom property")]
    public int MyProperty { get; set; }
}
```

插件初始化：

```csharp
ItemComponentRegistrar.RegisterItemComponent<MyItemComponent>();
```

### RegisterItemComponents

```cs
void RegisterItemComponents(params Type[] types)
```

Registers multiple custom item components to be recognized by the game.

| 参数    | 类型     | 描述                                                  |
| ------- | -------- | ----------------------------------------------------- |
| `types` | `Type[]` | list of types inheriting `ItemComponent` to register. |

| 异常                | 条件                                        |
| ------------------- | ------------------------------------------- |
| `ArgumentException` | if a type does not inherit `ItemComponent`. |

**示例**

MyItemComponent.cs:

```csharp
public class MyItemComponent(Item item, ContentXElement element) : ItemComponent(item, element)
{
    [Serialize("", IsPropertySaveable.Yes, description: "My custom property")]
    public int MyProperty { get; set; }
}

public class AnotherItemComponent(Item item, ContentXElement element) : ItemComponent(item, element)
{
    [Serialize("", IsPropertySaveable.Yes, description: "Another custom property")]
    public string AnotherProperty { get; set; }
}
```

插件初始化：

```csharp
ItemComponentRegistrar.RegisterItemComponents(typeof(MyItemComponent), typeof(AnotherItemComponent));
```

### RegisterAllItemComponents

```cs
void RegisterAllItemComponents()
```

Registers all types in the calling plugin that inherit `ItemComponent`.

**备注**

The method will find all types in the calling assembly that inherit `ItemComponent` via reflection and register them using [`RegisterItemComponents`](#registeritemcomponents).

**示例**

插件初始化：

```csharp
ItemComponentRegistrar.RegisterAllItemComponents();
```

### AddItemComponentToItem

```cs
void AddItemComponentToItem(Identifier identifierOrTag, ContentXElement element)
```

Adds a custom item component to an already existing item.

| 参数              | 类型              | 描述                                              |
| ----------------- | ----------------- | ------------------------------------------------- |
| `identifierOrTag` | `Identifier`      | Identifier of the item to add the component to.   |
| `element`         | `ContentXElement` | The initial prefab element of the item component. |

**示例**

插件初始化：

```csharp
ItemComponentRegistrar.AddItemComponentToItem("planter".ToIdentifier(), prefabElement);
```
