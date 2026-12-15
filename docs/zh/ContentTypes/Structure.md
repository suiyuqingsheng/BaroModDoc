---
lang: zh
title: "Structure"
---

# Structure
<sup>相关文件： [[Shared:StructureFile.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/ContentManagement/ContentFile/StructureFile.cs) [[Shared:StructurePrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/StructurePrefab.cs) [[Shared:MapEntityPrefab.cs]](https://github.com/Regalis11/Barotrauma/blob/master/Barotrauma/BarotraumaShared/SharedSource/Map/MapEntityPrefab.cs)</sup>

*本页面由程序自动生成。*

- **核心内容包必需：** 是



## 子元素 {#child-elements}
- `sprite`
- `backgroundsprite`
- `decorativesprite`


## 属性 {#attributes}

| 属性                     | 类型            | 默认值            | 描述                                                                                                                      |
| ------------------------ | --------------- | ----------------- | ------------------------------------------------------------------------------------------------------------------------- |
| Body                     | bool            | false             | 结构是否拥有物理体？                                                                                                      |
| BodyRotation             | float           | 0                 | 物理体的旋转角度（以度为单位）。                                                                                          |
| BodyWidth                | float           | 0                 | 物理体的宽度（以像素为单位）。                                                                                            |
| BodyHeight               | float           | 0                 | 物理体的高度（以像素为单位）。                                                                                            |
| BodyOffset               | Vector2         | "0.0,0.0"         | 物理体相对结构中心的偏移（以像素为单位）。                                                                                |
| Platform                 | bool            | false             | 结构是否为平台（即玩家可以穿过的“地板”）？仅在结构拥有物理体时相关。                                                      |
| AllowAttachItems         | bool            | false             | 是否可以将信号组件之类的物品附着在此结构上？在装饰性背景墙之类的结构上应启用。                                            |
| AllowRotatingInEditor    | bool            | true              | 结构是否可以在潜艇编辑器中旋转？                                                                                          |
| MinHealth                | float           | 0                 |                                                                                                                           |
| Health                   | float           | 100               |                                                                                                                           |
| IndestructibleInOutposts | bool            | true              | 结构用于前哨站时是否应不可摧毁？                                                                                          |
| CastShadow               | bool            | false             | 当启用 LOS 时，结构是否应投射阴影并阻挡视野？                                                                             |
| StairDirection           | Direction       | None              | 使结构作为楼梯使用。                                                                                                      |
| StairAngle               | float           | 45                | 楼梯的角度（以度为单位）。仅在 StairDirection 不为 None 时相关。                                                          |
| NoAITarget               | bool            | false             | 如果启用，怪物将无法以该结构为目标。                                                                                      |
| Size                     | Vector2         | "0,0"             | 结构的大小（以像素为单位）。如果未设置，则根据属性 width 和 height 确定大小；如果这些也未定义，则根据结构精灵的大小确定。 |
| DamageSound              | string          | ""                | 当有东西损伤墙面时播放的声音的标签。                                                                                      |
| DamageParticle           | string          | "shrapnel"        | 当有东西损伤墙面时发射的粒子的标识符。                                                                                    |
| TextureScale             | Vector2         | "1.0, 1.0"        |                                                                                                                           |
| ResizeHorizontal         | bool            | false             |                                                                                                                           |
| ResizeVertical           | bool            | false             |                                                                                                                           |
| 描述                     | LocalizedString | ""                |                                                                                                                           |
| AllowedUpgrades          | string          | ""                |                                                                                                                           |
| HideInMenus              | bool            | false             |                                                                                                                           |
| HideInEditors            | bool            | false             |                                                                                                                           |
| Subcategory              | string          | ""                |                                                                                                                           |
| Linkable                 | bool            | false             |                                                                                                                           |
| SpriteColor              | Color           | "1.0,1.0,1.0,1.0" |                                                                                                                           |
| Scale                    | float           | 1                 |                                                                                                                           |



