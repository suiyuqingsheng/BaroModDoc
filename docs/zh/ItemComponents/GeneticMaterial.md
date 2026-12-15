---
lang: zh
title: "GeneticMaterial"
---

# GeneticMaterial


## 属性 {#attributes}

| 属性                                  | 类型       | 默认值                  | 描述                                                   |
| ------------------------------------- | ---------- | ----------------------- | ------------------------------------------------------ |
| Effect                                | string     | ""                      |                                                        |
| TaintedEffect                         | Identifier | "geneticmaterialdebuff" | 污染效果预制体的标识符或类型                           |
| Tainted                               | bool       | false                   |                                                        |
| SetTaintedOnDeath                     | bool       | false                   |                                                        |
| CanBeUntainted                        | bool       | false                   |                                                        |
| SelectedTaintedEffect                 | Identifier | ""                      |                                                        |
| ConditionIncreaseOnCombineMin         | float      | 0                       |                                                        |
| ConditionIncreaseOnCombineMax         | float      | 0                       |                                                        |
| ConditionIncreaseOnLowQualityCombine  | float      | 3                       | 精炼时，基于较差基因的品质得出的状态值增量加成最小值。 |
| ConditionIncreaseOnHighQualityCombine | float      | 25                      | 精炼时，基于较差基因的品质得出的状态值增量加成最大值。 |
| TooltipValueMin                       | float      | 0                       |                                                        |
| TooltipValueMax                       | float      | 0                       |                                                        |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="geneticmaterialmoloch" variantof="geneticmaterialcrawler" nameidentifier="geneticmaterial">
  <GeneticMaterial nameidentifier="character.moloch" effect="damageresistance" tooltipvaluemin="10" tooltipvaluemax="25" />
  [...]
</Item>
```

