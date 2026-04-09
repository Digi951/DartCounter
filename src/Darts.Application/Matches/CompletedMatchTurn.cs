using Darts.Domain.Matches;

namespace Darts.Application.Matches;

public sealed record CompletedMatchTurn
{
    public int Number { get; }

    public int PlayerOrder { get; }

    public int StartingScore { get; }

    public int AppliedScore { get; }

    public int EndingScore { get; }

    public TurnOutcomeType OutcomeType { get; }

    public BustReason BustReason { get; }

    public IReadOnlyList<ThrowDto> Throws { get; }

    public CompletedMatchTurn(
        int number,
        int playerOrder,
        int startingScore,
        int appliedScore,
        int endingScore,
        TurnOutcomeType outcomeType,
        BustReason bustReason,
        IReadOnlyList<ThrowDto> throws)
    {
        Number = number;
        PlayerOrder = playerOrder;
        StartingScore = startingScore;
        AppliedScore = appliedScore;
        EndingScore = endingScore;
        OutcomeType = outcomeType;
        BustReason = bustReason;
        Throws = throws;
    }
}
