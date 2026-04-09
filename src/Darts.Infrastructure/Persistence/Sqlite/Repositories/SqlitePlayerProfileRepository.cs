using Dapper;
using Darts.Application.Abstractions.Persistence;
using Darts.Application.Players;
using Darts.Infrastructure.Persistence.Sqlite.Rows;

namespace Darts.Infrastructure.Persistence.Sqlite.Repositories;

public sealed class SqlitePlayerProfileRepository : IPlayerProfileRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqlitePlayerProfileRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task AddPlayerProfileAsync(PlayerProfileListItem playerProfile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(playerProfile);

        const string sql = """
            INSERT INTO player_profiles (player_id, display_name, created_utc, is_archived)
            VALUES (@PlayerId, @DisplayName, @CreatedUtc, @IsArchived);
            """;

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    PlayerId = playerProfile.PlayerId.ToString("D"),
                    playerProfile.DisplayName,
                    CreatedUtc = playerProfile.CreatedUtc.ToString("O"),
                    IsArchived = playerProfile.IsArchived ? 1 : 0
                },
                cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<PlayerProfileListItem>> GetPlayerProfilesByIdsAsync(
        IReadOnlyCollection<Guid> playerIds,
        CancellationToken cancellationToken)
    {
        if (playerIds.Count == 0)
        {
            return Array.Empty<PlayerProfileListItem>();
        }

        const string sql = """
            SELECT
                player_id AS PlayerId,
                display_name AS DisplayName,
                created_utc AS CreatedUtc,
                is_archived AS IsArchived
            FROM player_profiles
            WHERE player_id IN @PlayerIds;
            """;

        string[] databaseIds = playerIds.Select(static playerId => playerId.ToString("D")).ToArray();

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        IEnumerable<PlayerProfileRow> rows = await connection.QueryAsync<PlayerProfileRow>(
            new CommandDefinition(sql, new { PlayerIds = databaseIds }, cancellationToken: cancellationToken));

        List<PlayerProfileListItem> playerProfiles = new List<PlayerProfileListItem>();

        foreach (PlayerProfileRow row in rows)
        {
            playerProfiles.Add(MapPlayerProfile(row));
        }

        return playerProfiles;
    }

    public async Task<IReadOnlyList<PlayerProfileListItem>> GetSelectablePlayerProfilesAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                player_id AS PlayerId,
                display_name AS DisplayName,
                created_utc AS CreatedUtc,
                is_archived AS IsArchived
            FROM player_profiles
            WHERE is_archived = 0
            ORDER BY display_name;
            """;

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        IEnumerable<PlayerProfileRow> rows = await connection.QueryAsync<PlayerProfileRow>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        List<PlayerProfileListItem> playerProfiles = new List<PlayerProfileListItem>();

        foreach (PlayerProfileRow row in rows)
        {
            playerProfiles.Add(MapPlayerProfile(row));
        }

        return playerProfiles;
    }

    public async Task DeletePlayerProfileAsync(Guid playerId, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM player_profiles WHERE player_id = @PlayerId;";

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(sql, new { PlayerId = playerId.ToString("D") }, cancellationToken: cancellationToken));
    }

    public async Task DeleteAllPlayerProfilesAsync(CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM player_profiles;";

        await using Microsoft.Data.Sqlite.SqliteConnection connection =
            await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    private static PlayerProfileListItem MapPlayerProfile(PlayerProfileRow row)
    {
        return new PlayerProfileListItem(
            Guid.Parse(row.PlayerId),
            row.DisplayName,
            DateTime.Parse(row.CreatedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
            row.IsArchived == 1);
    }
}
