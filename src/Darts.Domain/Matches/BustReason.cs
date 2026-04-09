namespace Darts.Domain.Matches;

public enum BustReason
{
    None = 0,
    BelowZero = 1,
    LeftScoreOne = 2,
    ZeroWithoutRequiredDouble = 3
}
