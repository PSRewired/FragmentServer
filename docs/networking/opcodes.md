# Fragment OpCodes
___

OpCodes used by the game client inside of `Data` messages. These were taken from the client itself, so some of them are not
implemented by this server. OpCodes that are only used by the Area Server are not listed.

## Reading the Tables
- All values are big-endian. See [Message Encoding](encoding.md) for strings
- `cstr` is a null-terminated string. `char[n]` is a fixed-length string
- Fields without a name have not been identified yet
- An empty `Data` column means that the message has no payload, or that the game does not read it

## Login
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x78AB | Game | Logon request | `u16 clientType` |
| 0x78AC | Server | Logon accepted, the game responds with `0x7000` |  |
| 0x78AD | Server | Logon rejected | `u16 reason` |
| 0x7000 | Game | Logon repeat | `u16 clientType, u16 length, u8 data[]` |
| 0x7001 | Server | Logon success | `u16 playerId` |
| 0x7002 | Server | Logon failed | `u16 reason` |
| 0x7423 | Game | Disk authorization | `cstr, cstr` |
| 0x7424 | Server | Disk authorization success |  |
| 0x7425 | Server | Disk authorization failed | `u16 reason` |
| 0x7426 | Game | Save ID | `cstr saveId` |
| 0x7427 | Server | Save ID success | `u32 accountId, u8 messageLength, char message[258]` |
| 0x7428 | Server | Save ID needs confirmation, the game responds with `0x7429` |  |
| 0x7429 | Game | Save ID confirmation |  |
| 0x742A | Server | Save ID confirmed, same as `0x7427` | `u32 accountId, u8 messageLength, char message[258]` |
| 0x744A | Game | Return to desktop |  |
| 0x744B | Server | Return to desktop success |  |
| 0x744C | Server | Return to desktop failed |  |
| 0x7876 | Game | DataCom | `cstr, cstr, u8, u8` |
| 0x7877 | Server | DataCom success |  |
| 0x7878 | Server | DataCom failed |  |

## Characters
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x742B | Game | Register character | See `CharacterInfo.cs` |
| 0x742C | Server | Register success | `u8 guildStatus, u16 guildId` |
| 0x742D | Server | Register needs confirmation, the game responds with `0x742E` |  |
| 0x742E | Game | Register confirmation |  |
| 0x742F | Server | Register confirmed, same as `0x742C` | `u8 guildStatus, u16 guildId` |
| 0x7432 | Game | Unregister character | `u8 slot, cstr saveId` |
| 0x7433 | Server | Unregister success |  |
| 0x7434 | Server | Unregister failed |  |
| 0x789F | Game | Select character | `cstr, cstr, u8 slot, cstr` |
| 0x78A0 | Server | Select success, the game responds with `0x78A2` | `u64 timestamp` |
| 0x78A1 | Server | Select failed |  |
| 0x78A2 | Game | Select confirmation, same as `0x789F` | `cstr, cstr, u8 slot, cstr` |
| 0x78A3 | Server | Select confirmed | `u64 timestamp` |
| 0x78A4 | Server | Select confirmation failed |  |

