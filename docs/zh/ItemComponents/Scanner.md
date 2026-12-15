---
lang: zh
title: "Scanner"
---

# Scanner


## 属性 {#attributes}

| 属性                     | 类型  | 默认值 | 描述                                                 |
| ------------------------ | ----- | ------ | ---------------------------------------------------- |
| ScanDuration             | float | 1      | 完成扫描所需的时间。                                 |
| ScanTimer                | float | 0      | 扫描的进度。当计时器超过 ScanDuration 时，扫描完成。 |
| ScanRadius               | float | 1      | 扫描成功时扫描器与目标之间允许的最大距离。           |
| AlwaysDisplayProgressBar | bool  | true   | 当物品已被附着时，是否始终显示进度条。               |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="ruinscanner" category="Equipment" Tags="smallitem,scanner" Scale="0.5" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light" isshootable="true">
  <Scanner scanduration="30" scanradius="1000" alwaysdisplayprogressbar="false">
    <StatusEffect type="OnActive" targettype="This">
      <Conditional scantimer="gt 0" />
      <ParticleEmitter particle="scannerwavefx" anglemax="360" particlespersecond="0.5" />
      <ParticleEmitter particle="scannerdot" particlespersecond="0.9" />
    </StatusEffect>
  </Scanner>
  <Holdable selectkey="Action" pickkey="Select" slots="Any,RightHand,LeftHand" msg="itemmsgpickupselect" aimpos="35,-10" handle1="0,0" attachable="true" aimable="true">
    <!--<RequiredItem items="wrench" type="Equipped" />-->
  </Holdable>
  [...]
</Item>
```

