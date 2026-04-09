using Microsoft.Data.Sqlite;

namespace Darts.Infrastructure.Persistence.Sqlite;

public sealed class SqliteDatabaseInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteDatabaseInitializer(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        string schemaSql = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Persistence", "Sqlite", "MvpSchema.sql"),
            cancellationToken);

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteNonQueryAsync(schemaSql, cancellationToken);
    }
}
