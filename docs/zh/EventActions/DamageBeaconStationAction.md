---
lang: zh
title: "DamageBeaconStationAction"
---

# DamageBeaconStationAction

可用于断开信标站中的线路，并破坏设备和墙壁。如果你希望信标默认保持完好，并通过事件来决定它是被强盗占领，还是被摧毁并被怪物肆虐，这会很有用。

## 属性 {#attributes}

| 属性                      | 类型  | 默认值 | 描述                                                                                |
| ------------------------- | ----- | ------ | ----------------------------------------------------------------------------------- |
| DisconnectWireProbability | float | 0      | 断开线路的概率（0.5 = 每条线路有 50% 的几率断开，1 = 所有线路断开）。               |
| DamageWallProbability     | float | 0      | 墙壁区段漏水的概率（0.5 = 每个墙壁区段有 50% 的几率产生漏水，1 = 所有墙壁都漏水）。 |
| DamageDeviceProbability   | float | 0      | 设备受损的概率（0.5 = 每个设备有 50% 的几率受损，1 = 所有设备都受损）。             |



