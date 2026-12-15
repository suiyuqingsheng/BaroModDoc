---
lang: zh
title: "物品扩展"
---
# 物品扩展 {#item-extensions}

物品扩展为已经存在的物品（例如原版物品或其他模组的物品）添加 [物品组件](../ContentTypes/Item.md)，而不覆盖这些物品。由于原物品不会被替换，多个模组可以扩展同一个物品，而且当原版物品发生变化时，你的模组仍能继续工作。

如果要更改或移除物品已有的组件，请改用 [覆盖](../Intro/Overrides.md)。

## 添加文件 {#adding-the-file}

物品扩展定义在一个 XML 文件中，并在模组的 `filelist.xml` 中使用 `ItemExtensions` 内容类型列出：

```xml
<contentpackage name="Glowing Wrench" modversion="1.0.0" corepackage="False">
  <ItemExtensions file="%ModDir%/ItemExtensions.xml" />
</contentpackage>
```

## 编写扩展 {#writing-an-extension}

该文件有一个 `<ItemExtensions>` 根元素，每个扩展对应一个 `<Extension>` 元素。`<Extension>` 的每个子元素都会作为一组物品组件添加到物品上：

```xml
<ItemExtensions>
  <Extension identifier="glowingwrench" items="wrench">
    <LightComponent LightColor="50,255,50,255" Flicker="0.0" range="250" IsOn="true" />
  </Extension>
</ItemExtensions>
```

这会让所有扳手发出绿光。

只能添加物品组件。`<Item>` 可以包含的其他元素（例如 `<Sprite>`、`<Body>`、`<Price>`、`<Fabricate>` 或 `<Upgrade>`）在扩展中不受支持。

| 属性 | 描述 |
|--- | --- |
| `identifier` | 扩展的唯一标识符。可用于覆盖已存在的物品扩展。 |
| `items` | 要扩展的物品标识符的逗号分隔列表。 |
| `tags` | 逗号分隔的标签。该扩展会应用到所有具有其中任意标签的物品。 |
