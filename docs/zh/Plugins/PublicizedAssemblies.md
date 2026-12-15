---
lang: zh
title: "公开化程序集"
---
# 公开化程序集 {#publicized-assemblies}

默认情况下，你的插件是针对游戏的普通程序集编译的，因此只能使用游戏中的 `public` 成员。插件模板也可以改为针对游戏程序集的“公开化”副本进行编译，其中非公开成员（`private`、`protected` 和 `internal`）都被变为公开，这样使用它们的代码就能通过编译。

只有在 [插件服务](Services/Services.md) 和 [Harmony](Services/IHarmonyProvider.md) 无法满足你的需求时才这样做。非公开成员本来就不是供模组使用的，因此它们可能在任何游戏更新中无警告地改变或消失，使用它们的代码比坚持使用公共 API 的代码更容易失效。

要启用此功能，请在 `BuildData.props` 中将 `UsePublicizedAssemblies` 设为 `true`：

```xml
<UsePublicizedAssemblies>true</UsePublicizedAssemblies>
```

这会让项目引用 `Barotrauma.ReferenceAssemblies.Vanilla.Publicized` 包，而不是 `Barotrauma.ReferenceAssemblies.Vanilla`。

## 在运行时允许访问 {#allowing-the-access-at-runtime}

除了启用该标志外，你还需要告诉 .NET 你的插件被允许访问游戏程序集中的这些非公开成员。为此，请在 **SharedProject** 的任意文件中，为游戏的三个程序集各添加一个程序集级的 `IgnoresAccessChecksTo` 属性，例如放在 `Plugin.cs` 的命名空间上方：

```cs
using System.Runtime.CompilerServices;

[assembly: IgnoresAccessChecksTo("BarotraumaCore")]
[assembly: IgnoresAccessChecksTo("Barotrauma")]
[assembly: IgnoresAccessChecksTo("DedicatedServer")]
```
