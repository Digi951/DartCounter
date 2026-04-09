using Darts.Domain.Common;

namespace Darts.Domain.Matches;

public sealed record TurnOutcome
{
    public TurnOutcomeType Type { get; }

    public BustReason BustReason { get; }

    private TurnOutcome(TurnOutcomeType type, BustReason bustReason)
    {
        if (type != TurnOutcomeType.Bust && bustReason != BustReason.None)
        {
            throw new DomainException("Only a bust outcome can carry a bust reason.");
        }

        Type = type;
        BustReason = bustReason;
    }

    public static TurnOutcome Completed()
    {
        return new TurnOutcome(TurnOutcomeType.Completed, BustReason.None);
    }

    public static TurnOutcome Bust(BustReason bustReason)
    {
        if (bustReason == BustReason.None)
        {
            throw new DomainException("A bust outcome must include a bust reason.");
        }

        return new TurnOutcome(TurnOutcomeType.Bust, bustReason);
    }

    public static TurnOutcome Won()
    {
        return new TurnOutcome(TurnOutcomeType.Won, BustReason.None);
    }
}
