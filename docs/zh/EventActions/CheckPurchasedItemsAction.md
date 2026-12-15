---
lang: zh
title: "CheckPurchasedItemsAction"
---

# CheckPurchasedItemsAction

Check whether specific kinds of items have been purchased or sold during the round.

## 属性 {#attributes}

| 属性           | 类型            | 默认值    | 描述                                                                    |
| -------------- | --------------- | --------- | ----------------------------------------------------------------------- |
| 类型           | TransactionType | Purchased | Do the items need to have been purchased or sold?                       |
| ItemIdentifier | Identifier      | ""        | Identifier of the item that must have been purchased or sold.           |
| ItemTag        | Identifier      | ""        | Tag of the item that must have been purchased or sold.                  |
| MinCount       | int             | 1         | Minimum number of matching items that must have been purchased or sold. |



