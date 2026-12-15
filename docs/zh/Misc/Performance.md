---
lang: zh
title: "性能"
---
在为 Barotrauma 制作自定义内容时，有一些事情需要留意，以确保你的模组尽可能流畅地运行，并且不会造成不必要的性能问题。

一般来说，需要非常频繁更新的大量对象往往对性能不利。StatusEffect 尤甚，如果没有谨慎使用，和/或比如有大量物品都在执行 StatusEffect 时，很容易造成明显的性能负担。以下是一些让 StatusEffect 尽可能高效运行的建议：

## ActionType {#actiontype}

ActionType，即效果 *何时* 执行，会带来差别。Always 类型通常对性能最不利，因为（顾名思义）它会 *始终* 执行，而不只是在某些特定情境下执行。例如，如果你能改用 ActionType 为 InWater 或 Contained 的效果，通常会更可取。

## Interval {#interval}

效果执行的间隔也可能带来显著差别。默认情况下，间隔为 0，意味着效果每一帧都会执行。

```xml
<!-- 此物品的耐久每秒减少 0.1，因此寿命为 1000 秒。但我们可以让它更高效！ -->
<Item identifier="someitem">
  <ItemComponent>
	<StatusEffect type="OnContained" target="This" Condition="-0.1" />
	<StatusEffect type="OnBroken">
		<Remove />
	</StatusEffect>
  </ItemComponent>
</Item>
```

每秒只运行一次的效果通常比每帧都运行的效果高效 60 倍（因为 Barotrauma 以每秒 60 次更新的固定速率运行）。

```xml
<!-- 此物品的耐久每秒减少 0.1，但它每秒只运行一次，每次将耐久减少 0.1。
	最终结果相同，但效果只需每 60 帧运行一次！ -->
<Item identifier="someitem">
  <ItemComponent>
	<StatusEffect type="OnContained" target="This" Condition="-0.1" interval="1" disabledeltatime="true" />
	<StatusEffect type="OnBroken">
		<Remove />
	</StatusEffect>
  </ItemComponent>
</Item>
```

如果你的模组添加了自定义天赋或病痛，这一点也同样值得留意。如果它们包含 StatusEffect，尽可能让它们每 x 秒才执行一次会是个好主意。

## Containables {#containables}

StatusEffect 通常只在物品位于另一个物品内部时运行——或者物品内部存在某种特定物品时运行。这些可以通过带有条件的效果来实现：检查物品位于何种容器中；也可以用 RequiredItem 元素让效果只在内部有特定种类物品时才执行，但这不利于性能：物品需要不断检查自己是否位于正确种类的容器中，或者内部是否有正确种类的物品。

```xml
<!-- 可能属于潜水服的效果示例：当内部有一个氧石罐时，将穿戴者的 SpeedMultiplier 设为 1.5。
	这不是实现这种效果的最高效方式：效果需要不断检查内部是否有正确种类的物品。 -->
<StatusEffect type="OnWearing" target="Contained,Character" SpeedMultiplier="1.5" setvalue="true">
	<RequiredItem items="oxygenitetank" type="Contained" />
</StatusEffect>
```

也可以把这些效果配置在 ItemContainer 组件中，使它们只在容器内有正确种类的物品时才执行。

```xml
<!-- 仅当容器内有氧石罐时才会执行，否则什么都不做，也不会造成性能影响。 -->
<ItemContainer capacity="1" maxstacksize="1" hideitems="true" containedstateindicatorstyle="tank">
  <Containable items="oxygenitetank">
	<StatusEffect type="OnContaining" target="Character" SpeedMultiplier="1.5" setvalue="true" />
  </Containable>	  
</ItemContainer>
```
