---
lang: zh
title: "插件入门"
---
# 插件入门 {#getting-started-with-plugins}

本页介绍如何使用 [Base Barotrauma Plugin](https://github.com/FakeFishGames/BaseBaroPlugin) 模板搭建插件项目，大多数 Barotrauma 插件都以此作为起点。

## 要求 {#requirements}

开始之前，请确保你有一个支持 **.NET 8** 的 IDE：

- **Visual Studio 2022 或更高版本**（支持 C# 10）：https://www.visualstudio.com/vs/community/
- **JetBrains Rider**：https://www.jetbrains.com/rider/

还建议安装 **Git**：

- **Windows**：从 https://git-scm.com/install/windows 下载
- **Linux**：使用你发行版的包管理器安装 Git

## 获取项目 {#getting-the-project}

有两种方式获取项目。

### 方式 1：使用 GitHub 模板（推荐） {#option-1-use-the-github-template-recommended}

<img width="400" alt="GitHub 上的 Use this template 按钮" src="../../assets/images/plugins/use-this-template.png" />

1. 创建或登录 GitHub 账号。
2. 点击 [BaseBaroPlugin 仓库](https://github.com/FakeFishGames/BaseBaroPlugin) 右上角的 **Use this template** 按钮。
3. 将新建的仓库克隆到本地：
   ```bash
   git clone https://github.com/your_username/your_repo_name
   ```

### 方式 2：直接下载 {#option-2-download-directly}

<img width="429" alt="将仓库下载为 ZIP 文件" src="../../assets/images/plugins/download-zip.png" />

你也可以从 GitHub 将仓库下载为 ZIP 文件并在本地解压。这种方式不包含版本控制。

## 配置项目 {#setting-up-the-project}

打开项目之前，需要进行一些配置步骤。`.props` 文件可以用任何文本编辑器编辑。

- 编辑 `BuildData.props` 文件，将 `BaseMod` 替换为你实际的模组名称。
- 找到 `UserBuildData.props.example` 文件，创建一个名为 `UserBuildData.props` 的副本。
  - 编辑 `UserBuildData.props`。
  - 更新 `ModDeployDir` 的值，使其指向你 Barotrauma 安装目录中的 **LocalMods** 目录。

## 打开项目 {#opening-the-project}

现在你可以打开解决方案文件 `WindowsSolution.sln`（或适合你平台的解决方案：`LinuxSolution.sln` 或 `MacSolution.sln`）。

如果 `.sln` 文件无法打开，请确保你安装了兼容的 .NET IDE。

打开解决方案后，从编辑解决方案资源管理器中 **SharedProject** 里的 `Plugin.cs` 开始。你也可以把代码中现有的 `ExampleMod` 命名空间重命名为适合你模组的名称。

## 插件类 {#the-plugin-class}

`Plugin.cs` 包含插件的入口点，即一个实现 [`IBarotraumaPlugin`](Services/IBarotraumaPlugin.md) 的类。游戏会调用它的三个方法：

- `Init()`：在插件加载时、模组其余内容之前调用。在这里注册你的插件所做的所有事情：钩子、物品组件、命令、设置等。此时你自己模组的 XML 内容尚未加载。
- `OnContentLoaded()`：在模组其余内容加载完成后调用。用于任何需要你自己物品或其他 XML 内容的逻辑。
- `Dispose()`：在插件卸载时调用，例如禁用模组时。清理游戏不会替你清理的任何内容，参见 [插件卸载](PluginUnloading.md)。

在静态字段或 `Init()` 中通过 `PluginServiceProvider.GetService<T>()` 获取服务。插件可以注册的内容请参阅 [插件服务](Services/Services.md)。

## 项目结构 {#project-structure}

- **服务端代码**：`ServerProject/ServerSource`
- **客户端代码**：`ClientProject/ClientSource`
- **共享代码**（客户端和服务端共用）：`SharedProject/SharedSource`

在 **SharedProject** 中，你可以使用 `CLIENT` 和 `SERVER` 预处理器符号，按需为客户端或服务端有条件地编译代码：

```cs
#if SERVER
DebugConsole.NewMessage("Hello from server");
#endif

#if CLIENT
DebugConsole.NewMessage("Hello from client");
#endif
```

### 内容 {#content}

所有模组内容（XML 文件、声音、贴图等）都应放在 `ContentPackageBuilder/Content` 中。

你放在这里的文件会自动复制到你的 `ModDeployDir`。你也可以右键点击 **ContentPackageBuilder** 项目并选择 **Build** 来手动触发。

如果你添加了新的 XML 内容，请确保更新位于 `ContentPackageBuilder/filelist.xml` 的文件列表。关于文件列表的更多信息请参阅 [内容包](../Intro/ContentPackages.md)。

## 测试模组 {#testing-your-mod}

<img width="1920" alt="IDE 工具栏中的 Launch Barotrauma 按钮" src="../../assets/images/plugins/launch-barotrauma.png" />

你可以按工具栏上的 **Launch Barotrauma** 按钮来测试模组。这会附加调试器并构建你的插件，然后启动 Barotrauma。

构建插件还会自动在之前配置的 `LocalMods` 文件夹中生成模组。之后你可以在游戏中启用它。

你也可以在解决方案视图中手动右键点击 **WindowsClient** 和 **WindowsServer** 并选择 **Build**。这与上面的效果相同，只是不会启动 Barotrauma。

> **警告：** 此方法以 **Debug** 配置构建模组。要正确发布或更新你的模组，请按照下面的步骤操作。

## 构建发布版本 {#building-for-release}

将启动选项从 **Launch Barotrauma** 改为 **Build Release**：

<img width="1920" alt="选择 Build Release 启动选项" src="../../assets/images/plugins/build-release.png" />

现在点击 **Build Release**，插件就会以发布模式构建。与调试构建不同，这会为 Windows、Linux 和 macOS 构建客户端和服务端，并放入 `LocalMods` 中的模组文件夹，因此模组对所有玩家都可用。

## 发布 {#publishing}

按照 [发布到 Steam 创意工坊](../Intro/Publishing.md) 中所述，从 `LocalMods` 发布模组。另请参阅该页面上的 [包含插件的模组](../Intro/Publishing.md#mods-with-plugins)。

## 热重载 {#hot-reload}

.NET 支持热重载（Hot Reload），它让你可以在 Barotrauma 运行期间应用某些代码更改，而无需重新构建模组或重启游戏。这对于快速迭代游戏逻辑很有用。

要在 Visual Studio 中使用热重载，请在启用插件的情况下启动 Barotrauma。如果你的 IDE 没有附加到 Barotrauma 进程，可以使用 **调试 → 附加到进程** 将调试器附加到正在运行的 `Barotrauma.exe` 进程。

附加后，修改你的 C# 代码，并使用 **热重载**（工具栏按钮）或 **Alt + F10** 应用更改。如果该更改受支持，它将立即生效，你可以在游戏中测试。

热重载最适合对现有方法内部进行更改。结构性更改（例如添加新类、更改方法签名或修改字段）通常需要重新加载整个模组。
