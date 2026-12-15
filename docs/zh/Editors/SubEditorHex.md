---
lang: zh
title: "深入探索潜艇编辑器"
has_toc: true
---
# 深入探索潜艇编辑器 {#diving-deeper-into-the-sub-editor}

*作者：3e849f2e5c*

## 你是谁，你想干什么，为什么你的名字看起来像我的 WiFi 密码？ {#who-are-you-what-do-you-want-and-why-does-your-name-look-like-my-wifi-password}
![](../../Editors/img_SubEditorHex/Banner.png)

大多数人叫我“Aneko”，但在社区里我更为人所知的名字是“Hex”或“Hexcode Guy”，不过你想怎么叫都行。

我是 Barotrauma 的一名开发者，最出名的是在 [Undertow Games Discord](https://discord.com/invite/undertow) 上发的烂梗，这些年来我在潜艇编辑器里实现了一些改进，只要我还没被工作淹没，就非常欢迎新的建议。

我注意到很大一部分潜艇建造者都不知道其中许多功能，所以我在这里展示许多不太为人所知的功能，并在新功能实现时更新本指南。

然而请注意，我自己并没有建造潜艇的经验，所以如何利用这些功能完全取决于你。



## 绕过价格限制 {#bypassing-the-price-limiter}
如果你曾经想开一个战役来实战测试你的潜艇，却因为 6,000 马克的价格限制而无法开始战役，那么这个提示就是为你准备的。

在主菜单中你可以按 F3 打开调试控制台，使用命令
```
debugdraw
```
会在屏幕上显示大量文字、线条和矩形，但别担心，你不需要关注其中任何一个。
在启用 debugdraw 的情况下选择“New Game”，价格限制就会被禁用，即使潜艇标记为红色你也可以自由选择任何潜艇。

开始战役后，你很可能想通过在调试控制台中再次运行该命令来关闭 debugdraw，因为它相当分散注意力并且对帧率负担很重。
请注意，你需要在选择 New Game 之前启用 debugdraw，因为价格限制会在界面构建时解除。

或者你可以使用命令
```
quickstart <submarine>
```
把 **&lt;submarine&gt;** 替换为你潜艇的完整名称，例如 **quickstart “Typhon 2”**。这会在随机关卡中用你指定的潜艇开始一个单人沙盒游戏。


## 配置文件 {#configuration-file}
在游戏安装位置可以找到一个名为 **config_player.xml** 的文件，其中包含潜艇编辑器的一些设置。要找到游戏安装位置，请依次进入
```
Steam -> 右键点击 “Barotrauma” -> 属性 -> 本地文件 -> 浏览
```
这会在该位置打开你的文件管理器，你应该能找到配置文件。选项不多，但你可能会发现其中一些很有用。

![](../../Editors/img_SubEditorHex/LocalFiles.png)
- **submarineautosave** - 将其设为 “false” 会完全禁用创建任何新的自动存档，除非它给你带来问题，否则我建议不要禁用它。


- **subeditorundobuffer** - 更改此值会改变一次可以撤销的最大操作数量，注意较高的值可能导致较高的内存占用。


- **maxautosaves** - 增大此值会增加游戏在开始删除旧存档之前保留的自动存档数量。


- **autosaveintervalseconds** - 决定游戏自动保存当前加载潜艇的频率（以秒为单位），默认值为 300，即每 5 分钟一次。
![](../../Editors/img_SubEditorHex/Config.png)


## 不算秘密的上下文菜单 {#the-not-so-secret-context-menu}
按住 Shift 并在世界中任意位置点击鼠标右键，可以访问一个“秘密”上下文菜单，这个菜单包含我实现的许多功能，因为实在找不到更好的地方存放它们。

- **Edit background color** - 弹出一个窗口让你更改编辑器的背景颜色，设置的色彩在重启后仍会保留。


- **Toggle wiring mode transparency** - 默认情况下，进入布线模式时任何与布线无关的物品都会降低不透明度，选择此选项可以切换该行为。


- **Toggle grid** - 选择此选项会在潜艇编辑器中切换全局网格。


- **Paste item assembly** - 允许你从系统剪贴板粘贴物品组装，详见下方专门的一节。


- **Select matching items** - 当你至少选中一个物品时，此选项允许你选中所有包含在所选内容中的物品。


- **Add image** - 允许你向编辑器添加背景图像。


- **Toggle image editing** - 切换图像编辑模式，允许你移动、缩放和旋转背景图像。有关如何使用背景图像的更多详情，请参阅下一节。
![](../../Editors/img_SubEditorHex/ContextMenu.png)


## 背景图像 {#background-images}
此功能允许你在潜艇后方添加自定义图像。这些图像是全局的，在游戏重启后仍然保留。
你可以通过切换图像编辑模式来编辑图像，这会把所有图像放到潜艇前方，并显示一个可用于缩放和旋转图像的旋钮。

图像编辑模式的按键绑定为：
- **鼠标主键点击** - 选择一个图像。

- **Delete / Ctrl+D** - 删除选中的图像。

- **Space** - 在选中的图像的世界空间和相机空间之间切换。

- **上/下方向键** - 更改图像的不透明度。

- **Shift** - 将旋转角度吸附到 45 度。

- **Ctrl** - 将缩放吸附到 0.1 的间隔。
![](../../Editors/img_SubEditorHex/ImageRotate.png)


## 粘贴物品组装 {#pasting-item-assemblies}
此功能让你可以轻松分享物品组装。只需把物品组装中的文本复制到系统剪贴板，然后在秘密菜单中选择相应选项粘贴进来即可。例如你可以把下面的 XML 复制到剪贴板，粘贴该组装应该会创建一个红色接线盒。


```xml
<?xml version="1.0" encoding="utf-8"?>
<ItemAssembly name="junctionbox" description="Just a junction box" hideinmenus="false">
  <Item name="" identifier="junctionbox" ID="3" rect="-31,56,55,88" noninteractable="False" nonplayerteaminteractable="False" rotation="0" scale="0.5" spritecolor="255,0,0,255" inventoryiconcolor="255,255,255,255" containercolor="255,255,255,255" condition="100" invulnerabletodamage="False" tags="junctionbox,light" displaysidebysidewhenlinked="False" disallowedupgrades="" spritedepth="0.8" hiddeningame="False">
    <PowerTransfer canbeoverloaded="True" overloadvoltage="2" fireprobability="0.15" isactive="True" minvoltage="0" powerconsumption="0" vulnerabletoemp="True" pickingtime="0" canbepicked="False" allowingameediting="True" msg="ItemMsgInteractSelect" />
    <LightComponent range="10" castshadows="False" drawbehindsubs="False" ison="True" flicker="0" flickerspeed="1" pulsefrequency="0" pulseamount="0" blinkfrequency="0" lightcolor="255,255,255,0" isactive="True" minvoltage="0.5" powerconsumption="1" vulnerabletoemp="True" pickingtime="0" canbepicked="False" allowingameediting="False" msg="" />
    <LightComponent range="10" castshadows="False" drawbehindsubs="False" ison="False" flicker="0" flickerspeed="1" pulsefrequency="0" pulseamount="0" blinkfrequency="1.5" lightcolor="255,255,255,0" minvoltage="0.5" powerconsumption="1" vulnerabletoemp="True" pickingtime="0" canbepicked="False" allowingameediting="False" msg="" />
    <ConnectionPanel locked="False" pickingtime="0" canbepicked="False" allowingameediting="True" msg="ItemMsgRewireScrewdriver">
      <requireditem items="screwdriver" type="Equipped" optional="false" ignoreineditor="false" excludebroken="true" />
      <output name="power" />
      <output name="signal_0" />
      <output name="signal_1" />
      <output name="signal_2" />
      <output name="signal_3" />
    </ConnectionPanel>
    <Repairable deteriorationspeed="0.1" mindeteriorationdelay="120" maxdeteriorationdelay="720" mindeteriorationcondition="0" repairthreshold="80" fixdurationlowskill="25" fixdurationhighskill="5" pickingtime="0" canbepicked="False" allowingameediting="True" msg="ItemMsgRepairScrewdriver">
      <requireditem items="screwdriver" type="Equipped" optional="false" ignoreineditor="false" excludebroken="true" />
    </Repairable>
  </Item>
</ItemAssembly>
```



## 测量距离 {#measuring-distance}
卷尺可用于计算两点之间的距离（以米为单位）。要使用此功能，同时按住 Alt 并点击鼠标主键，就会出现一条绿线和提示，告诉你起始点与你当前鼠标位置之间的距离。

![](../../Editors/img_SubEditorHex/MeasuringTape.png)


## HSV 拾色器 {#hsv-color-picker}
高级拾色器让你可以更好地更改和可视化颜色，可以通过点击右侧属性编辑器中对应的颜色预览方块来访问。它适用于任何颜色，而不仅仅是精灵颜色。

![](../../Editors/img_SubEditorHex/ColorPicker.png) ![](../../Editors/img_SubEditorHex/LightComponent.png)


## 高分辨率截图 {#high-resolution-screenshots}
实现此功能是为了帮助获取官方 [Barotrauma wiki](https://barotraumagame.com/wiki/Main_Page) 所需的截图，但你也可以觉得它很有用。

当你在编辑器中打开潜艇时，可以打开调试控制台并运行命令

```
wikiimage_sub
```
确保你没有悬停在任何物品上，否则橙色色调也会出现在截图中。

短暂卡顿后，游戏会在你安装游戏的位置保存一张带有透明背景的 4K 潜艇截图，文件名为 **wikiimage.png**。请参考“配置文件”一节来找到游戏安装位置。

![](../../Editors/img_SubEditorHex/WikiImage.png)


## 其他提示与技巧 {#other-tips-tricks}
如果你想在布线模式下把一根电线从一个连接面板移到另一个，可以先把电线从插针上断开，关闭连接面板，然后双击电线断开的那一端，把它重新拿回手中。

如果你想比游戏允许的更精确地放置物品和结构，可以使用方向键，或在拖动物品时按住 Shift。调整墙壁大小时按住 Shift 也会禁用网格吸附。

通常你在潜艇编辑器中放下一面墙后，它会被从你的选择中移除，这意味着你需要在实体菜单中重新选中它；但如果你在松开鼠标时按住 Shift，墙壁会保持选中状态，让你能快速连续放置多面墙。

潜艇编辑器支持把某些文件拖放进游戏窗口来加载它们。
这些文件包括：
- **.sub** 文件：在编辑器中加载潜艇。

- **.xml** 文件：在你松开的位置加载一个物品组装。

- **.png** 和 **.jpg** 文件：当保存界面打开时用于选择缩略图。


## 按键绑定 {#keybinds}
本节只是潜艇编辑器中 **所有** 可能按键绑定的列表。
- **F** - 将镜头居中到所选内容。

- **Q** - 切换物品列表。

- **E** - 打开当前高亮物品的物品栏或界面。

- **Space** - 选中放电线圈时预览它。

- **Delete** - 删除选中的物品。

- **方向键** - 以尽可能小的幅度微调所选内容。

- **Ctrl+A** - 全选/取消选择所有物品。

- **Ctrl+X** - 剪切所选内容。

- **Ctrl+C** - 复制所选内容。

- **Ctrl+V** - 把所选内容粘贴到屏幕中央。

- **Ctrl+G** - 把所选内容编组。

- **Ctrl+1** - 编辑模式。

- **Ctrl+2** - 布线模式。

- **Ctrl+Z** - 撤销。

- **Ctrl+Y** - 重做。

- **Ctrl+Shift+Z** - 备用的重做快捷键。

- **Ctrl+M** - 沿 Y 轴翻转所选内容中的所有物品。

- **Ctrl+N** - 沿 X 轴翻转所选内容中的所有物品。

- **Ctrl+S** - 保存。

- **Ctrl+Shift+S** - 快速保存。在布线模式下你也可以用数字键选择电线，而不用点击菜单。


## 控制台命令 {#console-command}
所有与潜艇编辑器相关的调试控制台命令列表，有些有用，有些已经过时。
- **autohull** - 自动在潜艇上生成船体，船体生成并不完美，所以推荐手动划分船体。


- **multiplylights** - 将当前加载潜艇上所有灯光的颜色乘以一个数值。


- **color** - 更改所选内容的精灵颜色。


- **resetall** - 将当前加载潜艇上的所有物品重置为预制体。


- **resetentitiesbyidentifier** - 将所有具有给定标识符或标签的物品重置为预制体。


- **resetselected** - 将所有选中的物品重置为预制体。


- **alpha** - 设置所有选中物品的精灵颜色透明度。


- **save** - 用给定名称保存当前加载的潜艇。


- **setentityproperties** - 设置选中物品的属性，可用于更改未暴露给编辑器的属性，但许多属性不会被保存。


- **refreshrect** - 重新计算所有选中物品的矩形。


## 最后的话 {#final-words}
祝你未来的潜艇设计好运，希望你学到了新东西，并能像我开发潜艇编辑器时一样享受它。
