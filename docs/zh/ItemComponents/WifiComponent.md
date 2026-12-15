---
lang: zh
title: "WifiComponent"
---

# WifiComponent


## 属性 {#attributes}

| 属性                         | 类型              | 默认值 | 描述                                                                                                                                                   |
| ---------------------------- | ----------------- | ------ | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| TeamID                       | CharacterTeamType | None   | WiFi 组件只能与具有相同 Team ID 的组件通信。                                                                                                           |
| Range                        | float             | 20000  | 接收者必须离此 WiFi 组件多近才能接收到信号。                                                                                                           |
| Channel                      | int               | 0      | WiFi 组件只能与使用相同频道的组件通信。                                                                                                                |
| AllowCrossTeamCommunication  | bool              | false  | 该组件能否与另一队伍潜艇中的 WiFi 组件通信（例如战斗任务中的敌方潜艇、重生穿梭艇）。需要在发送信号的组件和接收信号的组件上都启用。                     |
| LinkToChat                   | bool              | false  | 如果启用，从另一个已链接聊天的 WiFi 组件接收到的任何信号都会以聊天消息的形式显示在持有该物品的玩家的聊天框中。                                         |
| MinChatMessageInterval       | float             | 1      | 信号之间需经过多少秒才会在聊天框中显示一条消息。不建议将其设为非常低的值，因为如果存在持续发送信号的已链接聊天的 WiFi 组件，可能会产生过多的聊天消息。 |
| DiscardDuplicateChatMessages | bool              | false  | 若设为 true，组件仅在接收到的信号发生变化时才创建聊天消息。                                                                                            |

此组件还支持以下组件定义的属性：[ItemComponent](ItemComponent.md)


## 示例 {#example}
```xml
<Item identifier="wificomponent" category="Electrical" Tags="smallitem,signal,circuitboxcomponent" maxstacksize="32" maxstacksizecharacterinventory="8" cargocontaineridentifier="metalcrate" scale="0.5" impactsoundtag="impact_metal_light" isshootable="true" GrabWhenSelected="true" signalcomponentcolor="#6e514e">
  <WifiComponent canbeselected="true" MinChatMessageInterval="1.0" DiscardDuplicateChatMessages="true" />
  <ConnectionPanel selectkey="Action" canbeselected="true" msg="ItemMsgRewireScrewdriver" hudpriority="10">
    <GuiFrame relativesize="0.2,0.32" minsize="400,350" maxsize="480,420" anchor="Center" style="ConnectionPanel" />
    <RequiredItem items="screwdriver" type="Equipped" />
    <input name="signal_in" displayname="connection.signalin" />
    <output name="signal_out" displayname="connection.signalout" />
    <input name="set_channel" displayname="connection.setchannel" />
  </ConnectionPanel>
  [...]
</Item>
```

