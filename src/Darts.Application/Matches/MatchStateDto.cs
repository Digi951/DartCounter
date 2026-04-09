using Darts.Domain.Matches;
using Darts.Domain.Rules;

namespace Darts.Application.Matches;

public sealed record MatchStateDto
{
    public Guid MatchId { get; }

    public MatchStatus Status { get; }

    public int CurrentPlayerOrder { get; }

    public Guid? WinnerPlayerId { get; }

    public int StartingScore { get; }

    public InRule InRule { get; }

    public OutRule OutRule { get; }

    public IReadOnlyList<MatchPlayerStateDto> Players { get; }

    public IReadOnlyList<ThrowDto> CurrentTurnThrows { get; }

    public int CurrentTurnTotalScore { get; }

    public IReadOnlyList<CommittedTurnDto> TurnHistory { get; }

    public MatchStateDto(
        Guid matchId,
        MatchStatus status,
        int currentPlayerOrder,
        Guid? winnerPlayerId,
        int startingScore,
        InRule inRule,
        OutRule outRule,
        IReadOnlyList<MatchPlayerStateDto> players,
        IReadOnlyList<ThrowDto> currentTurnThrows,
        int currentTurnTotalScore,
        IReadOnlyList<CommittedTurnDto> turnHistory)
    {
        MatchId = matchId;
        Status = status;
        CurrentPlayerOrder = currentPlayerOrder;
        WinnerPlayerId = winnerPlayerId;
        StartingScore = startingScore;
        InRule = inRule;
        OutRule = outRule;
        Players = players;
        CurrentTurnThrows = currentTurnThrows;
        CurrentTurnTotalScore = currentTurnTotalScore;
        TurnHistory = turnHistory;
    }
}
