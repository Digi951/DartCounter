namespace Darts.Infrastructure.Persistence.Sqlite;

public sealed class SqliteDatabaseOptions
{
    public string ConnectionString { get; }

    public SqliteDatabaseOptions(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string is required.", nameof(connectionString));
        }

        ConnectionString = connectionString.Trim();
    }
}
