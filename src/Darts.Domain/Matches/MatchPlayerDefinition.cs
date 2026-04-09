using Darts.Domain.Common;

namespace Darts.Domain.Matches;

public sealed record MatchPlayerDefinition
{
    public Guid PlayerId { get; }

    public string DisplayName { get; }

    public MatchPlayerDefinition(Guid playerId, string displayName)
    {
        if (playerId == Guid.Empty)
        {
            throw new DomainException("Player id cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new DomainException("Player display name is required.");
        }

        PlayerId = playerId;
        DisplayName = displayName.Trim();
    }
}
