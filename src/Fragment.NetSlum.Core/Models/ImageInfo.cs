using System;

namespace Fragment.NetSlum.Core.Models;

public class ImageInfo
{
    public const int Width = 128;
    public const int Height = 128;
    public const int PaletteSize = 256;

    public ImageInfo()
    {
    }

    /// <summary>
    /// Creates a blank image using the dimensions that are expected by the game
    /// </summary>
    public static ImageInfo Empty() => new()
    {
        ColorData = new byte[PaletteSize * 3],
        ImageData = new byte[Width * Height],
    };

    public ushort ChunkCount => 1;
    public uint ImageSize => (uint)(ColorData.Length + ImageData.Length);

    public Memory<byte> ColorData { get; set; } = Array.Empty<byte>();
    public Memory<byte> ImageData { get; set; } = Array.Empty<byte>();
}
