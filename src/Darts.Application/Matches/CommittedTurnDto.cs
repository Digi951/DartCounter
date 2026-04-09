using Darts.Domain.Matches;

namespace Darts.Application.Matches;

public sealed record CommittedTurnDto
{
    public int Number { get; }

    public int PlayerOrder { get; }

    public int StartingScore { get; }

    public int RawScore { get; }

    public int AppliedScore { get; }

    public int EndingScore { get; }

    public TurnOutcomeType OutcomeType { get; }

    public BustReason BustReason { get; }

    public IReadOnlyList<ThrowDto> Throws { get; }

    public CommittedTurnDto(
        int number,
        int playerOrder,
        int startingScore,
        int rawScore,
        int appliedScore,
        int endingScore,
        TurnOutcomeType outcomeType,
        BustReason bustReason,
        IReadOnlyList<ThrowDto> throws)
    {
        Number = number;
        PlayerOrder = playerOrder;
        StartingScore = startingScore;
        RawScore = rawScore;
        AppliedScore = appliedScore;
        EndingScore = endingScore;
        OutcomeType = outcomeType;
        BustReason = bustReason;
        Throws = throws;
    }
}
