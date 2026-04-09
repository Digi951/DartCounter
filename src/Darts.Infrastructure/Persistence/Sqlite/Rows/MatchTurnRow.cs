namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class MatchTurnRow
{
    public string MatchId { get; set; } = string.Empty;

    public int TurnNumber { get; set; }

    public int PlayerOrder { get; set; }

    public int StartingScore { get; set; }

    public int RawScore { get; set; }

    public int AppliedScore { get; set; }

    public int EndingScore { get; set; }

    public int OutcomeType { get; set; }

    public int BustReason { get; set; }
}
