using Darts.Domain.Common;
using Darts.Domain.Throws;

namespace Darts.Domain.Matches;

public sealed class CommittedTurn
{
    private readonly List<DartThrow> _throws;

    public int Number { get; }

    public int PlayerOrder { get; }

    public Score StartingScore { get; }

    public IReadOnlyList<DartThrow> Throws => _throws;

    public int RawScore { get; }

    public int AppliedScore { get; }

    public Score EndingScore { get; }

    public TurnOutcome Outcome { get; }

    public CommittedTurn(
        int number,
        int playerOrder,
        Score startingScore,
        IReadOnlyList<DartThrow> throws,
        int appliedScore,
        Score endingScore,
        TurnOutcome outcome)
    {
        if (number <= 0)
        {
            throw new DomainException("Turn number must be greater than zero.");
        }

        if (playerOrder <= 0)
        {
            throw new DomainException("Player order must be greater than zero.");
        }

        if (throws.Count == 0 || throws.Count > CurrentTurn.MaximumThrowCount)
        {
            throw new DomainException("A committed turn must contain between one and three throws.");
        }

        if (appliedScore < 0)
        {
            throw new DomainException("Applied score cannot be negative.");
        }

        Number = number;
        PlayerOrder = playerOrder;
        StartingScore = startingScore;
        _throws = new List<DartThrow>(throws);
        AppliedScore = appliedScore;
        EndingScore = endingScore;
        Outcome = outcome;
        RawScore = CalculateRawScore(_throws);
    }

    private static int CalculateRawScore(IEnumerable<DartThrow> throws)
    {
        int totalScore = 0;

        foreach (DartThrow dartThrow in throws)
        {
            totalScore += dartThrow.Score;
        }

        return totalScore;
    }
}
