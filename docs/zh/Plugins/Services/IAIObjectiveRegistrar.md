---
lang: zh
title: "IAIObjectiveRegistrar"
---

# IAIObjectiveRegistrar

```cs
public interface IAIObjectiveRegistrar : IPluginService
```

允许插件配置针对某个命令标识符创建什么 AIObjective。

## 备注 {#remarks}

工厂会先于内置目标被查询，因此为原版命令标识符返回目标会覆盖原版行为。

## 示例 {#example}

通过实现 [`IOrderObjectiveFactory`](IAIObjectiveRegistrar.md#iorderobjectivefactory) 创建工厂。为想要处理的命令返回目标，其他情况返回 null：

```csharp
public class FooObjectiveFactory : IOrderObjectiveFactory
{
    public AIObjective? CreateObjectiveFromOrder(AIObjectiveManager objectiveManager, Order order, Character character, float priorityModifier)
    {
        if (order.Identifier == "foo")
        {
            return new AIObjectiveFoo(character, objectiveManager, priorityModifier);
        }
        return null;
    }
}
```

目标本身就是一个普通的 `AIObjective`：

```csharp
public class AIObjectiveFoo : AIObjective
{
    public override Identifier Identifier { get; set; } = "foo".ToIdentifier();

    public AIObjectiveFoo(Character character, AIObjectiveManager objectiveManager, float priorityModifier)
        : base(character, objectiveManager, priorityModifier) { }

    protected override void Act(float deltaTime)
    {
        // Make the bot do something
    }

    protected override bool CheckObjectiveState() => false;
}
```

然后注册该工厂，例如在插件初始化时：

```csharp
AIObjectiveRegistrar.RegisterObjectiveFactory(new FooObjectiveFactory());
```

现在，任何标识符为 "foo" 的命令都会让机器人去执行 `AIObjectiveFoo`。

## 成员 {#members}

| Member                                                    | 描述 |
| --------------------------------------------------------- | ---- |
| [`RegisterObjectiveFactory()`](#registerobjectivefactory) |      |

## 方法 {#methods}

### RegisterObjectiveFactory

```cs
void RegisterObjectiveFactory(IOrderObjectiveFactory factory)
```

## 相关类型 {#related-types}

### IOrderObjectiveFactory

```cs
public interface IOrderObjectiveFactory
```

#### CreateObjectiveFromOrder

```cs
AIObjective? CreateObjectiveFromOrder(
    AIObjectiveManager objectiveManager,
    Order order,
    Character character,
    float priorityModifier)
```

根据传入的命令创建一个新的 AIObjective

**备注**

如果返回值为 null，该结果会被忽略
