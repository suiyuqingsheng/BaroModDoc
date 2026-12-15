---
lang: zh
title: "IContentFileRegistrar"
---

# IContentFileRegistrar

```cs
public interface IContentFileRegistrar : IPluginService
```

允许在模组中注册自定义 XML 内容的接口。

## 备注 {#remarks}

这些方法都是实例方法。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IContentFileRegistrar ContentFileRegistrar = PluginServiceProvider.GetService<IContentFileRegistrar>();
```

## 成员 {#members}

| Member                                             | 描述                                                                                                                                     |
| -------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| [`RegisterContentFile<T>()`](#registercontentfile) | 注册一种内容文件类型，使游戏能够识别它。该类的名称应为 "%NAME%File"，其中 %NAME% 是内容类型的名称，并且最好继承 `GenericPrefabFile<T>`。 |

## 方法 {#methods}

### RegisterContentFile

```cs
void RegisterContentFile<T>() where T : ContentFile
```

注册一种内容文件类型，使游戏能够识别它。该类的名称应为 "%NAME%File"，其中 %NAME% 是内容类型的名称，并且最好继承 `GenericPrefabFile<T>`。

| 类型参数 | 描述                          |
| -------- | ----------------------------- |
| `T`      | 要注册的 `ContentFile` 实现。 |

**示例**

由于类名，Barotrauma 会将该示例内容类型识别为 "MyContent"；由于该特性，也可以将其识别为 "FooBar"。<br/><br/> 内容文件实现负责解析 filelist.xml 中定义的 XML 文档，并将找到的元素传递给预制体类。

```csharp
[Barotrauma.AlternativeContentTypeNames("FooBar")]
public class MyContentFile : Barotrauma.GenericPrefabFile<MyPrefab>
{
    public MyContentFile(ContentPackage contentPackage, ContentPath path) : base(contentPackage, path) { }
    protected override bool MatchesSingular(Identifier identifier) => identifier == "MyPrefab";
    protected override bool MatchesPlural(Identifier identifier) => identifier == "MyPrefabs";
    protected override MyPrefab CreatePrefab(ContentXElement element) => new(this, element);
    protected override PrefabCollection<MyPrefab> Prefabs => MyPrefab.Prefabs;
}
```

<br/> 为内容文件中找到的每个匹配的 XML 元素创建一个预制体类的实例。

```csharp
public class MyPrefab : Barotrauma.Prefab
{
    public static readonly PrefabCollection<MyPrefab> Prefabs = new();
    public int MyProperty { get; set; }
    public MyPrefab(ContentFile file, ContentXElement element) : base(file, element.GetAttributeIdentifier("identifier", Identifier.Empty))
    {
        MyProperty = element.GetAttributeInt("myproperty", 0);
    }
    public override void Dispose() { }
}
```

<br/>插件初始化：

```csharp
ContentFileRegistrar.RegisterContentFile<MyContentFile>();
```
