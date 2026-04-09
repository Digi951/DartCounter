using Darts.Domain.Common;

namespace Darts.Domain.Throws;

public readonly record struct BoardTarget
{
    public BoardArea Area { get; }

    public int? SegmentNumber { get; }

    public int Score
    {
        get
        {
            return Area switch
            {
                BoardArea.Miss => 0,
                BoardArea.Single => SegmentNumber.GetValueOrDefault(),
                BoardArea.Double => SegmentNumber.GetValueOrDefault() * 2,
                BoardArea.Triple => SegmentNumber.GetValueOrDefault() * 3,
                BoardArea.OuterBull => 25,
                BoardArea.Bull => 50,
                _ => throw new DomainException("Unsupported board area.")
            };
        }
    }

    public bool IsDouble => Area == BoardArea.Double || Area == BoardArea.Bull;

    public bool IsMaster => Area == BoardArea.Double || Area == BoardArea.Triple || Area == BoardArea.Bull;

    private BoardTarget(BoardArea area, int? segmentNumber)
    {
        Validate(area, segmentNumber);

        Area = area;
        SegmentNumber = segmentNumber;
    }

    public static BoardTarget Miss()
    {
        return new BoardTarget(BoardArea.Miss, null);
    }

    public static BoardTarget Single(int segmentNumber)
    {
        return new BoardTarget(BoardArea.Single, segmentNumber);
    }

    public static BoardTarget Double(int segmentNumber)
    {
        return new BoardTarget(BoardArea.Double, segmentNumber);
    }

    public static BoardTarget Triple(int segmentNumber)
    {
        return new BoardTarget(BoardArea.Triple, segmentNumber);
    }

    public static BoardTarget OuterBull()
    {
        return new BoardTarget(BoardArea.OuterBull, null);
    }

    public static BoardTarget Bull()
    {
        return new BoardTarget(BoardArea.Bull, null);
    }

    private static void Validate(BoardArea area, int? segmentNumber)
    {
        bool requiresSegmentNumber = area == BoardArea.Single || area == BoardArea.Double || area == BoardArea.Triple;

        if (requiresSegmentNumber)
        {
            if (!segmentNumber.HasValue)
            {
                throw new DomainException("A numbered board target must have a segment number.");
            }

            if (segmentNumber.Value < 1 || segmentNumber.Value > 20)
            {
                throw new DomainException("Segment number must be between 1 and 20.");
            }

            return;
        }

        if (segmentNumber.HasValue)
        {
            throw new DomainException("A non-numbered board target cannot have a segment number.");
        }
    }
}
