---
lang: zh
title: "疑难解答"
has_toc: true
---
# 疑难解答 {#troubleshooting}
## 我在 filelist.xml 中添加或重命名了文件，但这些文件中的更改没有显示出来。 {#ive-added-or-renamed-files-in-the-filelistxml-but-changes-in-those-files-arent-showing-up}
必须重启游戏才能识别 LocalMods 目录中新增或重命名的文件。

## 我在 v0.17 之前制作的自定义潜艇/物品组装/模组消失了 {#the-custom-submarinesitem-assembliesmods-i-made-before-v017-have-disappeared}
游戏不会尝试删除你在过去版本中创建的任何模组，因此这些文件应该仍然存在。

首次启动 v0.17 时，游戏会检查是否存在旧的模组和潜艇，并要求你将它们转移到 LocalMods 文件夹。游戏可能没有自动启用转移后的模组，所以你可以先点击主菜单上的 `Steam Workshop` 按钮，看看你的潜艇是否在 `Disabled regular packages` 列表中。如果在那里，选中它们（**提示：** 按住 Ctrl 或 Shift 可多选模组），将它们拖到 `Enabled regular packages` 列表中，然后点击 `Apply`。现在你的潜艇应该会出现在潜艇编辑器中。

如果你的旧模组不在列表中，可能是复制过程失败或被取消了。要重新触发该过程，请进入游戏的本地文件并删除 `Mods/LOCALMODS_README.txt`。然后重启游戏并选择你缺失的模组。之后再保险起见，按前面所述检查它们是否已启用。

如果这样仍然不行，你可能遇到了 bug。请在我们的 [GitHub 问题追踪器](https://github.com/Regalis11/Barotrauma/issues) 上报告此问题，并提供你能给我们的任何信息，例如控制台错误以及拒绝正确转移的模组文件。

## 我在 v0.17 之前制作了一个模组，现在不确定该如何发布更改 {#i-made-a-mod-before-v017-and-im-unsure-of-how-to-publish-changes-now}
要编辑你在游戏旧版本中已发布的模组，请按以下步骤操作：
- 如有需要，进入“发布”标签页并选择你的模组，为已有模组创建一个本地副本
- 在 `LocalMods` 文件夹中编辑该模组的副本，可以点击 `Installed Mods` 列表中本地副本旁边的铅笔图标访问该文件夹。
- 改完该模组副本后，回到“发布”标签页提交即可。

必须承认，这并不直观。未来更新中可能会有所改变。

## 我以前能用的模组现在无法启用了 {#a-mod-i-used-to-be-able-to-play-with-now-refuses-to-be-enabled}
很可能这个模组的 XML 中存在某种错误，导致它无法正常运行；游戏现在会禁用含有此类错误的模组，以防止后续出现难以排查的问题。如果你是这个模组的开发者，可能需要编辑它以修正这些错误。也完全可能是你遇到了游戏 bug，所以如果你怀疑是这种情况，请 [在我们的问题追踪器上提交详细报告](https://github.com/Regalis11/Barotrauma/issues)！

如果你看到的错误是 "Failed to add the prefab X from MyMod: a prefab with the same identifier from OtherMod already exists; try overriding"：当定义了两个具有相同标识符的预制体，且其中没有任何一个被标记为 [覆盖](../Intro/Overrides.md) 另一个时，就会出现此错误。要解决这个问题，你需要修改你的模组中所述预制体的标识符，或者用 `<override>...</override>` 标签包裹它。
