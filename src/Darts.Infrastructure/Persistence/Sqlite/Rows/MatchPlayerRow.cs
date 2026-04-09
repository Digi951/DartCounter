namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class MatchPlayerRow
{
    public string MatchId { get; set; } = string.Empty;

    public int PlayerOrder { get; set; }

    public string PlayerId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public int RemainingScore { get; set; }
}
