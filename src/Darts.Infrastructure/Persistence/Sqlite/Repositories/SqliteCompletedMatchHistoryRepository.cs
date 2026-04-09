using Dapper;
using Darts.Application.Abstractions.Persistence;
using Darts.Application.Matches;
using Darts.Domain.Matches;
using Darts.Domain.Rules;
using Darts.Domain.Throws;
using Darts.Infrastructure.Persistence.Sqlite.Rows;
using Microsoft.Data.Sqlite;

namespace Darts.Infrastructure.Persistence.Sqlite.Repositories;

public sealed class SqliteCompletedMatchHistoryRepository : ICompletedMatchHistoryRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteCompletedMatchHistoryRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IReadOnlyList<CompletedMatchSummary>> GetCompletedMatchesAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                m.match_id AS MatchId,
                m.started_utc AS StartedUtc,
                m.finished_utc AS FinishedUtc,
                m.starting_score AS StartingScore,
                m.out_rule AS OutRule,
                m.winner_player_id AS WinnerPlayerId,
                winner.display_name AS WinnerDisplayName,
                COUNT(players.player_id) AS PlayerCount
            FROM matches m
            INNER JOIN match_players players
                ON players.match_id = m.match_id
            LEFT JOIN match_players winner
                ON winner.match_id = m.match_id
               AND winner.player_id = m.winner_player_id
            WHERE m.status = @FinishedStatus
            GROUP BY
                m.match_id,
                m.started_utc,
                m.finished_utc,
                m.starting_score,
                m.out_rule,
                m.winner_player_id,
                winner.display_name
            ORDER BY m.finished_utc DESC, m.started_utc DESC;
            """;

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

        IEnumerable<CompletedMatchSummaryRow> rows = await connection.QueryAsync<CompletedMatchSummaryRow>(
            new CommandDefinition(
                sql,
                new { FinishedStatus = (int)MatchStatus.Finished },
                cancellationToken: cancellationToken));

        List<CompletedMatchSummary> results = new List<CompletedMatchSummary>();

        foreach (CompletedMatchSummaryRow row in rows)
        {
            results.Add(
                new CompletedMatchSummary(
                    Guid.Parse(row.MatchId),
                    DateTime.Parse(row.StartedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
                    row.FinishedUtc is null
                        ? null
                        : DateTime.Parse(row.FinishedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
                    row.StartingScore,
                    (OutRule)row.OutRule,
                    row.WinnerPlayerId is null ? null : Guid.Parse(row.WinnerPlayerId),
                    row.WinnerDisplayName,
                    row.PlayerCount));
        }

        return results;
    }

    public async Task<CompletedMatchDetail?> GetCompletedMatchAsync(Guid matchId, CancellationToken cancellationToken)
    {
        const string matchSql = """
            SELECT
                match_id AS MatchId,
                starting_score AS StartingScore,
                in_rule AS InRule,
                out_rule AS OutRule,
                status AS Status,
                current_player_order AS CurrentPlayerOrder,
                winner_player_id AS WinnerPlayerId,
                started_utc AS StartedUtc,
                finished_utc AS FinishedUtc,
                is_active AS IsActive
            FROM matches
            WHERE match_id = @MatchId
              AND status = @FinishedStatus;
            """;

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

        MatchRow? matchRow = await connection.QuerySingleOrDefaultAsync<MatchRow>(
            new CommandDefinition(
                matchSql,
                new { MatchId = matchId.ToString("D"), FinishedStatus = (int)MatchStatus.Finished },
                cancellationToken: cancellationToken));

        if (matchRow is null)
        {
            return null;
        }

        List<MatchPlayerRow> playerRows = (await connection.QueryAsync<MatchPlayerRow>(
            new CommandDefinition(
                """
                SELECT
                    match_id AS MatchId,
                    player_order AS PlayerOrder,
                    player_id AS PlayerId,
                    display_name AS DisplayName,
                    remaining_score AS RemainingScore
                FROM match_players
                WHERE match_id = @MatchId
                ORDER BY player_order;
                """,
                new { MatchId = matchRow.MatchId },
                cancellationToken: cancellationToken))).ToList();

        List<MatchTurnRow> turnRows = (await connection.QueryAsync<MatchTurnRow>(
            new CommandDefinition(
                """
                SELECT
                    match_id AS MatchId,
                    turn_number AS TurnNumber,
                    player_order AS PlayerOrder,
                    starting_score AS StartingScore,
                    raw_score AS RawScore,
                    applied_score AS AppliedScore,
                    ending_score AS EndingScore,
                    outcome_type AS OutcomeType,
                    bust_reason AS BustReason
                FROM match_turns
                WHERE match_id = @MatchId
                ORDER BY turn_number;
                """,
                new { MatchId = matchRow.MatchId },
                cancellationToken: cancellationToken))).ToList();

        List<MatchThrowRow> throwRows = (await connection.QueryAsync<MatchThrowRow>(
            new CommandDefinition(
                """
                SELECT
                    match_id AS MatchId,
                    turn_number AS TurnNumber,
                    throw_sequence AS ThrowSequence,
                    board_area AS BoardArea,
                    segment_number AS SegmentNumber,
                    score AS Score
                FROM match_turn_throws
                WHERE match_id = @MatchId
                ORDER BY turn_number, throw_sequence;
                """,
                new { MatchId = matchRow.MatchId },
                cancellationToken: cancellationToken))).ToList();

        List<CompletedMatchPlayer> players = new List<CompletedMatchPlayer>();

        foreach (MatchPlayerRow playerRow in playerRows)
        {
            players.Add(
                new CompletedMatchPlayer(
                    Guid.Parse(playerRow.PlayerId),
                    playerRow.DisplayName,
                    playerRow.PlayerOrder,
                    playerRow.RemainingScore));
        }

        List<CompletedMatchTurn> turns = new List<CompletedMatchTurn>();

        foreach (MatchTurnRow turnRow in turnRows)
        {
            List<ThrowDto> throwsForTurn = new List<ThrowDto>();

            foreach (MatchThrowRow throwRow in throwRows)
            {
                if (throwRow.TurnNumber == turnRow.TurnNumber)
                {
                    BoardArea boardArea = (BoardArea)throwRow.BoardArea;
                    throwsForTurn.Add(new ThrowDto(boardArea, throwRow.SegmentNumber, throwRow.Score));
                }
            }

            turns.Add(
                new CompletedMatchTurn(
                    turnRow.TurnNumber,
                    turnRow.PlayerOrder,
                    turnRow.StartingScore,
                    turnRow.AppliedScore,
                    turnRow.EndingScore,
                    (TurnOutcomeType)turnRow.OutcomeType,
                    (BustReason)turnRow.BustReason,
                    throwsForTurn));
        }

        return new CompletedMatchDetail(
            Guid.Parse(matchRow.MatchId),
            DateTime.Parse(matchRow.StartedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
            matchRow.FinishedUtc is null
                ? null
                : DateTime.Parse(matchRow.FinishedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
            matchRow.StartingScore,
            (InRule)matchRow.InRule,
            (OutRule)matchRow.OutRule,
            matchRow.WinnerPlayerId is null ? null : Guid.Parse(matchRow.WinnerPlayerId),
            players,
            turns);
    }

    public async Task DeleteMatchAsync(Guid matchId, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM matches WHERE match_id = @MatchId;";

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(sql, new { MatchId = matchId.ToString("D") }, cancellationToken: cancellationToken));
    }

    public async Task DeleteAllMatchesAsync(CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM matches;";

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }
}
