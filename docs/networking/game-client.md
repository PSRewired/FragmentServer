# Game Client
___

How the game handles messages from the lobby server. This was found by disassembling the translated (v4.0) game and has not been
tested against a live client.

## Binaries
- `HACK_00.ELF`: The online game. Contains the networking code and all requests sent to the server
- `DATA/MATCHING.PRG`: Overlay for `HACK_00.ELF` that handles the server's responses. The whole file, including its header,
is loaded at `0x78CB80`
- `HACK_01.ELF`: The offline game. Contains no lobby code

### Points of Interest

| Address | Description |
|---------|-------------|
| 0x002A6700 | Opens the lobby connection using the `hackOnline` key |
| 0x003A7EF0 | Receives and decrypts messages |
| 0x00883D10 | Reads the OpCode of each message |
| 0x003276C0 | Passes the message to the active requests |
| 0x003B7390 - 0x003BBAF0 | One function per request sent to the server |
| 0x0063BB70 - 0x006404F0 | VTables of the request classes |

## Message Handling
- Each request is its own class, and only looks at messages while it is waiting for a response
- Messages that no request is waiting for are ignored
- Requests time out after 1800 ticks. Receiving a message that belongs to the request restarts the timer
- Message length is not validated. If a payload is too short, the missing fields will contain garbage

## Error Codes
Errors are displayed as `Category * 1000 + Detail`. For the categories below, the detail is the ID of the request that failed.

| Category | Description |
|----------|-------------|
| 6 | The server did not respond to a request in time |
| 7 | The server responded, but the request failed |

Ex: `6001` means that the server never responded to the logon request (`0x78AB`).

| ID | Request |
|----|---------|
| 1 | Logon |
| 3 | Disk authorization |
| 4 | Save ID |
| 5 | Register character |
| 6 | Select character |
| 7 | Unregister character |
| 8 | Return to desktop |
| 9 | Exit room |
| 36 | Chat room list |
| 37 | Create chat room |
| 38 | Kick player from room |
| 39 | Favorite server lookup |
| 40 | Open server browser |
| 41 | Close server browser |
| 43 | Menus and lists with categories |
| 44 | Enter room |
| 53 - 56 | Mail |
| 57 - 58 | News |
| 59 - 63 | BBS |
| 64 - 67 | Rankings |
| 69 | DataCom |

IDs 10 - 35 are used by guilds.

## Lists
Most menus share the same flow. The game uses the count to know when the list is complete, so it must match the
number of entries that are sent.

- **Menus with categories**: Send the category count and entries. Once a category is selected, send the item count and entries
- **Flat lists**: Send the item count, then the entries

A count of 0 completes the list immediately.

## Login
1. The game sends `0x78AB`
2. The server responds with `0x78AC`, and the game sends `0x7000`
3. The server responds with `0x7001`

The game also accepts `0x7001` as a direct response to `0x78AB`, which is what this server does.

## Deleting a Character
1. The player deletes a character. The game stores its save ID in the save data, even if the character was never online
2. On the next login, the game sends `0x7432` for each deleted character after the account's save ID is accepted
3. The server responds with `0x7433`, and the game clears the stored ID

The save ID is the same one that is sent when registering the character (`0x742B`). If a new character is created in the same slot
before logging in, the stored ID is lost and the server is never notified.

## Mail
- Sender and recipient IDs are account IDs, so the mailbox is shared by every character in the save
- The game keeps its own copy of sent mail, using the mail ID from `0x7801` or `0x780A`
- `replyToId` is the ID of the mail being replied to, or -1 if it is not a reply
- The avatar is sent as text using the format `#VER = 0 #FACE=<id>`. The sender's face is not displayed if it is empty
- Received guild mail is no different from regular mail. The server sends a copy to each member

## News Articles
- An article is unread if `updatedAt` is newer than the date stored in the player's save. Opening an article stores its `updatedAt` + 1
- Only the newest date is saved, so using the actual date would mark every older article as read. Instead, the server tracks which
articles were read, and sends 0 for those or a date that is always newer for the rest
- The same date is compared with the timestamp in `0x786E` to determine if there is any news
- Images should be sent as a single chunk, since the game only allocates enough memory for one

## Entering a Room
1. The game sends `0x7006` with the room ID and [room type](opcodes.md#room-types)
2. The server responds with `0x7007` and the number of members
3. The server sends `0x7009` for each member
4. If the player is the first to enter a chat room, the server sends `0x781F` to make them the room master. This must be sent last

## Guild Invites
1. The inviter sends `0x7603`
2. The server sends `0x7606` to the invitee
3. The invitee responds with `0x7607`, containing either `0x7608` (accepted) or `0x7609` (declined)
4. The server sends `0x7608` or `0x7609` to the inviter as an OpCode
5. The server sends `0x761F` (joined) or `0x7620` (declined) to the invitee

`0x7604` and `0x760A` are only used for failures, and contain a [reason](opcodes.md#guild-invite-failure-reasons).

## Not Implemented
Features supported by the game that this server does not handle:

- Updating the area server list while it is open (`0x7847`, `0x7863`)
- Withdrawing guild GP (`0x770E`)
- Ranking details for guilds and area servers (`0x783B`, `0x783E`)

## Known Differences
Responses from this server that do not match what the game reads:

| OpCode | Game | Server |
|--------|------|--------|
| 0x7606 | Player index and guild ID | Only sends the player index |
| 0x7608, 0x7609 | Sent to the inviter | Not sent |
| 0x760A | Invite failed | Sent for all invite responses |
| 0x761F, 0x7620 | Sent to the invitee | Not sent |
| 0x772D | Ends with 3 `u32` values | Not sent |
| 0x7810, 0x7813 | `u32` | Sends 2 bytes |
| 0x7839 | `u16` before the guild status | Not sent |
| 0x7859 | Only reads the first entry, which must be the requested server | Sends every area server |
| 0x785A | Sent when the server is not found | Sends an empty `0x7859` |
| 0x786B, 0x786E, 0x78A0 | `u64` timestamp | Sends 2 bytes |
| 0x78A3 | `u64` timestamp | Sends 4 bytes |
