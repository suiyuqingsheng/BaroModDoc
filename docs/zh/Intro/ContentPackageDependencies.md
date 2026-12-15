---
lang: zh
title: "内容包依赖"
---
# 内容包依赖 {#content-package-dependencies}

一个 [内容包](ContentPackages.md) 可以声明它依赖于其他内容包。依赖关系告诉游戏三件事：

- 你的模组需要（或可以利用）哪些其他模组，以便在它们缺失时拒绝启用你的模组或向玩家发出警告，
- 你的模组在模组列表中需要相对于它们放在什么位置，
- 你的模组可以引用哪些其他模组的文件，以及你的模组中哪些部分只应在启用某个模组时才加载。

只要你的模组 [覆盖](Overrides.md) 或扩展了另一个模组或 DLC 的内容，或者引用了它的文件，就应该声明依赖。

## 声明依赖 {#declaring-a-dependency}

依赖是内容包文件列表中的 `Dependency` 元素，与列出内容文件的元素放在一起：

```xml
<contentpackage name="Alien Wrench Expansion" modversion="1.0.0">
    <Dependency identifier="alienwrench"
                names="Alien Wrench"
                ids="1234567890"
                isoptional="false"
                order="Above" />
    <Item file="%ModDir%/expansion.xml" />
</contentpackage>
```

