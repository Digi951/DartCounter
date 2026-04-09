using Darts.Domain.Common;

namespace Darts.Domain.Matches;

public sealed class MatchPlayer
{
    public Guid PlayerId { get; }

    public string DisplayName { get; }

    public int Order { get; }

    public Score RemainingScore { get; private set; }

    public MatchPlayer(Guid playerId, string displayName, int order, Score remainingScore)
    {
        if (playerId == Guid.Empty)
        {
            throw new DomainException("Player id cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new DomainException("Player display name is required.");
        }

        if (order <= 0)
        {
            throw new DomainException("Player order must be greater than zero.");
        }

        PlayerId = playerId;
        DisplayName = displayName.Trim();
        Order = order;
        RemainingScore = remainingScore;
    }

    internal void SetRemainingScore(Score remainingScore)
    {
        RemainingScore = remainingScore;
    }
}
