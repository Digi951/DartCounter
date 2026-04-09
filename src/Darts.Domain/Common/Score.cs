using System.Globalization;

namespace Darts.Domain.Common;

public readonly record struct Score
{
    public static Score Zero => new(0);

    public int Value { get; }

    public Score(int value)
    {
        if (value < 0)
        {
            throw new DomainException("Score cannot be negative.");
        }

        Value = value;
    }

    public Score Subtract(int points)
    {
        if (points < 0)
        {
            throw new DomainException("Points to subtract cannot be negative.");
        }

        return new Score(Value - points);
    }

    public override string ToString()
    {
        return Value.ToString(CultureInfo.InvariantCulture);
    }
}
