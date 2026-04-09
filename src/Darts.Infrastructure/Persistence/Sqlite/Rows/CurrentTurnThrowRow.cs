namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class CurrentTurnThrowRow
{
    public string MatchId { get; set; } = string.Empty;

    public int ThrowSequence { get; set; }

    public int BoardArea { get; set; }

    public int? SegmentNumber { get; set; }

    public int Score { get; set; }
}