## Lobbies and Chat Rooms
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x7500 | Game | Lobby menu | `u16 categoryId` |
| 0x7501 | Server | Category count | `u16 count` |
| 0x7502 | Server | Menu failed |  |
| 0x7503 | Server | Category entry | `u16 id, cstr name` |
| 0x7504 | Server | Lobby count | `u16 count` |
| 0x7505 | Server | Lobby entry | `u16 id, cstr name, u16 playerCount, u16` |
| 0x7406 | Game | Chat room list |  |
| 0x7407 | Server | Chat room count | `u16, u16 count` |
| 0x7408 | Server | Chat room entry | `u16 id, cstr name, u16 hasPassword, u16 isCreated, u16 playerCount, u16 status` |
| 0x7412 | Game | Create chat room | `u16 id, cstr name` |
| 0x7413 | Server | Create success |  |
| 0x7414 | Server | Create failed |  |
| 0x7415 | Game | Create chat room with password | `u16 id, cstr name, cstr password` |
| 0x7416 | Server | Create with password success |  |
| 0x7417 | Server | Create with password failed |  |
| 0x7006 | Game | Enter room | `u16 roomId, u16 roomType, cstr password` (password rooms only) |
| 0x7007 | Server | Enter success, followed by a `0x7009` per member | `u16 memberCount` |
| 0x785E | Server | Guild room info | `u16` |
| 0x7405 | Server | Enter main lobby failed | `u16 reason` |
| 0x740B | Server | Enter chat room failed | `u16 reason` |
| 0x740E | Server | Enter chat room failed | `u16 reason` |
| 0x741A | Server | Enter guild room failed | `u16 reason` |
| 0x7009 | Both | Member status. The game only sends `data` | `u16 playerIndex, u16 length, u8 data[]` |
| 0x700A | Server | Member left | `u16 playerIndex` |
| 0x7444 | Game | Exit room |  |
| 0x7445 | Server | Exit success |  |
| 0x7446 | Server | Exit failed |  |
| 0x7862 | Both | Chat message. `id` is the room when sent, player index when received | `u16 id, u16 length, u8 style[], u16 textLength, char text[]` |
| 0x788C | Both | Private message. `playerIndex` is the target when sent, sender when received | `u16 roomId, u16 playerIndex, u16 length, u8 style[], u16 textLength, char text[]` |
| 0x781F | Server | Player is now the room master |  |
| 0x7822 | Game | Kick a player from the room | `u16 playerIndex, u8 duration` |
| 0x7823 | Server | Kick success |  |
| 0x7824 | Server | Kick failed |  |
| 0x7827 | Server | Player was kicked from the room | `u8 duration` |
| 0x78AA | Server | Guild was dissolved |  |
| 0x701C | Server | Message relayed from another player | `u16 sender, u8 data[]` |

## Area Servers
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x7841 | Game | Open server browser |  |
| 0x7842 | Server | Open success |  |
| 0x7843 | Server | Open failed |  |
| 0x7506 | Game | Server list | `u16 categoryId` |
| 0x7507 | Server | Category count | `u16 count` |
| 0x7508 | Server | List failed |  |
| 0x7509 | Server | Category entry | `u16 id, cstr name` |
| 0x750A | Server | Server count | `u16 count` |
| 0x750B | Server | Server entry | `cstr key, u32 ip, u16 port, cstr name, u16 level, u16 status, u16 playerCount, u8 state, u32 id[2]` |
| 0x7847 | Server | Add/Update a server while the browser is open | `cstr key, u32 ip, u16 port, cstr name, u16 level, u16 status, u8 state, u16 playerCount, u32 id[2]` |
| 0x7863 | Server | Remove a server while the browser is open | `cstr key, u32 id[2]` |
| 0x7844 | Game | Close server browser |  |
| 0x7845 | Server | Close success |  |
| 0x7846 | Server | Close failed |  |
| 0x7858 | Game | Favorite server lookup | `cstr key` |
| 0x7859 | Server | Favorite found | `u32 ip, u16 port, cstr name, u16 level, u16 status, u8 state, u16 playerCount, u32 id[2]` |
| 0x785A | Server | Favorite not found |  |

