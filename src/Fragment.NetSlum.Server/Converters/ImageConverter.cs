using System;
using System.Collections.Generic;
using Fragment.NetSlum.Core.Models;
using ImageMagick;
using Microsoft.Extensions.Logging;

namespace Fragment.NetSlum.Server.Converters;

public class ImageConverter
{
    private readonly ILogger<ImageConverter> _logger;

    public ImageConverter(ILogger<ImageConverter> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Converts an image to the format used by the game: an uncompressed, color-mapped TGA without its header
    /// </summary>
    /// <param name="imageBytes"></param>
    /// <returns></returns>
    public ImageInfo ConvertTga(byte[] imageBytes)
    {
        using var image = LoadImage(imageBytes);

        image.AutoOrient();
        image.Resize(new MagickGeometry(ImageInfo.Width, ImageInfo.Height) { IgnoreAspectRatio = true });
        image.BackgroundColor = MagickColors.Black;
        image.Alpha(AlphaAction.Remove);
        image.Quantize(new QuantizeSettings { Colors = ImageInfo.PaletteSize });

        using var pixels = image.GetPixels();
        var pixelData = pixels.ToByteArray(PixelMapping.BGR)!;

        var imageInfo = ImageInfo.Empty();
        var palette = new Dictionary<(byte, byte, byte), byte>();

        for (var i = 0; i < imageInfo.ImageData.Length; i++)
        {
            var pixel = pixelData.AsSpan(i * 3, 3);
            var color = (pixel[0], pixel[1], pixel[2]);

            if (!palette.TryGetValue(color, out var index))
            {
                index = (byte)palette.Count;
                palette[color] = index;
                pixel.CopyTo(imageInfo.ColorData.Span[(index * 3)..]);
            }

            imageInfo.ImageData.Span[i] = index;
        }

        return imageInfo;
    }

    private static MagickImage LoadImage(byte[] imageBytes)
    {
        try
        {
            return new MagickImage(imageBytes);
        }
        catch (MagickMissingDelegateErrorException) // TGA images cannot be detected automatically
        {
            return new MagickImage(imageBytes, MagickFormat.Tga);
        }
    }

    public ImageInfo ConvertPng(byte[] imageBytes)
    {
        byte[] convertedImage;
        try
        {
            //MagickNET.SetLogEvents(LogEvents.All);
            //MagickNET.Log += (s, a) => _logger.LogDebug("{Type}: {Message}", a.EventType, a.Message);

            using var image = new MagickImage(imageBytes)
            {
                Format = MagickFormat.Png,
            };
            // Ensure the image is always 128x128 otherwise it gets corrupted in-game
            image.Resize(new MagickGeometry(128, 128) { IgnoreAspectRatio = true });

            _logger.LogInformation("Image Info: {ColorMapSize}", image.ColormapSize);

            convertedImage = image.ToByteArray();
        }
        catch (MagickMissingDelegateErrorException) // Assume if conversion fails, this image is already formatted
        {
            convertedImage = imageBytes;
        }

        return new ImageInfo
        {
            ImageData = convertedImage,
        };
    }
}
