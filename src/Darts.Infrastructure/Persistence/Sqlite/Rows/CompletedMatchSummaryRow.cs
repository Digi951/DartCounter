namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class CompletedMatchSummaryRow
{
    public string MatchId { get; set; } = string.Empty;

    public string StartedUtc { get; set; } = string.Empty;

    public string? FinishedUtc { get; set; }

    public int StartingScore { get; set; }

    public int OutRule { get; set; }

    public string? WinnerPlayerId { get; set; }

    public string? WinnerDisplayName { get; set; }

    public int PlayerCount { get; set; }
}
