using System.Data.Common;

namespace Darts.Infrastructure.Persistence.Sqlite;

internal static class SqliteConnectionExtensions
{
    public static async Task ExecuteNonQueryAsync(
        this DbConnection connection,
        string commandText,
        CancellationToken cancellationToken)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = commandText;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
