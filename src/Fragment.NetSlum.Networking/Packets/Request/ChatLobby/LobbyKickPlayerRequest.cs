using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fragment.NetSlum.Core.Buffers;
using Fragment.NetSlum.Core.Constants;
using Fragment.NetSlum.Networking.Attributes;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;
using Fragment.NetSlum.Networking.Packets.Response.ChatLobby;
using Fragment.NetSlum.Networking.Sessions;
using Fragment.NetSlum.Networking.Stores;
using Microsoft.Extensions.Logging;

namespace Fragment.NetSlum.Networking.Packets.Request.ChatLobby;

[FragmentPacket(MessageType.Data, OpCodes.DataLobbyKickPlayer)]
public class LobbyKickPlayerRequest : BaseRequest
{
    private static readonly TimeSpan[] s_kickDurations =
    [
        TimeSpan.FromMinutes(3),
        TimeSpan.FromMinutes(30),
        TimeSpan.FromHours(3),
    ];

    private readonly ILogger<LobbyKickPlayerRequest> _logger;
    private readonly ChatLobbyStore _chatLobbyStore;

    public LobbyKickPlayerRequest(ILogger<LobbyKickPlayerRequest> logger, ChatLobbyStore chatLobbyStore)
    {
        _logger = logger;
        _chatLobbyStore = chatLobbyStore;
    }

    public override ValueTask<ICollection<FragmentMessage>> GetResponse(FragmentTcpSession session, FragmentMessage request)
    {
        var reader = new SpanReader(request.Data.Span);

        var playerIndex = reader.ReadUInt16();
        var duration = reader.ReadByte();

        var chatLobby = _chatLobbyStore.GetLobbyBySession(session, ChatLobbyType.Chatroom);
        var master = chatLobby?.Master;
        var player = chatLobby?.GetPlayer(playerIndex);

        if (chatLobby == null || master?.PlayerCharacterId != session.CharacterId || player == null || player == master ||
            duration >= s_kickDurations.Length)
        {
            _logger.LogWarning("Character {CharacterId} failed to kick the player at index {PlayerIndex} from chat lobby {LobbyName}",
                session.CharacterId, playerIndex, chatLobby?.LobbyName);

            return SingleMessage(new LobbyKickPlayerResponse().SetStatusCode(OpCodes.DataLobbyKickPlayerFailed).Build());
        }

        _logger.LogInformation("Player {PlayerName} was kicked from chat lobby {LobbyName} by {MasterName} for {Duration}",
            player.PlayerName, chatLobby.LobbyName, master.PlayerName, s_kickDurations[duration]);

        // The kicked player will exit the room on their own after receiving this
        chatLobby.KickCharacter(player.PlayerCharacterId, s_kickDurations[duration]);
        chatLobby.SendTo(playerIndex, new LobbyPlayerKickedResponse(duration).Build());

        return SingleMessage(new LobbyKickPlayerResponse().SetStatusCode(OpCodes.DataLobbyKickPlayerOk).Build());
    }
}
