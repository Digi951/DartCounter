using Darts.Domain.Common;

namespace Darts.Domain.Rules;

public readonly record struct StartingScore
{
    public static StartingScore Score301 => new(301);
    public static StartingScore Score501 => new(501);
    public static StartingScore Score701 => new(701);

    public int Value { get; }

    public StartingScore(int value)
    {
        if (value != 301 && value != 501 && value != 701)
        {
            throw new DomainException("Only 301, 501, and 701 are valid starting scores.");
        }

        Value = value;
    }

    public Score ToScore()
    {
        return new Score(Value);
    }
}
