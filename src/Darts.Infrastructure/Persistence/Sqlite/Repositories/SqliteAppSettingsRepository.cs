using Dapper;
using Darts.Application.Abstractions.Persistence;
using Darts.Application.Settings;
using Darts.Infrastructure.Persistence.Sqlite.Rows;

namespace Darts.Infrastructure.Persistence.Sqlite.Repositories;

public sealed class SqliteAppSettingsRepository : IAppSettingsRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteAppSettingsRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<AppSettings> GetAppSettingsAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                settings_id AS SettingsId,
                preferred_starting_score AS PreferredStartingScore,
                use_double_out_by_default AS UseDoubleOutByDefault
            FROM app_settings
            WHERE settings_id = 1;
            """;

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        AppSettingsRow? row = await connection.QuerySingleOrDefaultAsync<AppSettingsRow>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        if (row is null)
        {
            return AppSettings.Default;
        }

        return new AppSettings(row.PreferredStartingScore, row.UseDoubleOutByDefault == 1);
    }

    public async Task SaveAppSettingsAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);

        const string sql = """
            INSERT INTO app_settings (settings_id, preferred_starting_score, use_double_out_by_default)
            VALUES (1, @PreferredStartingScore, @UseDoubleOutByDefault)
            ON CONFLICT(settings_id) DO UPDATE SET
                preferred_starting_score = excluded.preferred_starting_score,
                use_double_out_by_default = excluded.use_double_out_by_default;
            """;

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    settings.PreferredStartingScore,
                    UseDoubleOutByDefault = settings.UseDoubleOutByDefault ? 1 : 0
                },
                cancellationToken: cancellationToken));
    }
}
