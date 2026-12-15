---
lang: zh
title: "创建自定义物品组件"
---
# 创建自定义物品组件 {#creating-custom-item-components}

物品组件是物品的构建模块：`Door`、`Holdable` 或 `Reactor` 都是物品组件。插件可以用 C# 定义新的组件，并像内置组件一样在物品 XML 中使用。如果你还没有搭建插件项目，请参阅 [插件入门](GettingStarted.md)。

## 创建新的物品组件类 {#creating-a-new-item-component-class}

创建一个继承自 `ItemComponent` 的类，并提供一个接收 `(Item item, ContentXElement element)` 的构造函数：

```cs
using Barotrauma;
using Barotrauma.Items.Components;

namespace Examples;

public class ExampleItemComponent : ItemComponent
{
    [Serialize(1000f, IsPropertySaveable.No, "每帧施加到物体上的扭矩大小")]
    public float SpinForce { get; private set; }

    public ExampleItemComponent(Item item, ContentXElement element) : base(item, element)
    {
        IsActive = true;
    }

    public override void Update(float deltaTime, Camera cam)
    {
        if (item.body != null)
        {
            item.body.ApplyTorque(SpinForce * deltaTime);
        }
    }
}
```

有几点需要注意：

- **`IsActive`** 控制是否调用 `Update`。它默认为 `false`，因此如果你需要逐帧逻辑，请在构造函数中（或稍后需要组件开始工作时）将其设为 `true`。
- **`item`** 是拥有该组件的物品。例如，`item.body` 是物品的物理刚体，只有当物品的 XML 中包含 `<Body>` 元素时才存在。

### 属性与 XML 特性 {#properties-and-xml-attributes}

带有 `[Serialize]` 特性的属性可以在物品的 XML 中设置：

```cs
[Serialize(defaultValue, IsPropertySaveable.No, "描述")]
public float MyProperty { get; private set; }
```

`defaultValue` - 当 XML 中不存在该特性时使用的值。它也决定属性的类型。
`IsPropertySaveable` - 如果值应写入存档文件和潜艇文件则为 `Yes`，如果只来自 XML 预制体则为 `No`。
`description` - 属性的描述。

XML 特性名与属性名一致，因此上面的属性在物品组件 XML 中通过 `MyProperty="10"` 来设置。

### 重写行为 {#overriding-behavior}

`ItemComponent` 有许多虚方法可以重写，以响应物品发生的事情。

例如，`RemoveComponentSpecific` 在物品被移除时调用。用它来撤销组件在自身之外设置的任何东西，例如把自己加入某个列表或订阅某个事件：

```cs
private static readonly List<ExampleItemComponent> activeComponents = new();

public ExampleItemComponent(Item item, ContentXElement element) : base(item, element)
{
    IsActive = true;
    activeComponents.Add(this);
}

protected override void RemoveComponentSpecific()
{
    activeComponents.Remove(this);
}
```

你可以查看 ItemComponent 类中可重写的方法来了解更多内容。

## 注册组件 {#register-the-component}

游戏只识别已经注册过的组件类型。在插件的 `Init` 中获取 `IItemComponentRegistrar` 服务并注册该类：

```cs
public partial class Plugin : IBarotraumaPlugin
{
    public static readonly IItemComponentRegistrar ItemComponentRegistrar =
        PluginServiceProvider.GetService<IItemComponentRegistrar>();

    public void Init()
    {
        ItemComponentRegistrar.RegisterItemComponent<ExampleItemComponent>();
    }
}
```

已注册的组件会在插件卸载时自动注销。其他方法请参阅 [`IItemComponentRegistrar` 参考](Services/IItemComponentRegistrar.md)。


## 在物品中使用物品组件 {#using-the-item-component-in-an-item}

在物品的 XML 中，用类名作为元素名，并将属性设为特性：

```xml
<Items>
  <Item name="Example Item" identifier="exampleitem">
    <Sprite texture="Content/Items/OxygenGenerator/oxygengenerator.png" depth="0.3" sourcerect="848,16,143,143"/>
    <Body width="100" height="100" density="20" />
    <ExampleItemComponent SpinForce="10100.0" />
  </Item>
</Items>
```

确保该文件在插件的 `ContentPackageBuilder/filelist.xml` 中作为 `Item` 文件列出，如 [内容包](../Intro/ContentPackages.md) 中所述：

```xml
<Item file="%ModDir%/Content/ExampleItems.xml" />
```

在启用插件的情况下启动游戏并生成该物品（例如使用 `spawnitem exampleitem` 控制台命令）来试用它。

## 绘制与 UI {#drawing-and-ui}

绘制和 UI 只存在于客户端，因此请把这类代码放在 `#if CLIENT` 块中或 **ClientProject** 中。

### 在世界中绘制 {#drawing-in-the-world}

要在游戏世界中的物品上绘制内容，请实现 `IDrawableComponent`。`DrawSize` 是你绘制区域的大小，游戏用它来决定物品是否在屏幕上：

```cs
public class ExampleItemComponent : ItemComponent, IDrawableComponent
{
    // ...

#if CLIENT
    public Vector2 DrawSize => new Vector2(64, 64);

    public void Draw(SpriteBatch spriteBatch, bool editing, float itemDepth = -1, Color? overrideColor = null)
    {
        Vector2 pos = new Vector2(item.DrawPosition.X, -item.DrawPosition.Y);
        GUI.DrawRectangle(spriteBatch, pos - DrawSize / 2, DrawSize, Color.Red);
    }
#endif
}
```

世界坐标的 Y 轴向上，因此绘制时请记得翻转它。

### 物品界面 {#item-interfaces}

当角色选中物品时，或者当组件具有 `DrawHudWhenEquipped="true"` 且角色装备物品时，会显示物品的界面。要能被选中，组件需要 `CanBeSelected="true"`：

```xml
<ExampleItemComponent CanBeSelected="true">
  <GuiFrame relativesize="0.2,0.15" anchor="Center" style="ItemUI" />
</ExampleItemComponent>
```

`<GuiFrame>` 元素会创建组件的 `GuiFrame`，这是一个可以填充 UI 元素的窗口。通过重写 `CreateGUI` 来构建 UI：

```cs
public ExampleItemComponent(Item item, ContentXElement element) : base(item, element)
{
#if CLIENT
    CreateGUI();
#endif
}

#if CLIENT
public override bool RecreateGUIOnResolutionChange => true;

protected override void CreateGUI()
{
    if (GuiFrame == null) { return; }

    new GUITextBlock(new RectTransform(Vector2.One, GuiFrame.RectTransform), "Hello from the item!");
}
#endif
```

创建组件时游戏不会调用 `CreateGUI`，因此需要像原版组件那样在构造函数中自行调用它。将 `RecreateGUIOnResolutionChange` 设为 `true` 后，每当分辨率改变时游戏都会重新创建 `GuiFrame` 并再次调用 `CreateGUI`，使 UI 保持正确大小。

界面显示期间，游戏还会每帧调用以下方法，你可以重写它们：

- `UpdateHUDComponentSpecific(Character character, float deltaTime, Camera cam)` 用于更新 UI，例如刷新其中显示的某个值。
- `DrawHUD(SpriteBatch spriteBatch, Character character)` 用于直接在屏幕上绘制。

## 在多人游戏中同步组件 {#syncing-the-component-in-multiplayer}

组件属性不会自动同步。关于如何同步它们，请参阅网络页面上的 [物品组件](Networking.md#item-components)。
