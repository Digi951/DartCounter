namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class PlayerProfileRow
{
    public string PlayerId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string CreatedUtc { get; set; } = string.Empty;

    public long IsArchived { get; set; }
}
