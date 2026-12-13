using System;
using System.Buffers.Binary;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;

namespace Fragment.NetSlum.Networking.Packets.Response.ChatLobby;

public class ChatLobbyEnterRoomFailedResponse : BaseResponse
{
    private readonly OpCodes _reason;

    public ChatLobbyEnterRoomFailedResponse(OpCodes reason)
    {
        _reason = reason;
    }

    public override FragmentMessage Build()
    {
        var buffer = new Memory<byte>(new byte[2]);
        BinaryPrimitives.WriteUInt16BigEndian(buffer.Span, (ushort)_reason);

        return new FragmentMessage
        {
            MessageType = MessageType.Data,
            DataPacketType = OpCodes.DataLobbyEnterRoomFailed,
            Data = buffer,
        };
    }
}
