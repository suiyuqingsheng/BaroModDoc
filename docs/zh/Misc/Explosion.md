---
lang: zh
title: "Explosion"
---

# Explosion


## Explosion
爆炸是可以伤害角色、物品和结构的范围效果攻击。

此类型还支持以下定义的属性：[Attack](Attack.md)

### 属性 {#attributes}

| 属性                     | 类型     | 默认值                                                                    | 描述                                                                    |
| ------------------------ | -------- | ------------------------------------------------------------------------- | ----------------------------------------------------------------------- |
| force                    | float    | 0                                                                         | 爆炸对角色施加的力的大小。                                              |
| sparks                   | bool     | 同 showEffects                                                            | 爆炸发生时是否创建火花粒子效果。                                        |
| shockwave                | bool     | 同 showEffects                                                            | 爆炸发生时是否创建冲击波粒子效果。                                      |
| flames                   | bool     | 同 showEffects                                                            | 爆炸发生时是否创建火焰粒子效果。                                        |
| underwaterBubble         | bool     | 同 showEffects                                                            | 爆炸发生时是否创建水下气泡粒子效果。                                    |
| smoke                    | bool     | 同 showEffects                                                            | 爆炸发生时是否创建烟雾粒子效果。                                        |
| playTinnitus             | bool     | 同 showEffects                                                            | 爆炸是否对受到影响的玩家播放耳鸣音效。                                  |
| applyFireEffects         | bool     | 若 showEffects 为 true 且 flames 未显式设为 false 则为 true，否则为 false | 爆炸是否对其击中的物品执行 'OnFire' 状态效果。                          |
| ignoreFireEffectsForTags | string[] | []                                                                        | 爆炸在施加火焰效果时忽略的物品标签列表。                                |
| ignoreCover              | bool     | false                                                                     | 设为 true 时，当目标位于坚固物体后方，爆炸不会减少伤害。                |
| OnlyInside               | bool     | false                                                                     | 爆炸是否只影响潜艇内的角色。                                            |
| OnlyOutside              | bool     | false                                                                     | 爆炸是否只影响潜艇外的角色。                                            |
| flash                    | bool     | 同 showEffects                                                            | 爆炸发生时是否创建闪光效果。                                            |
| flashDuration            | float    | 0.05                                                                      | 爆炸产生的光源持续的时间。                                              |
| flashColor               | Color    | LightYellow                                                               | 爆炸产生的光源颜色。                                                    |
| EmpStrength              | float    | 0                                                                         | 爆炸产生的 EMP 效果强度。                                               |
| BallastFloraDamage       | float    | 0                                                                         | 爆炸对压载植物（ballast flora）造成的伤害。                             |
| itemRepairStrength       | float    | 0                                                                         | 爆炸修复物品的程度。                                                    |
| decal                    | string   | ""                                                                        | 爆炸在其上方爆炸的背景结构上创建的贴花标识符。<br/>设为空字符串可禁用。 |
| decalSize,decalsize      | float    | 1                                                                         | 爆炸创建的贴花的相对大小。                                              |
| cameraShake              | float    | 若 showEffects 为 true 则为范围的 10%，否则为 0                           | 镜头震动效果的强度。                                                    |
| cameraShakeRange         | float    | 若 showEffects 为 true 则同攻击范围，否则为 0                             | 镜头震动效果的作用距离。                                                |
| screenColorRange         | float    | 若 showEffects 为 true 则为范围的 10%，否则为 0                           | 屏幕颜色效果可见的距离。                                                |
| screenColor              | Color    | Transparent（透明）                                                       | 在爆炸范围内时应用到玩家屏幕的颜色色调。                                |
| screenColorDuration      | float    | 0.1                                                                       | 屏幕颜色效果的持续时间。                                                |
| flashRange               | float?   | 100                                                                       | 爆炸产生的光源大小。                                                    |
| showEffects              | bool     | true                                                                      | 用于一次性启用所有粒子效果，而无需逐个指定。                            |


