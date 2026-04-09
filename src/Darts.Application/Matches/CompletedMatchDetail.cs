using Darts.Domain.Rules;

namespace Darts.Application.Matches;

public sealed record CompletedMatchDetail
{
    public Guid MatchId { get; }

    public DateTime StartedUtc { get; }

    public DateTime? FinishedUtc { get; }

    public int StartingScore { get; }

    public InRule InRule { get; }

    public OutRule OutRule { get; }

    public Guid? WinnerPlayerId { get; }

    public IReadOnlyList<CompletedMatchPlayer> Players { get; }

    public IReadOnlyList<CompletedMatchTurn> Turns { get; }

    public CompletedMatchDetail(
        Guid matchId,
        DateTime startedUtc,
        DateTime? finishedUtc,
        int startingScore,
        InRule inRule,
        OutRule outRule,
        Guid? winnerPlayerId,
        IReadOnlyList<CompletedMatchPlayer> players,
        IReadOnlyList<CompletedMatchTurn> turns)
    {
        MatchId = matchId;
        StartedUtc = startedUtc;
        FinishedUtc = finishedUtc;
        StartingScore = startingScore;
        InRule = inRule;
        OutRule = outRule;
        WinnerPlayerId = winnerPlayerId;
        Players = players;
        Turns = turns;
    }
}
