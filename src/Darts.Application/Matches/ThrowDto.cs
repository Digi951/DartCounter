using Darts.Domain.Throws;

namespace Darts.Application.Matches;

public sealed record ThrowDto
{
    public BoardArea Area { get; }

    public int? SegmentNumber { get; }

    public int Score { get; }

    public ThrowDto(BoardArea area, int? segmentNumber, int score)
    {
        Area = area;
        SegmentNumber = segmentNumber;
        Score = score;
    }
}
