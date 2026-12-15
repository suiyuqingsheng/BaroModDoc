---
lang: zh
title: "额外字段"
---
# 额外字段 {#extra-fields}

额外字段让插件可以把自身的数据附加到游戏中的任何对象上，例如物品、角色或潜艇，而不需要维护自己的字典。

```cs
using Barotrauma.Plugins;

public class ChargeData
{
    public int Charges;
}

void AddCharge(Item item)
{
    ChargeData data = item.GetOrAddExtraField("mymod_charges", new ChargeData());
    data.Charges++;
}
```

| 方法 | 描述 |
|---|---|
| `SetExtraField<T>(string key, T value)`| 在指定键下存储一个值，并替换之前的任何值。|
| `GetExtraField<T>(string key)`| 返回值；如果没有则返回 `default`。如果值不是 `T` 则抛出异常。|
| `TryGetExtraField<T>(string key, out T value)`| 如果指定键下存储了 `T`，则返回 `true` 和该值。|
| `GetOrAddExtraField<T>(string key, T value)`| 返回已存储的值；如果没有，则存储 `value` 并将其返回。|
| `GetExtraFields()`| 返回对象的 `ExtraFields`，它拥有与 `Set`、`Get` 和 `TryGet` 相同的方法。|

## 备注 {#notes}

- 每个插件都有自己独立的字段，因此两个插件对同一个对象使用相同的键时不会看到彼此的值。
- 插件卸载时额外字段会被清除，因此它们不会妨碍你的插件 [卸载](PluginUnloading.md)。
- 额外字段不会被保存，这意味着游戏重启或加载存档后它们就会消失。
