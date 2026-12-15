---
lang: zh
title: "XML"
---
# XML {#xml}

Barotrauma 的大部分内容都定义在 [XML 文件](https://en.wikipedia.org/wiki/XML) 中。如果你以前从未接触过这些代码文件，它们可能看起来令人生畏，但即使你从未做过任何编程，它们其实也很容易理解。

XML 文件几乎可以用任何文本编辑器编辑，甚至记事本也行，但我们建议使用支持代码高亮并且能指出文件中错误的文本编辑器。例如，[Notepad++](https://notepad-plus-plus.org) 是一款免费、易用且支持 XML 代码高亮的软件。其他不错的选择还有 [Sublime Text](https://sublimetext.com) 和 [Visual Studio Code](https://code.visualstudio.com)。

XML 文件由元素组成，元素以开始标签和结束标签界定。在 Barotrauma 中，一个元素可以是一个物品。这样的元素可以像下面这样定义：

```xml
<Item>
</Item>
```

你可能已经想到，仅凭这些还不足以完整定义一个物品。

元素还可以有属性，属性通常会提供关于该元素的一些附加信息。例如：

```xml
<Item identifier="alienwrench" name="Alien Wrench" variantof="wrench" scale="0.2">
</Item>
```

元素还可以有子元素。接着上面的例子，我们可以添加一个名为 `Sprite` 的子元素，用来决定物品的外观：

```xml
<Item identifier="alienwrench" name="Alien Wrench" variantof="wrench" scale="0.2">
  <Sprite texture="%ModDir%/alienwrench.png" sourcerect="0,0,256,112" depth="0.55" origin="0.5,0.1" scale="0.1" />
</Item>
```

注意在这个例子中，`Sprite` 是自闭合元素。如果不需要定义任何子元素，你可以省略结束标签，只需在开始标签末尾用 `/>` 代替 `>` 即可。

文件顶部可以选择性地添加编码声明，通常长这样：
```xml
<?xml version="1.0" encoding="utf-8"?>
```

XML 还支持添加注释。注释是一段会被 Barotrauma 忽略的文本，可以用来提示周围的文本打算做什么。
```xml
<!-- This is what a comment looks like -->
<Item ...>
```

## Barotrauma 专用说明 {#barotrauma-specific-notes}

- 在 Barotrauma 中，所有 XML 文件都有以下约束：
  - 只能有一个根元素（不包括上面提到的编码声明）。根元素是文件中出现的第一个元素。之后的所有元素都必须是这个元素的子元素，从而形成一个完整的层级结构。换句话说，第一层不能有多个元素，但在层级结构的更低层有多个元素是完全可以的。
  - 一个元素的所有属性必须唯一。
- 在模组中引用其他文件时，游戏会把字符串 `%ModDir%` 解释为你的模组所在的目录。这是必需的，这样可以支持模组在通过 Steam 创意工坊安装或从服务器下载后被移动到不同目录。
- 要引用其他模组中的文件，可以使用形如 `%ModDir:[MOD NAME]%` 的字符串，其中 `[MOD NAME]` 替换为另一个模组的名称。
