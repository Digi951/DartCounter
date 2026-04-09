using Microsoft.Data.Sqlite;

namespace Darts.Infrastructure.Persistence.Sqlite;

public sealed class SqliteConnectionFactory
{
    private readonly SqliteDatabaseOptions _databaseOptions;

    public SqliteConnectionFactory(SqliteDatabaseOptions databaseOptions)
    {
        _databaseOptions = databaseOptions ?? throw new ArgumentNullException(nameof(databaseOptions));
    }

    public async Task<SqliteConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        SqliteConnection connection = new SqliteConnection(_databaseOptions.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
