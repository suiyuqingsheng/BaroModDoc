---
lang: zh
title: "ISettingsService"
---

# ISettingsService

```cs
public interface ISettingsService : IPluginService
```

允许插件创建自己的设置，这些设置可以保存到磁盘、在游戏内编辑并通过网络同步。

## 成员 {#members}

| Member                                      | 描述                                                                                                                  |
| ------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- |
| [`ContentPackage`](#contentpackage)         | 此设置服务所属的内容包。                                                                                              |
| [`SaveFolder`](#savefolder)                 | 专用于此插件的存档文件夹，可用于存储文件。                                                                            |
| [`OverrideUI`](#overrideui)                 | 如果不为 null，则覆盖此插件的默认设置 UI 创建方式，并改为调用指定的委托。当你想完全掌控插件设置的 UI 时，这会很有用。 |
| [`RegisteredSettings`](#registeredsettings) | 返回此设置服务中所有已注册的设置。                                                                                    |
| [`RegisterSetting()`](#registersetting)     | 注册一个新设置，可使用标识符检索它。                                                                                  |
| [`RetrieveSetting<T>()`](#retrievesetting)  | 根据标识符检索设置。                                                                                                  |
| [`Load()`](#load)                           | 加载所有设置。                                                                                                        |
| [`Save()`](#save)                           | 保存所有设置。                                                                                                        |

## 属性 {#properties}

### ContentPackage

```cs
ContentPackage ContentPackage { get; }
```

此设置服务所属的内容包。

### SaveFolder

```cs
string SaveFolder { get; }
```

专用于此插件的存档文件夹，可用于存储文件。

### OverrideUI

```cs
SettingOverrideUIDelegate? OverrideUI { get; set; }
```

*仅在客户端可用。*

如果不为 null，则覆盖此插件的默认设置 UI 创建方式，并改为调用指定的委托。当你想完全掌控插件设置的 UI 时，这会很有用。

**备注**

请注意，这意味着不会自动为所有设置调用 [`ISetting.AddUI`](ISettingsService.md#addui)。

### RegisteredSettings

```cs
IEnumerable<ISetting> RegisteredSettings { get; }
```

返回此设置服务中所有已注册的设置。

## 方法 {#methods}

### RegisterSetting

```cs
void RegisterSetting(ISetting setting)
```

注册一个新设置，可使用标识符检索它。

**示例**

```csharp
SettingsService.RegisterSetting(new FloatSetting($"foobar".ToIdentifier(), 5.0f, label: $"Foobar")
{
    ShowInUI = true,
    ToolTip = "This is foobar",
    LabelFunc = (x) => $"{MathF.Round(x)} foobar(s)",
    StepValue = 1f,
    Range = (0f, 100f),
    SyncMode = SettingSyncMode.ServerAuthority,
    IsAllowedToSet = (setting, client) => client == null || client.Permissions.HasFlag(Barotrauma.Networking.ClientPermissions.ManageRound)
});
```

### RetrieveSetting

```cs
T? RetrieveSetting<T>(Identifier identifier) where T : ISetting
```

根据标识符检索设置。

**示例**

```csharp
FloatSetting? setting = settingsService.RetrieveSetting<FloatSetting>($"foobar".ToIdentifier());
if (setting != null)
{
    setting.Set(200f);
    DebugConsole.NewMessage($"Value: {setting.Value}");
}
```

### Load

```cs
void Load()
```

加载所有设置。

### Save

```cs
void Save()
```

保存所有设置。

## 相关类型 {#related-types}

### SettingOverrideUIDelegate

```cs
public delegate void SettingOverrideUIDelegate(GUIFrame content)
```

*仅在客户端可用。*

### SettingSyncMode

```cs
public enum SettingSyncMode
```

| 值                       | 描述                                                                                                                                        |
| ------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------- |
| `NoSync`                 | 不在客户端和服务端之间同步。                                                                                                                |
| `ClientPermissiveDesync` | 允许客户端进行更改，但不会同步到服务端。服务端所做的任何更改都会同步到客户端。                                                              |
| `ServerAuthority`        | 通过 [`ISetting.IsAllowedToSet`](ISettingsService.md#isallowedtoset) 的客户端允许在服务端设置此设置。服务端所做的任何更改也会同步到客户端。 |

### SettingIsAllowedToSetDelegate

```cs
public delegate bool SettingIsAllowedToSetDelegate(ISetting setting, Client? client)
```

### ISetting

```cs
public interface ISetting
```

#### Identifier

```cs
Identifier Identifier { get; }
```

一个在每个设置服务中都需要唯一的标识符

#### SyncMode

```cs
SettingSyncMode SyncMode { get; }
```

确定此设置在多人游戏中的同步方式，详情请参阅 [`SettingSyncMode`](ISettingsService.md#settingsyncmode)。

#### IsAllowedToSet

```cs
SettingIsAllowedToSetDelegate IsAllowedToSet { get; }
```

确定此设置是否可以被设置：在服务端用于验证客户端是否确实允许更改此设置，在客户端则用于将 UI 置灰并阻止用户交互。

#### HasPendingChanges

```cs
bool HasPendingChanges { get; }
```

确定此设置中是否有任何待处理的更改。

#### ResetToDefault

```cs
void ResetToDefault()
```

将此设置重置回其默认状态。

#### Apply

```cs
void Apply()
```

应用此设置中的任何待处理更改。

#### Revert

```cs
void Revert()
```

将待处理的更改还原为先前的设置。

#### IsDirty

```cs
bool IsDirty { get; set; }
```

指示此设置已更改，并且必须传播到所有客户端或服务端。

#### ShowInUI

```cs
bool ShowInUI { get; set; }
```

指示是否应自动将此设置添加到设置 UI。

#### ShouldSave

```cs
bool ShouldSave()
```

返回 false 以跳过保存此设置，用于避免不必要地保存默认值。

#### Load

```cs
void Load(XElement element)
```

#### Save

```cs
void Save(XElement element)
```

#### WriteMessage

```cs
abstract void WriteMessage(IWriteMessage writeMessage)
```

#### ReadMessage

```cs
abstract void ReadMessage(IReadMessage readMessage)
```

#### AddUI

```cs
void AddUI(GUIFrame content)
```

*仅在客户端可用。*

由设置 UI 调用，用于将此设置拥有的任何 UI 添加到 GUIList 内容中。
