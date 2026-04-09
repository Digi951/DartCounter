namespace Darts.Infrastructure.Persistence.Sqlite.Rows;

internal sealed class AppSettingsRow
{
    public int SettingsId { get; set; }

    public int PreferredStartingScore { get; set; }

    public long UseDoubleOutByDefault { get; set; }
}
