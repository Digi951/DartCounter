using Darts.Domain.Common;

namespace Darts.Domain.Rules;

public sealed record GameRules
{
    public StartingScore StartingScore { get; }

    public InRule InRule { get; }

    public OutRule OutRule { get; }

    public GameRules(StartingScore startingScore, InRule inRule, OutRule outRule)
    {
        if (inRule != InRule.StraightIn)
        {
            throw new DomainException("Only Straight In is supported in the current domain implementation.");
        }

        if (outRule == OutRule.MasterOut)
        {
            throw new DomainException("Master Out is not supported in the current domain implementation.");
        }

        StartingScore = startingScore;
        InRule = inRule;
        OutRule = outRule;
    }
}