| 属性 | 描述 |
|-----------|-------------|
| `identifier` | 你为依赖项选择的一个名字，只在你自己的包内部使用。[文件组](#loading-files-conditionally) 和 [`%ModDir:...%` 路径](#referring-to-files-in-a-dependency) 通过它来引用该依赖。 |
| `names` | 内容包名称的逗号分隔列表。 |
| `ids` | 内容包 ID 的逗号分隔列表。对于 Steam 创意工坊模组，这是创意工坊物品 ID，即模组创意工坊 URL 末尾的数字。 |
| `steamappids` | Steam 应用 ID 的逗号分隔列表。当依赖项是 DLC 时使用。 |
| `isoptional` | 若为 true，依赖缺失时游戏不会报错。默认为 false。 |
| `order` | 你的包希望在模组列表中相对于依赖项的位置：`None`（默认）、`Above` 或 `Below`。详见 [加载顺序](#load-order)。 |

### 依赖的匹配方式 {#how-a-dependency-is-matched}

当你列出的名称、ID 或应用 ID 中 **任意一项** 与某个已启用的包匹配时，就认为该依赖存在。一个包可以通过它的名称（或其别名之一）、创意工坊 ID，或者对于 DLC 来说其 Steam 应用 ID 来匹配。

你可以列出多个，这在某个模组以不同的名称或 ID 重新发布或被 fork 时很有用，两种版本中的任意一个都能满足依赖：`names="Alien Wrench,Alien Wrench Fork"`。

只有已启用的包才算数。已安装但被禁用的模组不满足依赖。

核心内容包不能有依赖。如果核心内容包包含依赖，游戏会报告错误。

## 缺失的依赖 {#missing-dependencies}

如果某个 **必需** 依赖（即非可选的依赖）未启用，游戏会拒绝启用你的内容包并提示玩家启用缺失的模组，这样玩家就不会面对一个损坏的模组。

**可选** 依赖永远不会导致错误。当你的模组可以独立工作、只有部分额外内容需要在另一个模组也启用时才加载时，它可以和 [文件组](#loading-files-conditionally) 一起使用。

## 加载顺序 {#load-order}

模组列表中的模组从列表底部向上加载，因此位置 **越靠上** 的模组加载得越晚，优先级越高。这对 [覆盖](Overrides.md) 很重要，因为只有当执行覆盖的模组位于定义内容的模组上方时，覆盖才会生效。

`order` 属性让你的内容包声明它需要相对于依赖项处于什么位置：

| `order` | 含义 |
|---------|---------|
| `None` | 顺序无所谓。 |
| `Above` | 你的内容包必须放在列表中依赖项的 **上方**。它在依赖项之后加载，因此可以覆盖和扩展其内容。对于大多数基于另一个模组构建的模组，这是你想要的选择。 |
| `Below` | 你的内容包必须放在依赖项的 **下方**。它在依赖项之前加载，因此依赖项的内容优先于你的内容。 |

游戏可以替你应用这些约束。当已安装模组标签页中的 **自动排序模组列表** 选项开启时（默认开启），每次应用模组列表，游戏都会重新排列已启用的模组以满足所有 `order` 要求。

如果无法满足全部约束，例如两个模组都要求位于对方上方，游戏就无法重新排列列表，并会在控制台输出关于循环依赖的错误。如果关闭了自动排序，位置放错的模组会在模组列表中以黄色高亮显示。

可选依赖也参与排序。只有在该依赖存在时才会强制执行顺序。

## 引用依赖中的文件 {#referring-to-files-in-a-dependency}

在文件路径中，`%ModDir%` 是文件所在内容包的文件夹，`%ModDir:name%` 是另一个内容包的文件夹，这让你可以直接使用依赖中的贴图或其他文件，而不必把它复制到自己的模组中：

```xml
<Sprite texture="%ModDir:alienwrench%/Textures/wrench.png" sourcerect="0,0,64,64" />
```

名称可以是你某个依赖的 `identifier`，这是推荐的方式，因为即使模组被重命名或 fork 它仍然有效。它也可以是内容包的名称或创意工坊 ID。如果游戏找不到该内容包，在使用该路径时会抛出错误，因此只应对你已声明为必需依赖的内容包使用这种写法，或者在你确定该内容包已启用时使用。

## 按条件加载文件 {#loading-files-conditionally}

默认情况下，文件列表中列出的每个文件都会被加载。`FileGroup` 只在满足关于依赖的某个条件时才加载一组文件，可选依赖正是通过这种方式来添加额外内容：

```xml
<contentpackage name="Alien Wrench Expansion" modversion="1.0.0">
    <Dependency identifier="alienwrench" names="Alien Wrench" isoptional="true" order="Above" />
    <Item file="%ModDir%/expansion.xml" />

    <FileGroup>
        <Conditional dependencies="alienwrench" operator="and" />
        <Item file="%ModDir%/alienwrench_patch.xml" />
    </FileGroup>
</contentpackage>
```

不在任何 `FileGroup` 中的文件总是会被加载。这个组中的文件只在标识符为 `alienwrench` 的依赖存在时才加载。

`Conditional` 具有以下属性：

| 属性 | 描述 |
|-----------|-------------|
| `dependencies` | 依赖标识符的逗号分隔列表，**不是** 内容包名称。依赖存在时即算满足。若要要求某个依赖 *不存在*，在其标识符前加上 `ne` 和一个空格：`dependencies="ne alienwrench"`。 |
| `operator` | `Or`（默认）：列出的依赖中 **任意一个** 匹配时条件即满足。`And`：只有 **全部** 匹配时条件才满足。 |

如果一个组有多个 `Conditional` 元素，则必须全部满足。

这两个方向都可以使用，例如为模组存在时设置一个组，再为同一内容在模组不存在时设置一个带 `ne` 的组：

```xml
<FileGroup>
    <Conditional dependencies="alienwrench" />
    <Item file="%ModDir%/with_alienwrench.xml" />
</FileGroup>
<FileGroup>
    <Conditional dependencies="ne alienwrench" />
    <Item file="%ModDir%/without_alienwrench.xml" />
</FileGroup>
```

要让条件文件组正常工作，必须用匹配的 `identifier` 声明该依赖，并且通常应设为 `isoptional="true"`，否则没有该依赖时内容包就无法启用，另一个组也就永远不会被加载。

## 提示 {#tips}

- 对于覆盖或修补另一个模组内容的模组，使用 `order="Above"`。
- 当依赖来自创意工坊时，优先使用创意工坊的 `ids` 而不是 `names`，因为名称可能被作者更改。两者同时使用也没问题。
- 如果缺少某个依赖你的模组仍然有意义，就把它标记为可选，并对需要它的部分使用 [文件组](#loading-files-conditionally)。
