namespace Darts.Application.Matches;

public sealed record CompletedMatchPlayer
{
    public Guid PlayerId { get; }

    public string DisplayName { get; }

    public int Order { get; }

    public int FinalRemainingScore { get; }

    public CompletedMatchPlayer(Guid playerId, string displayName, int order, int finalRemainingScore)
    {
        PlayerId = playerId;
        DisplayName = displayName;
        Order = order;
        FinalRemainingScore = finalRemainingScore;
    }
}
