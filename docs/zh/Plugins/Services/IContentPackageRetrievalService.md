---
lang: zh
title: "IContentPackageRetrievalService"
---

# IContentPackageRetrievalService

```cs
public interface IContentPackageRetrievalService : IPluginService
```

为插件提供一种获取其自身内容包（Content Package）并检查依赖项的方式。

## 备注 {#remarks}

这些成员都是实例成员。示例假设已获取并保存了一个实例，例如：

```csharp
public static readonly IContentPackageRetrievalService ContentPackageRetrieval = PluginServiceProvider.GetService<IContentPackageRetrievalService>();
```

## 示例 {#example}

```xml
<ContentPackage name="foobar">
  <Dependency identifier="examplemod" Names="ExampleMod" />
</ContentPackage>
```

```csharp
ContentPackage contentPackage = ContentPackageRetrieval.ContentPackage;
```

```csharp
if (ContentPackageRetrieval.IsDependencyPresent("examplemod"))
{
    // Do something
}
```

## 成员 {#members}

| Member                                          | 描述                                         |
| ----------------------------------------------- | -------------------------------------------- |
| [`ContentPackage`](#contentpackage)             | 加载了你的插件程序集的内容包。               |
| [`IsDependencyPresent()`](#isdependencypresent) | 使用依赖标识符检查某个内容包依赖项是否存在。 |

## 属性 {#properties}

### ContentPackage

```cs
ContentPackage ContentPackage { get; }
```

加载了你的插件程序集的内容包。

## 方法 {#methods}

### IsDependencyPresent

```cs
bool IsDependencyPresent(Identifier dependencyIdentifier)
```

使用依赖标识符检查某个内容包依赖项是否存在。
