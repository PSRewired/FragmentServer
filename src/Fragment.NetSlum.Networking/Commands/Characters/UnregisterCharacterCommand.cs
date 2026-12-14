using Fragment.NetSlum.Core.CommandBus.Contracts.Commands;

namespace Fragment.NetSlum.Networking.Commands.Characters;

/// <summary>
/// Removes a character and all of its associated data
/// <returns>False if the character does not exist for the given account</returns>
/// </summary>
public class UnregisterCharacterCommand : ICommand<bool>
{
    public int PlayerAccountId { get; }
    public string SaveId { get; }

    public UnregisterCharacterCommand(int playerAccountId, string saveId)
    {
        PlayerAccountId = playerAccountId;
        SaveId = saveId;
    }
}
