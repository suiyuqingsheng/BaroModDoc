---
lang: zh
title: "CheckFireAction"
---

# CheckFireAction

Checks whether there's currently a fire in a submarine.

## 属性 {#attributes}

| 属性                        | 类型          | 默认值 | 描述                                                                                                     |
| --------------------------- | ------------- | ------ | -------------------------------------------------------------------------------------------------------- |
| SubmarineType               | SubmarineType | Player | The type of the submarine that should be checked for fires.                                              |
| CheckForConnectedSubmarines | bool          | false  | Should connected submarines also be checked for fires?                                                   |
| MinFireSize                 | float         | 1      | The minimum required combined width of all active fires in a particular submarine for the check to pass. |



