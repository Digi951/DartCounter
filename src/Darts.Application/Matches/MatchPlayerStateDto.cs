namespace Darts.Application.Matches;

public sealed record MatchPlayerStateDto
{
    public Guid PlayerId { get; }

    public string DisplayName { get; }

    public int Order { get; }

    public int RemainingScore { get; }

    public bool IsCurrentPlayer { get; }

    public MatchPlayerStateDto(Guid playerId, string displayName, int order, int remainingScore, bool isCurrentPlayer)
    {
        PlayerId = playerId;
        DisplayName = displayName;
        Order = order;
        RemainingScore = remainingScore;
        IsCurrentPlayer = isCurrentPlayer;
    }
}
