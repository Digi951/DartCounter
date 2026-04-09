using Darts.Domain.Rules;

namespace Darts.Application.Matches;

public sealed record StartMatchRequest
{
    public IReadOnlyCollection<Guid> PlayerIds { get; }

    public StartingScore StartingScore { get; }

    public InRule InRule { get; }

    public OutRule OutRule { get; }

    public StartMatchRequest(
        IReadOnlyCollection<Guid> playerIds,
        StartingScore startingScore,
        InRule inRule,
        OutRule outRule)
    {
        PlayerIds = playerIds ?? throw new ArgumentNullException(nameof(playerIds));
        StartingScore = startingScore;
        InRule = inRule;
        OutRule = outRule;
    }
}
