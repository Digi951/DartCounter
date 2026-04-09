namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class MatchRow
{
    public string MatchId { get; set; } = string.Empty;

    public int StartingScore { get; set; }

    public int InRule { get; set; }

    public int OutRule { get; set; }

    public int Status { get; set; }

    public int CurrentPlayerOrder { get; set; }

    public string? WinnerPlayerId { get; set; }

    public string StartedUtc { get; set; } = string.Empty;

    public string? FinishedUtc { get; set; }

    public long IsActive { get; set; }
}
