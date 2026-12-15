---
lang: zh
title: "IContentPackageRetrievalService"
---

# IContentPackageRetrievalService

```cs
public interface IContentPackageRetrievalService : IPluginService
```

Provides a way for plugins to get their own Content Package and check for dependencies.

## 备注 {#remarks}

The members are instance members. The examples assume an instance has been retrieved and stored, e.g.:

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

| Member                                          | 描述                                                                               |
| ----------------------------------------------- | ---------------------------------------------------------------------------------- |
| [`ContentPackage`](#contentpackage)             | Content Package that loaded your Plugin Assembly.                                  |
| [`IsDependencyPresent()`](#isdependencypresent) | Checks if a content package dependency is present using the dependency identifier. |

## 属性 {#properties}

### ContentPackage

```cs
ContentPackage ContentPackage { get; }
```

Content Package that loaded your Plugin Assembly.

## 方法 {#methods}

### IsDependencyPresent

```cs
bool IsDependencyPresent(Identifier dependencyIdentifier)
```

Checks if a content package dependency is present using the dependency identifier.
