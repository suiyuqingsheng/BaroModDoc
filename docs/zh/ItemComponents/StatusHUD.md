---
lang: zh
title: "StatusHUD"
---

# StatusHUD


## 属性 {#attributes}

| 属性               | 类型  | 默认值          | 描述                                                     |
| ------------------ | ----- | --------------- | -------------------------------------------------------- |
| Range              | float | 500             | 使用者必须离目标多近才能看到其健康数据（以像素为单位）。 |
| FadeOutRange       | float | 50              | 健康信息文本淡出的范围。                                 |
| ThermalGoggles     | bool  | false           |                                                          |
| DebugWiring        | bool  | false           |                                                          |
| ShowPlantInfo      | bool  | false           |                                                          |
| ShowDeadCharacters | bool  | true            |                                                          |
| ShowTexts          | bool  | true            | 显示详细的角色健康状态信息。                             |
| OverlayColor       | Color | "72,119,72,120" |                                                          |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="thermalgoggles" scale="0.5" category="Equipment" tags="smallitem" allowasextracargo="true" cargocontaineridentifier="metalcrate" impactsoundtag="impact_metal_light">
  <StatusHUD drawhudwhenequipped="true" overlaycolor="176,0,0,120" range="3000" thermalgoggles="true" showdeadcharacters="false" showtexts="false" />
  [...]
</Item>
```

