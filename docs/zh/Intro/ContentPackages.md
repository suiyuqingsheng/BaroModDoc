---
lang: zh
title: "内容包"
---
# 内容包 {#content-packages}

内容包是定义 Barotrauma 中各种事物诸多属性的文件集合，其中包括 [物品](../ContentTypes/Item.md)、[结构](../ContentTypes/Structure.md)、[怪物](../ContentTypes/Character.md)、[随机事件](../ContentTypes/RandomEvents.md)、[关卡生成参数](../ContentTypes/LevelGenerationParameters.md)、[职业](../ContentTypes/Jobs.md) 等等。你可以在 [内容类型](ContentTypes.md) 页面查看内容包所定义内容的完整列表。

默认情况下，游戏使用一个名为“Vanilla”的内容包。其他任何内容包都可以视为对游戏内容的修改，也就是“模组”。

内容包主要由一种名为 XML 格式的文本文件以及所需的贴图和声音组成。如果你以前从未接触过 XML 格式，别担心——尽管它乍看可能有些吓人，但这种格式其实相当简单。详情请参阅 [XML](XML.md) 页面。

你正在编辑的任何内容包都应该位于游戏文件中的 `LocalMods` 目录下的某个文件夹中。要找到游戏文件，请在 Steam 库中右键点击 Barotrauma，然后进入 `管理 > 浏览本地文件`：
![](../../Intro/img/BrowseLocalFiles.png)

## 文件列表 {#file-list}

文件列表是每个内容包不可或缺的一部分；它让游戏知道要加载哪些其他 XML 文件以及每个文件的作用。对于任何给定的模组，其文件名始终为 `filelist.xml`。[潜艇](../Editors/SubmarineEditor.md) 和 [角色](../Editors/CharacterEditor.md) 编辑器会为你的每个创作生成一个基本的文件列表。

内容包的根元素具有以下属性：
- `name`：此内容包的名称，玩家在游戏中看到的名称。
- `modversion`：模组的版本号。通常，每次向创意工坊发布新版本模组时这个版本号会递增。目前，它只是给模组制作者的一个提示，用来检查正在使用的是模组的哪个版本。
- `gameversion`：此模组最后一次更新所对应的游戏版本号。游戏可能会用它在检测是否需要为向后兼容而修改模组。
- `corepackage`：此内容包是否为“核心”内容包，详见 [单独的一节](#core-packages)。

这个根元素随后为每个需要加载的内容 XML 文件包含一个子元素。每个子元素的名称必须是 [内容类型](ContentTypes.md) 页面中列出的内容类型之一。

下面的示例由一个定义 [物品文件](../ContentTypes/Item.md) 的文件组成。

```xml
<contentpackage name="Alien Wrench" modversion="1.0.0" gameversion="0.17.8.0" corepackage="false">
    <Item file="%ModDir%/alienwrench.xml" />
</contentpackage>
```

### 核心内容包 {#core-packages}

如果你不是进阶模组制作者，可能不需要阅读这一节。

大多数模组通常不是核心内容包，而是在 Vanilla 内容包（即游戏的默认内容）基础上添加或修改内容。

核心内容包是包含让游戏运行所需的全部文件的内容包，而不仅仅是在另一个内容包之上额外添加一些文件。同一时间只能选择一个核心内容包。

这种内容包适用于那些极其彻底、需要直接禁用原版游戏内容的模组。通常你不会想用这种方式，因为 [覆盖](Overrides.md) 通常已经足够，而且随着我们更新加入更多必需文件，核心模组很可能会失效。