## Guilds
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x7733 | Game | Guild menu | `u16 menuId` |
| 0x7734 | Server | Category count | `u16 count` |
| 0x7735 | Server | Menu failed |  |
| 0x7736 | Server | Category entry | `u16 id, cstr name` |
| 0x7737 | Server | Guild count | `u16 count` |
| 0x7738 | Server | Guild entry | `u16 id, cstr name` |
| 0x7739 | Game | Guild info | `u16 guildId` |
| 0x7740 | Server | Guild info success | `cstr name, cstr createdAt, cstr leader, u16 memberCount, u16 classCounts[6], u16 averageLevel, u32 gold, u32 silver, u32 bronze, u32 gp, cstr description, char emblem[514]` |
| 0x7741 | Server | Guild info failed |  |
| 0x772C | Game | View guild | `u16 guildId` |
| 0x772D | Server | View guild success | `cstr name, cstr createdAt, cstr leader, u16 memberCount, u16 classCounts[6], u16 averageLevel, u32 gold, u32 silver, u32 bronze, u32 gp, cstr description, char emblem[514], u32 memberItems, u32 generalItems, u32 membersJoined` |
| 0x772E | Server | View guild failed |  |
| 0x789C | Game | Logged in members | `u16 guildId` |
| 0x789D | Server | Logged in members success, same as `0x772D` | `cstr name, cstr createdAt, cstr leader, u16 memberCount, u16 classCounts[6], u16 averageLevel, u32 gold, u32 silver, u32 bronze, u32 gp, cstr description, char emblem[514], u32 memberItems, u32 generalItems, u32 membersJoined` |
| 0x789E | Server | Logged in members failed |  |
| 0x7600 | Game | Create guild | `cstr name, cstr description, char emblem[514]` |
| 0x7601 | Server | Create success | `u16 guildId` |
| 0x7602 | Server | Create failed |  |
| 0x761C | Game | Update guild | `u16 guildId, cstr name, cstr description, char emblem[514]` |
| 0x761D | Server | Update success |  |
| 0x761E | Server | Update failed |  |
| 0x7610 | Game | Member list | `u16 categoryId` |
| 0x7611 | Server | Category count | `u16 count` |
| 0x7612 | Server | Member list failed |  |
| 0x7613 | Server | Category entry | `u16 id, cstr name` |
| 0x7614 | Server | Member count | `u16 count` |
| 0x7615 | Server | Member entry | `cstr name, u8 class, u16 level, cstr greeting, u8 isOnline, u32 modelId, u32 memberId, u8 guildStatus` |
| 0x7603 | Game | Send invite | `u16 playerIndex` |
| 0x7604 | Server | Invite failed, sent to the inviter | `u16 reason` |
| 0x7606 | Server | Invite received, sent to the invitee | `u16 playerIndex, u16 guildId` |
| 0x7607 | Game | Invite response (`0x7608` or `0x7609`) | `u16 response` |
| 0x7608 | Server | Invite accepted, sent to the inviter |  |
| 0x7609 | Server | Invite declined, sent to the inviter |  |
| 0x760A | Server | Invite response failed, sent to the invitee | `u16 reason` |
| 0x761F | Server | Guild joined, sent to the invitee | `u16 guildId` |
| 0x7620 | Server | Invite declined or cancelled, sent to the invitee |  |
| 0x7616 | Game | Leave guild |  |
| 0x7617 | Server | Leave success |  |
| 0x7618 | Server | Leave failed |  |
| 0x7619 | Game | Dissolve guild |  |
| 0x761A | Server | Dissolve success |  |
| 0x761B | Server | Dissolve failed |  |
| 0x7864 | Game | Kick member | `u32 memberId` |
| 0x7865 | Server | Kick success |  |
| 0x7866 | Server | Kick failed |  |
| 0x788D | Game | Reassign guild master | `u32 memberId` |
| 0x788E | Server | Reassign success |  |
| 0x788F | Server | Reassign failed |  |

## Guild Shops
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x7722 | Game | Guild shop list | `u16 categoryId` |
| 0x7723 | Server | Category count | `u16 count` |
| 0x7724 | Server | Shop list failed |  |
| 0x7725 | Server | Category entry | `u16 id, cstr name` |
| 0x7726 | Server | Shop count | `u16 count` |
| 0x7727 | Server | Shop entry | `u16 guildId, cstr name, u16` |
| 0x771E | Game | Item catalog | `u32 itemId` |
| 0x771F | Server | Catalog count | `u16 count` |
| 0x7720 | Server | Catalog entry | `u32 shopId, cstr name, u32 itemId, u16 quantity, u32 price` |
| 0x7721 | Server | Catalog failed |  |
| 0x772F | Game | General items | `u16 guildId` |
| 0x7730 | Server | General item count | `u16 count` |
| 0x7731 | Server | General item entry | `u32 itemId, u16 quantity, u32 price` |
| 0x7732 | Server | General items failed |  |
| 0x7708 | Game | Member items | `u16 guildId` |
| 0x7709 | Server | Member item count | `u16 count` |
| 0x770A | Server | Member item entry | `u32 itemId, u16 quantity, u32 price` |
| 0x770B | Server | Member items failed |  |
| 0x7728 | Game | Shop item list | `u16 guildId` |
| 0x7729 | Server | Shop item count | `u16 count` |
| 0x772A | Server | Shop item entry | `u32 itemId, u16 quantity, u32 price, u32 memberPrice, u8 forGeneral, u8 forMember` |
| 0x772B | Server | Shop item list failed |  |
| 0x770C | Game | Purchase item | `u16 guildId, u32 itemId, u16 quantity, u32 price` |
| 0x770D | Server | Purchase success | `u16 quantity` |
| 0x7702 | Game | Donate item | `u16 guildId, u32 itemId, u16 quantity` |
| 0x7704 | Server | Donate success, current item price | `u32 generalPrice, u32 memberPrice` |
| 0x7703 | Game | Set price of a donated item | `u32 generalPrice, u32 memberPrice, u8 forGeneral, u8 forMember` |
| 0x7705 | Server | Item added | `u16 quantity` |
| 0x7712 | Game | Update item | `u16 guildId, u32 itemId, s32 generalPrice, s32 memberPrice, u8 forGeneral, u8 forMember` |
| 0x7713 | Server | Update success |  |
| 0x7714 | Server | Update failed |  |
| 0x7710 | Game | Withdraw item | `u16 guildId, u32 itemId, u16 quantity` |
| 0x7711 | Server | Withdraw success | `u16 quantity` |
| 0x7700 | Game | Donate coins | `u16 guildId, u16 gold, u16 silver, u16 bronze` |
| 0x7701 | Server | Donate coins success | `u16 gold, u16 silver, u16 bronze` |
| 0x770E | Game | Withdraw GP | `u16 guildId, u32 amount` |
| 0x770F | Server | Withdraw GP success | `u32 amount` |
| 0x7879 | Game | Donation settings | `u16, u32, u32` |
| 0x787A | Server | Donation settings success | `u32, u32` |
| 0x787B | Game | Unknown, sent after donating an item | `u16 guildId` |
| 0x787C | Server | `0x787B` success |  |
| 0x787D | Server | `0x787B` failed |  |

