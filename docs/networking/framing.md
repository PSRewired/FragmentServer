# Fragment Binary Message Framing
___

## Endianness and Encoding
- Primitive types (int,short, etc) are represented in big-endian notation.
- Text is serialized using Shift-JIS character encoding

## Packet Frame
When fragment sends data to the server, the message payload is presented in the following format:

`[MessageSize][PacketType][Data]`


- **MessageSize**: A unsigned 16 bit integer that represents the size of the message plus the `PacketType` length
- **PacketType**: A unsigned 16 bit integer that represents the type of message being received (Ping, Data, etc)
- **Data**: An arbitrary array of bytes with the length of (MessageSize - 2) that is encrypted using the [Blowfish](https://en.wikipedia.org/wiki/Blowfish_(cipher)) cipher

### Packet Types

| Type | Description |
|------|-------------|
| 0x02 | Ping |
| 0x30 | Data |
| 0x34 | Key exchange request |
| 0x35 | Key exchange response |
| 0x36 | Key exchange acknowledgement |

## Data Messages
Once decrypted, `Data` messages contain a unsigned 16 bit OpCode followed by its payload. See [OpCodes](opcodes.md) for the full list.

The following are handled by the connection itself:

- **0x31**: Changes the encryption key. Can be sent at any time after the initial key exchange
- **0x40**: Ping from the server, containing a unsigned 16 bit integer
- **0x41**: Response to `0x40`. The game sends back the same value

## Marshalling
At the time of writing, various packets use different forms of marshalling. However, 2 primary patterns are used in their packet design:

- Sequential values that follow the same format that the UI displays
- A single packet will contain all strings in either static or null-terminated fashion (null-byte vs array length)

#### Additional Notes
- On initial connection, the encryption keys are a static value of `hackOnline`. A key exchange is then performed, however
the new keys are **not** used until after the exchange acknowledgement.
