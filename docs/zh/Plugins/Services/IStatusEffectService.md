---
lang: zh
title: "IStatusEffectService"
---

# IStatusEffectService

```cs
public interface IStatusEffectService : IPluginService
```

允许插件注册自定义状态效果动作。

## 备注 {#remarks}

命名冲突的结果并不确定。避免为状态效果动作使用常见名称。尽可能使用唯一前缀，以降低与其他插件的动作名称冲突的风险。

## 示例 {#example}

可以通过实现接口 [`IStatusEffectAction`](IStatusEffectService.md#istatuseffectaction) 创建新的状态效果动作：

```csharp
public class FooAction : IStatusEffectAction
{
    private readonly string _message;

    public FooAction(StatusEffect statusEffect, XElement element)
    {
        _message = element.GetAttributeString("message", "");
    }

    public void Apply(StatusEffectParams effectParams)
    {
        if (!_message.IsNullOrEmpty())
        {
            DebugConsole.NewMessage(_message);
        }
    }
}
```

要注册该类型，可以使用内置的工厂实现 [`StatusEffectActionFactory`](#statuseffectactionfactory)：

```csharp
StatusEffectService.RegisterAction(new StatusEffectActionFactory("Foo", (StatusEffect statusEffect, XElement element) => new FooAction(statusEffect, element)));
```

现在可以在状态效果中使用新的自定义动作：

```xml
<StatusEffect ...>
  <Foo message="Test" />
</StatusEffect>
```

## 成员 {#members}

| Member                                | 描述                                                 |
| ------------------------------------- | ---------------------------------------------------- |
| [`RegisterAction()`](#registeraction) | 注册一个新的状态效果动作工厂，用于创建状态效果动作。 |

## 方法 {#methods}

### RegisterAction

```cs
void RegisterAction(IStatusEffectActionFactory actionFactory)
```

注册一个新的状态效果动作工厂，用于创建状态效果动作。

## 相关类型 {#related-types}

### StatusEffectParams

```cs
public readonly record struct StatusEffectParams(
    float DeltaTime,
    Entity Entity,
    IReadOnlyList<ISerializableEntity> Targets,
    Vector2? WorldPosition)
```

### IStatusEffectAction

```cs
public interface IStatusEffectAction
```

#### Apply

```cs
void Apply(StatusEffectParams effectParams)
```

当带有此动作的状态效果激活时调用。

### IStatusEffectActionFactory

```cs
public interface IStatusEffectActionFactory
```

#### SupportsElement

```cs
bool SupportsElement(XElement element)
```

#### Create

```cs
IStatusEffectAction Create(StatusEffect statusEffect, XElement element)
```

### StatusEffectActionFactory

```cs
public class StatusEffectActionFactory : IStatusEffectActionFactory
```

#### ElementName

```cs
string ElementName { get; private set; }
```

#### StatusEffectActionFactory

```cs
StatusEffectActionFactory(string elementName, Func<StatusEffect, XElement, IStatusEffectAction> createFunc)
```

#### SupportsElement

```cs
bool SupportsElement(XElement element)
```

#### Create

```cs
IStatusEffectAction Create(StatusEffect statusEffect, XElement element)
```
