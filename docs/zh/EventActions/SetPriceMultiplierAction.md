---
lang: zh
title: "SetPriceMultiplierAction"
---

# SetPriceMultiplierAction

调整当前地点中商店或机械维修的价格倍率。

## 属性 {#attributes}

| 属性             | 类型                | 默认值 | 描述                                                                                     |
| ---------------- | ------------------- | ------ | ---------------------------------------------------------------------------------------- |
| Multiplier       | float               | 1      | 要设为倍率的值，或用于与当前倍率相乘、取最小值或取最大值的值。                           |
| Operation        | OperationType       | Set    | 你是想将该值设为倍率、与现有倍率相乘，还是取两者中较小或较大的值。                       |
| TargetMultiplier | PriceMultiplierType | Store  | 你是想设置商店的价格倍率，还是机械服务（船体和物品维修以及恢复丢失的穿梭艇）的价格倍率？ |



