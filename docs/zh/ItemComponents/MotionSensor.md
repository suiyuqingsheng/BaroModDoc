---
lang: zh
title: "MotionSensor"
---

# MotionSensor


## 属性 {#attributes}

| 属性             | 类型       | 默认值 | 描述                                                                                |
| ---------------- | ---------- | ------ | ----------------------------------------------------------------------------------- |
| MotionDetected   | bool       | false  | 物品当前是否检测到移动。用于 StatusEffect 条件判断（在 XML 中设置此值无效）。       |
| Target           | TargetType | Any    | 哪些类型的目标可以触发传感器？                                                      |
| TargetCharacters | string     | ""     | 传感器是否仅对特定角色（物种名称、组或标签）作出反应？若 Target Type 不正确则无效。 |
| IgnoreDead       | bool       | false  | 传感器是否应忽略死亡角色的尸体？                                                    |
| RangeX           | float      | 0      | 水平检测范围。                                                                      |
| RangeY           | float      | 0      | 垂直移动检测范围。                                                                  |
| DetectOffset     | Vector2    | "0,0"  | 相对于物品检测移动的位置。例如，0,100 会检测物品上方 100 个单位处的移动。           |
| UpdateInterval   | float      | 0.1    | 传感器检查附近是否有物体移动的频率。数值越高，性能越好。                            |
| MaxOutputLength  | int        | 200    | 输出字符串的最大长度。警告：较大的值可能导致内存占用过高或网络问题。                |
| Output           | string     | "1"    | 物品检测到移动时输出的信号。                                                        |
| FalseOutput      | string     | "0"    | 物品未检测到移动时输出的信号。                                                      |
| MinimumVelocity  | float      | 0      | 检测器范围内物体的移动速度需达到多少（以 m/s 为单位）。                             |
| DetectOwnMotion  | bool       | true   | 物品自身移动时传感器是否应触发。                                                    |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="alienmotionsensor" category="Alien" subcategory="devices" Tags="alien,alienmotionsensor" scale="0.5" damagedbyexplosions="true" damagedbymeleeweapons="true" damagedbyprojectiles="true" damagedbyrepairtools="true" health="100">
  <MotionSensor range="75" output="0" onlyhumans="true" ignoredead="true" />
  <ConnectionPanel canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10" locked="True" allowingameediting="False">
    <RequiredItem items="screwdriver" type="Equipped" />
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <output name="state_out" displayname="connection.stateout" fallbackdisplayname="connection.signalout" />
    <input name="toggle" displayname="connection.togglestate" />
    <input name="shutdown" displayname="connection.shutdown">
      <StatusEffect type="OnUse" target="This" condition="-100" setvalue="true" />
    </input>
    <input name="set_state" displayname="connection.setstate" />
    <StatusEffect type="OnDamaged" target="this">
      <ParticleEmitter particle="plasmaspark" drawontop="true" particleamount="5" scalemin="0.3" scalemax="0.5" velocitymin="300" velocitymax="800" anglemin="0" anglemax="360" />
      <Sound file="Content/Sounds/Damage/HitMetal2.ogg" range="2000" />
    </StatusEffect>
    <StatusEffect type="OnBroken" target="This" noninteractable="true">
      <ParticleEmitter particle="damagebubbles" drawontop="true" particleamount="5" scalemin="0.5" scalemax="1" anglemin="90" anglemax="90" velocitymin="50" velocitymax="100" />
      <ParticleEmitter particle="ElectricShock" drawontop="true" distancemin="2" distancemax="5" particleamount="1" anglemin="0" anglemax="360" scalemin="0.2" scalemax="0.5" />
    </StatusEffect>
    <StatusEffect type="OnBroken" target="This" targetitemcomponent="MotionSensor" isActive="false" />
  </ConnectionPanel>
  [...]
</Item>
```

