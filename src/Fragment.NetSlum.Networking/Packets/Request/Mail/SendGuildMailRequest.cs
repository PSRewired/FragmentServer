using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fragment.NetSlum.Core.Extensions;
using Fragment.NetSlum.Networking.Attributes;
using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;
using Fragment.NetSlum.Networking.Packets.Response.Mail;
using Fragment.NetSlum.Networking.Sessions;
using Fragment.NetSlum.Persistence;
using Fragment.NetSlum.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fragment.NetSlum.Networking.Packets.Request.Mail;

[FragmentPacket(MessageType.Data, OpCodes.DataGuildMailSend)]
public class SendGuildMailRequest : BaseRequest
{
    private readonly FragmentContext _database;

    public SendGuildMailRequest(FragmentContext database)
    {
        _database = database;
    }

    public override async ValueTask<ICollection<FragmentMessage>> GetResponse(FragmentTcpSession session, FragmentMessage request)
    {
        var guildId = BinaryPrimitives.ReadUInt16BigEndian(request.Data[..2].Span);
        var senderName = request.Data.Span[6..22].ToShiftJisString();
        var subject = request.Data.Span[24..152].ToShiftJisString();
        var body = request.Data.Span[152..1352].ToShiftJisString();
        var face = request.Data.Span[1354..1379].ToShiftJisString();

        var members = await _database.Characters
            .AsNoTracking()
            .Where(c => c.GuildId == guildId)
            .OrderByDescending(c => c.LastLoginAt)
            .ToListAsync();

        if (members.All(c => c.PlayerAccountId != session.PlayerAccountId))
        {
            return SingleMessageAsync(new SendMailResponse().SetStatusCode(OpCodes.DataGuildMailSendFailed).Build());
        }

        // Mailboxes are shared by every character on the account, and the game keeps its own copy for the sender
        var mails = members
            .Where(c => c.PlayerAccountId != session.PlayerAccountId)
            .DistinctBy(c => c.PlayerAccountId)
            .Select(c => new Persistence.Entities.Mail
            {
                AvatarId = face,
                RecipientId = c.PlayerAccountId,
                RecipientName = c.CharacterName,
                SenderId = session.PlayerAccountId,
                SenderName = senderName,
                Subject = subject,
                Content = new MailContent { Content = body },
            })
            .ToList();

        _database.AddRange(mails);
        await _database.SaveChangesAsync();

        return SingleMessageAsync(new SendMailResponse()
            .SetStatusCode(OpCodes.DataGuildMailSendOk)
            .SetMailId((uint)(mails.FirstOrDefault()?.Id ?? 0))
            .Build());
    }
}
