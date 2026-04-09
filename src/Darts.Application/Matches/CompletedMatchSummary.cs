using Darts.Domain.Rules;

namespace Darts.Application.Matches;

public sealed record CompletedMatchSummary
{
    public Guid MatchId { get; }

    public DateTime StartedUtc { get; }

    public DateTime? FinishedUtc { get; }

    public int StartingScore { get; }

    public OutRule OutRule { get; }

    public Guid? WinnerPlayerId { get; }

    public string? WinnerDisplayName { get; }

    public int PlayerCount { get; }

    public CompletedMatchSummary(
        Guid matchId,
        DateTime startedUtc,
        DateTime? finishedUtc,
        int startingScore,
        OutRule outRule,
        Guid? winnerPlayerId,
        string? winnerDisplayName,
        int playerCount)
    {
        MatchId = matchId;
        StartedUtc = startedUtc;
        FinishedUtc = finishedUtc;
        StartingScore = startingScore;
        OutRule = outRule;
        WinnerPlayerId = winnerPlayerId;
        WinnerDisplayName = winnerDisplayName;
        PlayerCount = playerCount;
    }
}
