# Fragment Binary Message Framing
___

## Endianness
- Primitive types (int,short, etc) are represented in big-endian notation.

## Text Encoding
- Initially it was thought that the game was encoding using Shift-JIS strings, however during the development of this project,
it was determined to be partially incorrect. The game, since it supports control characters, uses [MS/CP932](https://en.wikipedia.org/wiki/Code_page_932)
for its encoding and expect all strings to be null-terminated.
- Some packets (mail, BBS, news) use fixed-length strings instead. These should be padded with null bytes to their full length.

## Image Encoding
Images in Fragment are encoded as an uncompressed, color-mapped (type 1) [TGA/TARGA](http://www.paulbourke.net/dataformats/tga/) with Top-Left orientation.
The 18 byte TGA header is not sent:

`[Palette (256 * 3 bytes)][Pixels (Width * Height bytes)]`

- **Palette**: Always 256 colors. Each color is stored as blue, green, red
- **Pixels**: One palette index per pixel, starting with the top row

The game does not check the size of the image, so unused palette entries must still be sent.

### Known Image Usage
- News posts require an image size of 128x128px (17,152 bytes). The game always displays an image, so a blank one should be sent for posts without any

