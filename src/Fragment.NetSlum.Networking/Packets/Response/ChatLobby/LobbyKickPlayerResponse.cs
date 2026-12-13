using System;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;

namespace Fragment.NetSlum.Networking.Packets.Response.ChatLobby;

public class LobbyKickPlayerResponse : BaseResponse
{
    private OpCodes _responseCode;

    public LobbyKickPlayerResponse SetStatusCode(OpCodes responseCode)
    {
        _responseCode = responseCode;

        return this;
    }

    public override FragmentMessage Build()
    {
        return new FragmentMessage
        {
            MessageType = MessageType.Data,
            DataPacketType = _responseCode,
            Data = new Memory<byte>(new byte[2]),
        };
    }
}
