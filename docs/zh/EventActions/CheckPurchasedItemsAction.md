---
lang: zh
title: "CheckPurchasedItemsAction"
---

# CheckPurchasedItemsAction

检查特定种类的物品在回合期间是否被购买或出售。

## 属性 {#attributes}

| 属性           | 类型            | 默认值    | 描述                                     |
| -------------- | --------------- | --------- | ---------------------------------------- |
| 类型           | TransactionType | Purchased | 物品需要是被购买还是被出售？             |
| ItemIdentifier | Identifier      | ""        | 必须已被购买或出售的物品的标识符。       |
| ItemTag        | Identifier      | ""        | 必须已被购买或出售的物品的标签。         |
| MinCount       | int             | 1         | 必须已被购买或出售的匹配物品的最小数量。 |



