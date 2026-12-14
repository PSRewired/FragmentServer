using System;
using Fragment.NetSlum.Core.Buffers;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;

namespace Fragment.NetSlum.Networking.Packets.Response.Articles;

public class NewsPostImageDetailsResponse : BaseResponse
{
    private readonly Memory<byte> _colorData;
    private readonly Memory<byte> _imageData;

    public NewsPostImageDetailsResponse(Memory<byte> colorData, Memory<byte> imageData)
    {
        _colorData = colorData;
        _imageData = imageData;
    }

    public override FragmentMessage Build()
    {
        var length = _colorData.Length + _imageData.Length;
        var writer = new MemoryWriter(sizeof(ushort) + sizeof(uint) + length);
        writer.Write((ushort)0); // Chunk number
        writer.Write((uint)length);
        writer.Write(_colorData);
        writer.Write(_imageData);

        return new FragmentMessage
        {
            MessageType = MessageType.Data,
            DataPacketType = OpCodes.DataNewsPostDetailsResponse,
            Data = writer.Buffer,
        };
    }
}
