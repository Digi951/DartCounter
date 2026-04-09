namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class MatchThrowRow
{
    public string MatchId { get; set; } = string.Empty;

    public int TurnNumber { get; set; }

    public int ThrowSequence { get; set; }

    public int BoardArea { get; set; }

    public int? SegmentNumber { get; set; }

    public int Score { get; set; }
}
