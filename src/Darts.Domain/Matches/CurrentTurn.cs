using Darts.Domain.Common;
using Darts.Domain.Throws;

namespace Darts.Domain.Matches;

public sealed class CurrentTurn
{
    public const int MaximumThrowCount = 3;

    private readonly List<DartThrow> _throws;

    public IReadOnlyList<DartThrow> Throws => _throws;

    public bool IsEmpty => _throws.Count == 0;

    public bool IsFull => _throws.Count == MaximumThrowCount;

    public int TotalScore
    {
        get
        {
            int totalScore = 0;

            foreach (DartThrow dartThrow in _throws)
            {
                totalScore += dartThrow.Score;
            }

            return totalScore;
        }
    }

    public CurrentTurn()
    {
        _throws = new List<DartThrow>();
    }

    public void AddThrow(DartThrow dartThrow)
    {
        if (IsFull)
        {
            throw new DomainException("A turn cannot contain more than three throws.");
        }

        _throws.Add(dartThrow);
    }

    public DartThrow RemoveLastThrow()
    {
        if (IsEmpty)
        {
            throw new DomainException("There is no throw to remove from the current turn.");
        }

        int lastThrowIndex = _throws.Count - 1;
        DartThrow lastThrow = _throws[lastThrowIndex];
        _throws.RemoveAt(lastThrowIndex);
        return lastThrow;
    }

    public void Clear()
    {
        _throws.Clear();
    }
}
