using System.Collections.Generic;
using System.Threading.Tasks;
using Fragment.NetSlum.Core.CommandBus;
using Fragment.NetSlum.Core.Extensions;
using Fragment.NetSlum.Networking.Attributes;
using Fragment.NetSlum.Networking.Commands.Characters;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;
using Fragment.NetSlum.Networking.Packets.Response.Character;
using Fragment.NetSlum.Networking.Sessions;
using Microsoft.Extensions.Logging;

namespace Fragment.NetSlum.Networking.Packets.Request.Character;

[FragmentPacket(MessageType.Data, OpCodes.DataUnregisterCharRequest)]
public class UnregisterCharacterRequest : BaseRequest
{
    private readonly ILogger<UnregisterCharacterRequest> _logger;
    private readonly ICommandBus _commandBus;

    public UnregisterCharacterRequest(ILogger<UnregisterCharacterRequest> logger, ICommandBus commandBus)
    {
        _logger = logger;
        _commandBus = commandBus;
    }

    public override async ValueTask<ICollection<FragmentMessage>> GetResponse(FragmentTcpSession session, FragmentMessage request)
    {
        var saveId = request.Data.Span[1..].GetNullTerminatedString();

        if (await _commandBus.Execute(new UnregisterCharacterCommand(session.PlayerAccountId, saveId)))
        {
            _logger.LogInformation("Unregistered character {SaveId} for account {AccountId}", saveId, session.PlayerAccountId);
        }

        // Characters that were never online are also unregistered, so this is not a failure if nothing was removed
        return SingleMessageAsync(new UnregisterCharacterResponse().Build());
    }
}
