---
lang: zh
title: "IItemComponentRegistrar"
---

# IItemComponentRegistrar

```cs
public interface IItemComponentRegistrar : IPluginService
```

提供用于注册可添加到物品的自定义 `ItemComponent` 实现的方法。

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IItemComponentRegistrar ItemComponentRegistrar = PluginServiceProvider.GetService<IItemComponentRegistrar>();
```

## 成员 {#members}

| Member                                                      | 描述                                            |
| ----------------------------------------------------------- | ----------------------------------------------- |
| [`RegisterItemComponent<T>()`](#registeritemcomponent)      | 注册一个自定义物品组件，使游戏能够识别它。      |
| [`RegisterItemComponents()`](#registeritemcomponents)       | 注册多个自定义物品组件，使游戏能够识别它们。    |
| [`RegisterAllItemComponents()`](#registerallitemcomponents) | 注册调用插件中所有继承 `ItemComponent` 的类型。 |
| [`AddItemComponentToItem()`](#additemcomponenttoitem)       | 将自定义物品组件添加到已存在的物品上。          |

## 方法 {#methods}

### RegisterItemComponent

```cs
void RegisterItemComponent<T>() where T : ItemComponent
```

注册一个自定义物品组件，使游戏能够识别它。

| 类型参数 | 描述                            |
| -------- | ------------------------------- |
| `T`      | 要注册的 `ItemComponent` 实现。 |

**示例**

MyItemComponent.cs：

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

注册多个自定义物品组件，使游戏能够识别它们。

| 参数    | 类型     | 描述                                      |
| ------- | -------- | ----------------------------------------- |
| `types` | `Type[]` | 要注册的继承 `ItemComponent` 的类型列表。 |

| 异常                | 条件                                 |
| ------------------- | ------------------------------------ |
| `ArgumentException` | 如果某个类型未继承 `ItemComponent`。 |

**示例**

MyItemComponent.cs：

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

注册调用插件中所有继承 `ItemComponent` 的类型。

**备注**

该方法会通过反射查找调用程序集中所有继承 `ItemComponent` 的类型，并使用 [`RegisterItemComponents`](#registeritemcomponents) 注册它们。

**示例**

插件初始化：

```csharp
ItemComponentRegistrar.RegisterAllItemComponents();
```

### AddItemComponentToItem

```cs
void AddItemComponentToItem(Identifier identifierOrTag, ContentXElement element)
```

将自定义物品组件添加到已存在的物品上。

| 参数              | 类型              | 描述                       |
| ----------------- | ----------------- | -------------------------- |
| `identifierOrTag` | `Identifier`      | 要添加组件的物品的标识符。 |
| `element`         | `ContentXElement` | 物品组件的初始预制体元素。 |

**示例**

插件初始化：

```csharp
ItemComponentRegistrar.AddItemComponentToItem("planter".ToIdentifier(), prefabElement);
```
