using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Fragment.NetSlum.Core.CommandBus.Contracts.Commands;
using Fragment.NetSlum.Networking.Commands.Characters;
using Fragment.NetSlum.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Fragment.NetSlum.Server.Handlers.Character;

public class UnregisterCharacterCommandHandler : CommandHandler<UnregisterCharacterCommand, bool>
{
    private readonly FragmentContext _database;

    public UnregisterCharacterCommandHandler(FragmentContext database)
    {
        _database = database;
    }

    public override async ValueTask<bool> Handle(UnregisterCharacterCommand command, CancellationToken cancellationToken)
    {
        var character = await _database.Characters
            .FirstOrDefaultAsync(c => c.PlayerAccountId == command.PlayerAccountId && c.SaveId == command.SaveId, cancellationToken);

        if (character == null)
        {
            return false;
        }

        await using var transaction = await _database.Database.BeginTransactionAsync(cancellationToken);

        await RemoveFromGuild(character, cancellationToken);

        await _database.Mails
            .Where(m => m.RecipientId == character.PlayerAccountId && m.RecipientName == character.CharacterName)
            .ExecuteDeleteAsync(cancellationToken);

        var threadIds = await _database.BbsPosts
            .Where(p => p.PostedById == character.Id)
            .Select(p => p.ThreadId)
            .Distinct()
            .ToListAsync(cancellationToken);

        // Stats, history, IP logs and BBS posts are removed by cascade
        _database.Remove(character);
        await _database.SaveChangesAsync(cancellationToken);

        await _database.BbsThreads
            .Where(t => threadIds.Contains(t.Id) && !t.Posts.Any())
            .ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    /// <summary>
    /// Removes the character from their guild. If they are the leader, the most recently active member takes over.
    /// The guild is dissolved when there is nobody left
    /// </summary>
    private async Task RemoveFromGuild(Persistence.Entities.Character character, CancellationToken cancellationToken)
    {
        await _database.GuildMembershipLogs
            .Where(l => l.PerformedByCharacterId == character.Id)
            .ExecuteUpdateAsync(l => l.SetProperty(p => p.PerformedByCharacterId, (int?)null), cancellationToken);

        await _database.GuildMembershipLogs
            .Where(l => l.PerformedOnCharacterId == character.Id)
            .ExecuteUpdateAsync(l => l.SetProperty(p => p.PerformedOnCharacterId, (int?)null), cancellationToken);

        character.GuildId = null;

        var guild = await _database.Guilds.FirstOrDefaultAsync(g => g.LeaderId == character.Id, cancellationToken);

        if (guild != null)
        {
            guild.LeaderId = await _database.Characters
                .Where(c => c.GuildId == guild.Id && c.Id != character.Id)
                .OrderByDescending(c => c.LastLoginAt)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        await _database.SaveChangesAsync(cancellationToken);

        if (guild is { LeaderId: null })
        {
            _database.Remove(guild);
            await _database.SaveChangesAsync(cancellationToken);
        }
    }
}
