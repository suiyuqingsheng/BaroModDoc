---
lang: zh
title: "PowerTransfer"
---

# PowerTransfer


## 属性 {#attributes}

| 属性            | 类型   | 默认值 | 描述                                                                                                          |
| --------------- | ------ | ------ | ------------------------------------------------------------------------------------------------------------- |
| CanBeOverloaded | bool   | true   | 向电网输送过多功率时物品是否会受损。                                                                          |
| OverloadVoltage | float  | 2      | 相对于负载，向电网输送多少功率后物品才开始受损。例如值为 2 表示电网接收的功率必须达到电网中设备消耗量的两倍。 |
| FireProbability | float  | 0.15   | 物品损坏时引发火灾的概率。                                                                                    |
| ZapSoundTag     | string | "zap"  | 物品因过压而损坏时播放的声音标签（定义于 sounds.xml）。                                                       |
| Overload        | bool   | false  | 物品当前是否过载。专供 StatusEffect 条件判断使用（不建议在 XML 中设置该值）。                                 |

此组件还支持以下组件定义的属性：[Powered](Powered.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="dockingport" tags="dock" category="misc" subcategory="doorsandhatches" linkable="true" indestructible="true" scale="0.5" requirecursorinsidetrigger="true" requirebodyinsidetrigger="false">
  <PowerTransfer CanBeOverloaded="false" FireProbability="0.0" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem identifier="screwdriver" type="Equipped" />
    <input name="toggle" displayname="connection.togglestate" />
    <input name="set_state" displayname="connection.setstate" />
    <output name="power" displayname="connection.power" maxwires="6" maxplayerconnectablewires="5" />
    <output name="state_out" displayname="connection.stateout" fallbackdisplayname="connection.signalout" />
    <output name="proximity_sensor" displayname="connection.dockingproximitysensor" fallbackdisplayname="label.readytodock" />
    <output name="on_dock" displayname="connection.ondock" />
    <output name="on_undock" displayname="connection.onundock" />
  </ConnectionPanel>
  [...]
</Item>
```

