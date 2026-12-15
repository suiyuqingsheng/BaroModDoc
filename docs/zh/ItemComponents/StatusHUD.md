---
lang: zh
title: "StatusHUD"
---

# StatusHUD


## 属性 {#attributes}

| 属性               | 类型  | 默认值          | 描述                                                                         |
| ------------------ | ----- | --------------- | ---------------------------------------------------------------------------- |
| Range              | float | 500             | How close to a target the user must be to see their health data (in pixels). |
| FadeOutRange       | float | 50              | The range within which the health info texts fades out.                      |
| ThermalGoggles     | bool  | false           |                                                                              |
| DebugWiring        | bool  | false           |                                                                              |
| ShowPlantInfo      | bool  | false           |                                                                              |
| ShowDeadCharacters | bool  | true            |                                                                              |
| ShowTexts          | bool  | true            | Shows the detailed character health state info.                              |
| OverlayColor       | Color | "72,119,72,120" |                                                                              |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="thermalgoggles" scale="0.5" category="Equipment" tags="smallitem" allowasextracargo="true" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light">
  <StatusHUD drawhudwhenequipped="true" overlaycolor="176,0,0,120" range="3000" thermalgoggles="true" showdeadcharacters="false" showtexts="false" />
  [...]
</Item>
```

