---
lang: zh
title: "IdCard"
---

# IdCard


## 属性 {#attributes}

| 属性                        | 类型              | 默认值    | 描述 |
| --------------------------- | ----------------- | --------- | ---- |
| TeamID                      | CharacterTeamType | None      |      |
| SubmarineSpecificID         | int               | 0         |      |
| RestrictToSpecificSubmarine | bool              | true      |      |
| OwnerTags                   | string            | ""        |      |
| 描述                        | string            | ""        |      |
| OwnerName                   | string            | ""        |      |
| OwnerNameLocalized          | string            | ""        |      |
| OwnerJobId                  | Identifier        | ""        |      |
| OwnerHairIndex              | int               | -1        |      |
| OwnerBeardIndex             | int               | -1        |      |
| OwnerMoustacheIndex         | int               | -1        |      |
| OwnerFaceAttachmentIndex    | int               | -1        |      |
| OwnerHairColor              | Color             | "#ffffff" |      |
| OwnerFacialHairColor        | Color             | "#ffffff" |      |
| OwnerSkinColor              | Color             | "#ffffff" |      |
| OwnerSheetIndex             | Vector2           | "0,0"     |      |

此组件还支持以下组件定义的属性：[Pickable](Pickable.md), [ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="idcard" category="Equipment" Tags="smallitem,identitycard" cargocontaineridentifier="metalcrate">
  <IdCard slots="Card,Any" msg="ItemMsgPickUpSelect" />
  [...]
</Item>
```

