---
lang: zh
title: "LightComponent"
---

# LightComponent


## 属性 {#attributes}

| 属性                   | 类型    | 默认值            | 描述                                                                                                                                                 |
| ---------------------- | ------- | ----------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| Range                  | float   | 100               | 发射光的范围。数值越高，性能开销越大。                                                                                                               |
| CastShadows            | bool    | true              | 当来自此光源的光照射到结构时，结构是否投射阴影。禁用阴影可提高游戏性能，建议用于短范围的光源。设置为绘制在潜艇后方的光无论此设置如何都不会投射阴影。 |
| DrawBehindSubs         | bool    | false             | 绘制在潜艇后方的光不会投射任何阴影，且绘制速度比投射阴影的光快得多。建议对潜艇外壳外的装饰灯启用此项。                                               |
| ZapSoundTag            | string  | "zap"             | 当灯因低电压而闪烁时播放的声音标签（在 sounds.xml 中定义）。                                                                                         |
| IsOn                   | bool    | false             | 灯当前是否亮着。                                                                                                                                     |
| Flicker                | float   | 0                 | 灯闪烁的剧烈程度。0 = 不闪烁，1 = 灯会在完全熄灭和最大亮度之间交替。                                                                                 |
| FlickerSpeed           | float   | 1                 | 灯闪烁的速度。                                                                                                                                       |
| PulseFrequency         | float   | 0                 | 灯脉动的速度（以 Hz 为单位）。0 = 不闪烁。                                                                                                           |
| PulseAmount            | float   | 0                 | 灯脉动的程度。0 = 完全不脉动，1 = 在最大亮度和熄灭之间交替。                                                                                         |
| BlinkFrequency         | float   | 0                 | 灯开关闪烁的速度（以 Hz 为单位）。0 = 不闪烁。                                                                                                       |
| LightColor             | Color   | "255,255,255,255" | 发射光的颜色（R,G,B,A）。                                                                                                                            |
| IgnoreContinuousToggle | bool    | false             | 若启用，组件将忽略在开关输入中收到的连续信号（即连续信号只会使其切换一次）。                                                                         |
| AlphaBlend             | bool    | true              | 除了在光照贴图中渲染之外，是否还在物品上使用 Alpha 混合绘制光精灵？可用于让光精灵更加突出。                                                          |
| LightOffset            | Vector2 | "0,0"             | 光相对于物品位置的偏移量（以像素为单位）。                                                                                                           |
| PlantLight             | float   | 0                 | 此光源发射的植物光照量。0 = 无。                                                                                                                     |
| LightSpriteScale       | float   | 1                 | 光精灵的缩放比例。                                                                                                                                   |

此组件还支持以下组件定义的属性：[Powered](Powered.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="lightcomponent" category="Electrical" Tags="smallitem,lightcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" CanFlipY="true">
  <LightComponent canbeselected="true" color="255,0.0,0.0,127" alphablend="true" castshadows="false">
    <LightTexture texture="Content/Lights/pointlight_bounce.png" origin="0.5,0.5" />
    <sprite texture="Content/Items/Electricity/signalcomp.png" sourcerect="228,3,23,24" origin="0.38,0.5" />
  </LightComponent>
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="toggle" displayname="connection.togglestate" />
    <input name="set_state" displayname="connection.setstate" />
    <input name="set_color" displayname="connection.setcolor" />
  </ConnectionPanel>
  [...]
</Item>
```

