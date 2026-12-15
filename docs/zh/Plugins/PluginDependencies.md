---
lang: zh
title: "插件依赖"
---
# 插件依赖 {#plugin-dependencies}

插件可以使用另一个模组的插件代码，例如调用它的方法或使用它的类型。本页介绍如何完成这样的配置。

## 声明依赖 {#declaring-the-dependency}

首先，在你的模组的 `ContentPackageBuilder/filelist.xml` 中声明对另一个模组的 [内容包依赖](../Intro/ContentPackageDependencies.md)：

```xml
<ContentPackage name="%ModName%">
  <Dependency identifier="othermod" names="Other Mod" ids="1234567890" order="Above" />
  <PluginInfo file="%ModDir%/PluginInfo.xml" />
</ContentPackage>
```

这是必需的。每个插件是单独加载的，只有你的内容包依赖另一个插件时，游戏才允许你的插件使用那个插件的程序集。

使用 `order="Above"`，让你的模组在模组列表中位于另一个模组的上方。模组从列表底部向上加载，因此这能确保另一个插件在你的插件加载时已经被加载。

## 引用另一个插件 {#referencing-the-other-plugin}

要在代码中使用另一个插件的类型，请在项目中引用它的程序集。插件的客户端和服务端构建是两个独立的程序集（`<ModName>Client.dll` 和 `<ModName>Server.dll`），因此需要同时添加到 `ClientProject/ClientItems.props` 和 `ServerProject/ServerItems.props`，并分别指向对应的构建：

```xml
<!-- ClientProject/ClientItems.props -->
<ItemGroup>
  <Reference Include="OtherModClient">
    <HintPath>$(ModDeployDir)\OtherMod\$(PlatformName)\Client\OtherModClient.dll</HintPath>
    <Private>false</Private>
  </Reference>
</ItemGroup>
```

```xml
<!-- ServerProject/ServerItems.props -->
<ItemGroup>
  <Reference Include="OtherModServer">
    <HintPath>$(ModDeployDir)\OtherMod\$(PlatformName)\Server\OtherModServer.dll</HintPath>
    <Private>false</Private>
  </Reference>
</ItemGroup>
```

上面的路径假设另一个模组使用了插件模板的文件夹结构，并且安装在你的 `LocalMods` 中。请务必将其调整为实际存放程序集的位置。

`<Private>false</Private>` 可防止另一个插件的程序集被复制到你的模组文件中。不要把它的副本随你的模组一起发布，否则游戏会加载你自己的副本，从而导致问题。

## 可选依赖 {#optional-dependencies}

如果另一个模组是可选依赖，你的插件必须在该模组缺失时仍能正常工作。在使用它之前，可以通过 [`IContentPackageRetrievalService`](Services/IContentPackageRetrievalService.md) 进行检查：

```cs
public void Init()
{
    if (ContentPackageRetrieval.IsDependencyPresent("othermod"))
    {
        OtherModIntegration.Init();
    }
}
```