## Mail
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x7867 | Game | Check for mail | `u32 accountId` |
| 0x7868 | Server | Check success | `u32 unreadCount` |
| 0x7869 | Server | Check failed |  |
| 0x7803 | Game | Mail list | `u32 accountId, s32, s32` |
| 0x7804 | Server | Mail count | `u32 count` |
| 0x7805 | Server | Mail list failed |  |
| 0x788A | Server | Mail entry | `u32 mailId, s32 replyToId, u64 timestamp, u8, u32 senderId, char sender[18], u32 recipientId, char recipient[18], char subject[128]` |
| 0x7806 | Game | Mail content | `u32 accountId, u32 mailId` |
| 0x7807 | Server | Mail content success | `u32, s16, char content[1202], char avatar[130]` |
| 0x7808 | Server | Mail content failed |  |
| 0x7800 | Game | Send mail | `s32 replyToId, u32 recipientId, char recipient[18], u32 senderId, char sender[18], char subject[128], char content[1202], char avatar[130]` |
| 0x7801 | Server | Send success | `u32 mailId` |
| 0x7802 | Server | Send failed |  |
| 0x7809 | Game | Send guild mail | `u16 guildId, u32 senderId, char sender[18], char subject[128], char content[1202], char avatar[130]` |
| 0x780A | Server | Send guild mail success | `u32 mailId` |
| 0x780B | Server | Send guild mail failed |  |

## BBS
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x786A | Game | Check for new posts |  |
| 0x786B | Server | Check success | `u64 timestamp` |
| 0x786C | Server | Check failed |  |
| 0x7848 | Game | BBS menu | `u16 categoryId` |
| 0x7849 | Server | Category count | `u16 count` |
| 0x784A | Server | Menu failed |  |
| 0x784B | Server | Category entry | `u16 id, cstr name` |
| 0x784C | Server | Thread count | `u16 count` |
| 0x784D | Server | Thread entry | `u32 threadId, char title[50], u64 timestamp` |
| 0x7818 | Game | Thread details | `u32 threadId` |
| 0x7819 | Server | Post count | `u32 count` |
| 0x781A | Server | Post entry | `u32 postId, u32, u64 timestamp, char username[80], char title[50]` |
| 0x781B | Server | Thread details failed |  |
| 0x781C | Game | Post content | `u32, u32` |
| 0x781D | Server | Post content success | `u32 postId, char content[602]` |
| 0x781E | Server | Post content failed |  |
| 0x780F | Game | Check if a thread can be created | `char title[50]` |
| 0x7810 | Server | Check success | `u32` |
| 0x7811 | Server | Check failed | `u16 reason` |
| 0x7812 | Game | Create post | `u32 threadId, char username[80], char title[50], char content[602]` |
| 0x7813 | Server | Create success | `u32` |
| 0x7814 | Server | Create failed |  |

