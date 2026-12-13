using System;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;

namespace Fragment.NetSlum.Networking.Packets.Response.ChatLobby;

public class LobbyPlayerKickedResponse : BaseResponse
{
    private readonly byte _duration;

    public LobbyPlayerKickedResponse(byte duration)
    {
        _duration = duration;
    }

    public override FragmentMessage Build()
    {
        return new FragmentMessage
        {
            MessageType = MessageType.Data,
            DataPacketType = OpCodes.DataLobbyPlayerKicked,
            Data = new[] { _duration },
        };
    }
}
