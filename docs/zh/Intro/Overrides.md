---
lang: zh
title: "覆盖"
---
# 覆盖 {#overrides}

通常你并不是在制作全面改造模组，但仍可能想要替换原有内容的一部分。这可以通过在 XML 配置文件中使用 `override` 元素来实现。

对于物品，覆盖是基于标识符的，也就是说新物品的标识符必须与旧物品的标识符一致。大多数其他 [内容类型](ContentTypes.md) 也是如此。

下面的示例把原版鱼叉枪替换成土豆枪，并把对应的弹药替换成土豆：
```xml
<Override>
  <Item identifier="harpoongun" name="Potato Gun" tags="mediumitem,weapon,gun">
    <Sprite texture="potatogun.png" sourcerect="0,64,282,60" depth="0.55" origin="0.5,0.5"/>
    <!-- ... -->
  </Item>
  <Item identifier="spear" name="Potato" tags="mediumitem,harpoonammo">
    <Sprite texture="potato.png" sourcerect="0,0,64,40" depth="0.55" origin="0.5,0.5"/>
    <!-- ... -->
  </Item>
</Override>
```

为了让新物品的行为与原版对应物品一致，请确保包含原物品的所有标签和子元素。

也可以覆盖另一个模组创建的物品。例如，我们可以覆盖 [此页面](ContentPackages.md) 中展示的示例：
```xml
<Override>
  <Item identifier="alienwrench" name="Alien Wrench Override" variantof="wrench" scale="0.2">
    <Sprite texture="%ModDir%/alienwrench2.png" sourcerect="0,0,256,112" depth="0.55" origin="0.5,0.1" scale="0.1" />
  </Item>
</Override>
```