## News
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x786D | Game | Check for news |  |
| 0x786E | Server | Check success | `u64 timestamp` |
| 0x786F | Server | Check failed |  |
| 0x784E | Game | News menu | `u16 categoryId` |
| 0x784F | Server | Category count | `u16 count` |
| 0x7850 | Server | Menu failed |  |
| 0x7851 | Server | Category entry | `u16 id, cstr name` |
| 0x7852 | Server | Article count | `u16 count` |
| 0x7853 | Server | Article entry | `u16 id, char title[34], char content[602], u64 createdAt, u64 updatedAt, u16 layout` |
| 0x7854 | Game | Article image | `u16 id` |
| 0x7855 | Server | Image size | `u32 imageSize, u16 chunkCount` |
| 0x7856 | Server | [Image data](encoding.md#image-encoding) | `u16 chunk, u32 length, u8 data[]` |
| 0x7857 | Server | Image failed |  |

## Rankings
| OpCode | Sent By | Description | Data |
|--------|---------|-------------|------|
| 0x787E | Game | Upload ranking stats | `u32, u16[3], u32[10]` |
| 0x787F | Server | Upload success |  |
| 0x7880 | Server | Upload failed |  |
| 0x7832 | Game | Ranking list | `u16 categoryId` |
| 0x7833 | Server | Category count | `u16 count` |
| 0x7834 | Server | List failed |  |
| 0x7835 | Server | Category entry | `u16 id, cstr name` |
| 0x7836 | Server | Entry count | `u8, cstr, u16 count` |
| 0x7837 | Server | Entry | `cstr name, u32 id` |
| 0x7838 | Game | Player details | `u32 id` |
| 0x7839 | Server | Player details success | `cstr name, u8 class, u16 level, cstr greeting, cstr guildName, u32 modelId, u8 isOnline, u16, u8 guildStatus` |
| 0x783A | Server | Player details failed |  |
| 0x783B | Game | Guild details | `u32 id` |
| 0x783C | Server | Guild details success | `cstr, char[514], cstr, u16[8], u32[4], cstr, cstr, u8, u16, cstr, u32` |
| 0x783D | Server | Guild details failed |  |
| 0x783E | Game | Area server details | `u32 id` |
| 0x783F | Server | Area server details success | `cstr, u32, u16, cstr, u16, u16, u8, u32[2], u8, u16` |
| 0x7840 | Server | Area server details failed |  |

## Constants

### Client Types
| Value | Description |
|-------|-------------|
| 0x7430 | Game |
| 0x7431 | Area Server |

### Room Types
| Value | Description |
|-------|-------------|
| 0x7403 | Main lobby |
| 0x7409 | Chat room |
| 0x740C | Chat room with password |
| 0x7418 | Guild room |

### News Article Layouts
| Value | Description |
|-------|-------------|
| 0 | Image to the right of the text |
| 1 | Image to the left of the text |
| 2 | Image above the text |
| 3 | Image below the text |

### Kick Durations
| Value | Description |
|-------|-------------|
| 0 | 3 minutes |
| 1 | 30 minutes |
| 2 | 3 hours |

### Guild Invite Failure Reasons
| Value | Used By | Description |
|-------|---------|-------------|
| 0x7605 | `0x7604` | Player is busy with another invite |
| 0x760B | `0x760A` | Not invited |
| 0x760C | `0x7604` | Player invited themselves |
| 0x760D | `0x7604`, `0x760A` | Player left the room |
| 0x760E | `0x7604`, `0x760A` | Failed to add member |
| 0x7621 | `0x7604` | Too many members |
| 0x7622 | `0x7604` | Already in the guild |

### Enter Room Failure Reasons
| Value | Used By | Description |
|-------|---------|-------------|
| 0x740F | `0x740E` | Wrong password |
| 0x7410 | `0x740B`, `0x740E` | Room is over capacity |
| 0x7411 | `0x740B`, `0x740E` | Room does not exist |
| 0x741B | `0x741A` | Guild was disbanded |
| 0x741C | `0x741A` | Room does not exist |
| 0x7820 | `0x740B`, `0x740E` | Player was kicked and is still in penalty time |
| 0x7890 | `0x740B`, `0x740E` | Room is not configured |

### Other Failure Reasons
The game checks for these values, but their meaning is not known.

| OpCode | Values |
|--------|--------|
| 0x7002 | `0x8000`, `0x8001` |
| 0x7425 | `0x7892`, `0x7893`, `0x7894` |
| 0x7811 | `0x788A`, `0x788B`, `0x7891` |
| 0x78AD | `0x78B3`, `0x78B4` |
