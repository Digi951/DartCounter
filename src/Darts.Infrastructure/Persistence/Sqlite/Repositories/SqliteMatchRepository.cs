using System.Data.Common;
using Dapper;
using Darts.Application.Abstractions.Persistence;
using Darts.Domain.Matches;
using Darts.Domain.Rules;
using Darts.Domain.Throws;
using Darts.Infrastructure.Persistence.Sqlite.Rows;
using Microsoft.Data.Sqlite;

namespace Darts.Infrastructure.Persistence.Sqlite.Repositories;

public sealed class SqliteMatchRepository : IMatchRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteMatchRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<Match?> GetActiveMatchAsync(CancellationToken cancellationToken)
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
            WHERE is_active = 1
            LIMIT 1;
            """;

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

        MatchRow? matchRow = await connection.QuerySingleOrDefaultAsync<MatchRow>(
            new CommandDefinition(matchSql, cancellationToken: cancellationToken));

        if (matchRow is null)
        {
            return null;
        }

        return await LoadMatchAsync(connection, matchRow, cancellationToken);
    }

    public async Task SaveMatchAsync(Match match, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(match);

        await using SqliteConnection connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using DbTransaction transaction = await connection.BeginTransactionAsync(cancellationToken);

        MatchRow? existingMatchRow = await connection.QuerySingleOrDefaultAsync<MatchRow>(
            new CommandDefinition(
                """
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
                WHERE match_id = @MatchId;
                """,
                new { MatchId = match.Id.ToString("D") },
                transaction,
                cancellationToken: cancellationToken));

        DateTime startedUtc = existingMatchRow is null
            ? DateTime.UtcNow
            : DateTime.Parse(existingMatchRow.StartedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind);

        DateTime? finishedUtc = existingMatchRow?.FinishedUtc is null
            ? null
            : DateTime.Parse(existingMatchRow.FinishedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind);

        if (match.Status == MatchStatus.Finished && finishedUtc is null)
        {
            finishedUtc = DateTime.UtcNow;
        }

        if (match.Status == MatchStatus.InProgress)
        {
            finishedUtc = null;
        }

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE matches
                SET is_active = 0
                WHERE is_active = 1 AND match_id <> @MatchId;
                """,
                new { MatchId = match.Id.ToString("D") },
                transaction,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO matches
                (
                    match_id,
                    starting_score,
                    in_rule,
                    out_rule,
                    status,
                    current_player_order,
                    winner_player_id,
                    started_utc,
                    finished_utc,
                    is_active
                )
                VALUES
                (
                    @MatchId,
                    @StartingScore,
                    @InRule,
                    @OutRule,
                    @Status,
                    @CurrentPlayerOrder,
                    @WinnerPlayerId,
                    @StartedUtc,
                    @FinishedUtc,
                    @IsActive
                )
                ON CONFLICT(match_id) DO UPDATE SET
                    starting_score = excluded.starting_score,
                    in_rule = excluded.in_rule,
                    out_rule = excluded.out_rule,
                    status = excluded.status,
                    current_player_order = excluded.current_player_order,
                    winner_player_id = excluded.winner_player_id,
                    started_utc = excluded.started_utc,
                    finished_utc = excluded.finished_utc,
                    is_active = excluded.is_active;
                """,
                new
                {
                    MatchId = match.Id.ToString("D"),
                    StartingScore = match.Rules.StartingScore.Value,
                    InRule = (int)match.Rules.InRule,
                    OutRule = (int)match.Rules.OutRule,
                    Status = (int)match.Status,
                    match.CurrentPlayerOrder,
                    WinnerPlayerId = match.WinnerPlayerId?.ToString("D"),
                    StartedUtc = startedUtc.ToString("O"),
                    FinishedUtc = finishedUtc?.ToString("O"),
                    IsActive = match.Status == MatchStatus.InProgress ? 1 : 0
                },
                transaction,
                cancellationToken: cancellationToken));

        await DeleteMatchChildrenAsync(connection, transaction, match.Id, cancellationToken);
        await InsertPlayersAsync(connection, transaction, match, cancellationToken);
        await InsertCommittedTurnsAsync(connection, transaction, match, cancellationToken);
        await InsertCurrentTurnAsync(connection, transaction, match, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<Match> LoadMatchAsync(
        SqliteConnection connection,
        MatchRow matchRow,
        CancellationToken cancellationToken)
    {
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

        List<MatchThrowRow> turnThrowRows = (await connection.QueryAsync<MatchThrowRow>(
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

        List<CurrentTurnThrowRow> currentTurnRows = (await connection.QueryAsync<CurrentTurnThrowRow>(
            new CommandDefinition(
                """
                SELECT
                    match_id AS MatchId,
                    throw_sequence AS ThrowSequence,
                    board_area AS BoardArea,
                    segment_number AS SegmentNumber,
                    score AS Score
                FROM current_turn_throws
                WHERE match_id = @MatchId
                ORDER BY throw_sequence;
                """,
                new { MatchId = matchRow.MatchId },
                cancellationToken: cancellationToken))).ToList();

        List<MatchPlayerDefinition> playerDefinitions = new List<MatchPlayerDefinition>();

        foreach (MatchPlayerRow playerRow in playerRows)
        {
            playerDefinitions.Add(new MatchPlayerDefinition(Guid.Parse(playerRow.PlayerId), playerRow.DisplayName));
        }

        GameRules rules = new GameRules(
            new StartingScore(matchRow.StartingScore),
            (InRule)matchRow.InRule,
            (OutRule)matchRow.OutRule);

        Match match = Match.Start(Guid.Parse(matchRow.MatchId), rules, playerDefinitions);

        foreach (MatchTurnRow turnRow in turnRows)
        {
            List<MatchThrowRow> throwsForTurn = new List<MatchThrowRow>();

            foreach (MatchThrowRow throwRow in turnThrowRows)
            {
                if (throwRow.TurnNumber == turnRow.TurnNumber)
                {
                    throwsForTurn.Add(throwRow);
                }
            }

            foreach (MatchThrowRow throwRow in throwsForTurn)
            {
                match.AddThrow(MapBoardTarget(throwRow.BoardArea, throwRow.SegmentNumber));
            }

            match.CommitCurrentTurn();
        }

        foreach (CurrentTurnThrowRow currentTurnRow in currentTurnRows)
        {
            match.AddThrow(MapBoardTarget(currentTurnRow.BoardArea, currentTurnRow.SegmentNumber));
        }

        return match;
    }

    private static async Task DeleteMatchChildrenAsync(
        SqliteConnection connection,
        DbTransaction transaction,
        Guid matchId,
        CancellationToken cancellationToken)
    {
        string databaseMatchId = matchId.ToString("D");

        await connection.ExecuteAsync(
            new CommandDefinition(
                "DELETE FROM current_turn_throws WHERE match_id = @MatchId;",
                new { MatchId = databaseMatchId },
                transaction,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                "DELETE FROM match_turn_throws WHERE match_id = @MatchId;",
                new { MatchId = databaseMatchId },
                transaction,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                "DELETE FROM match_turns WHERE match_id = @MatchId;",
                new { MatchId = databaseMatchId },
                transaction,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                "DELETE FROM match_players WHERE match_id = @MatchId;",
                new { MatchId = databaseMatchId },
                transaction,
                cancellationToken: cancellationToken));
    }

    private static async Task InsertPlayersAsync(
        SqliteConnection connection,
        DbTransaction transaction,
        Match match,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO match_players (match_id, player_order, player_id, display_name, remaining_score)
            VALUES (@MatchId, @PlayerOrder, @PlayerId, @DisplayName, @RemainingScore);
            """;

        foreach (MatchPlayer player in match.Players)
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    sql,
                    new
                    {
                        MatchId = match.Id.ToString("D"),
                        PlayerOrder = player.Order,
                        PlayerId = player.PlayerId.ToString("D"),
                        player.DisplayName,
                        RemainingScore = player.RemainingScore.Value
                    },
                    transaction,
                    cancellationToken: cancellationToken));
        }
    }

    private static async Task InsertCommittedTurnsAsync(
        SqliteConnection connection,
        DbTransaction transaction,
        Match match,
        CancellationToken cancellationToken)
    {
        const string turnSql = """
            INSERT INTO match_turns
            (
                match_id,
                turn_number,
                player_order,
                starting_score,
                raw_score,
                applied_score,
                ending_score,
                outcome_type,
                bust_reason
            )
            VALUES
            (
                @MatchId,
                @TurnNumber,
                @PlayerOrder,
                @StartingScore,
                @RawScore,
                @AppliedScore,
                @EndingScore,
                @OutcomeType,
                @BustReason
            );
            """;

        const string throwSql = """
            INSERT INTO match_turn_throws
            (
                match_id,
                turn_number,
                throw_sequence,
                board_area,
                segment_number,
                score
            )
            VALUES
            (
                @MatchId,
                @TurnNumber,
                @ThrowSequence,
                @BoardArea,
                @SegmentNumber,
                @Score
            );
            """;

        foreach (CommittedTurn committedTurn in match.TurnHistory)
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    turnSql,
                    new
                    {
                        MatchId = match.Id.ToString("D"),
                        TurnNumber = committedTurn.Number,
                        PlayerOrder = committedTurn.PlayerOrder,
                        StartingScore = committedTurn.StartingScore.Value,
                        committedTurn.RawScore,
                        committedTurn.AppliedScore,
                        EndingScore = committedTurn.EndingScore.Value,
                        OutcomeType = (int)committedTurn.Outcome.Type,
                        BustReason = (int)committedTurn.Outcome.BustReason
                    },
                    transaction,
                    cancellationToken: cancellationToken));

            for (int throwIndex = 0; throwIndex < committedTurn.Throws.Count; throwIndex++)
            {
                DartThrow dartThrow = committedTurn.Throws[throwIndex];

                await connection.ExecuteAsync(
                    new CommandDefinition(
                        throwSql,
                        new
                        {
                            MatchId = match.Id.ToString("D"),
                            TurnNumber = committedTurn.Number,
                            ThrowSequence = throwIndex + 1,
                            BoardArea = (int)dartThrow.Target.Area,
                            dartThrow.Target.SegmentNumber,
                            Score = dartThrow.Score
                        },
                        transaction,
                        cancellationToken: cancellationToken));
            }
        }
    }

    private static async Task InsertCurrentTurnAsync(
        SqliteConnection connection,
        DbTransaction transaction,
        Match match,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO current_turn_throws (match_id, throw_sequence, board_area, segment_number, score)
            VALUES (@MatchId, @ThrowSequence, @BoardArea, @SegmentNumber, @Score);
            """;

        for (int throwIndex = 0; throwIndex < match.CurrentTurn.Throws.Count; throwIndex++)
        {
            DartThrow dartThrow = match.CurrentTurn.Throws[throwIndex];

            await connection.ExecuteAsync(
                new CommandDefinition(
                    sql,
                    new
                    {
                        MatchId = match.Id.ToString("D"),
                        ThrowSequence = throwIndex + 1,
                        BoardArea = (int)dartThrow.Target.Area,
                        dartThrow.Target.SegmentNumber,
                        Score = dartThrow.Score
                    },
                    transaction,
                    cancellationToken: cancellationToken));
        }
    }

    private static BoardTarget MapBoardTarget(int boardArea, int? segmentNumber)
    {
        BoardArea area = (BoardArea)boardArea;

        return area switch
        {
            BoardArea.Miss => BoardTarget.Miss(),
            BoardArea.Single => BoardTarget.Single(segmentNumber ?? throw new InvalidOperationException("Single target requires a segment number.")),
            BoardArea.Double => BoardTarget.Double(segmentNumber ?? throw new InvalidOperationException("Double target requires a segment number.")),
            BoardArea.Triple => BoardTarget.Triple(segmentNumber ?? throw new InvalidOperationException("Triple target requires a segment number.")),
            BoardArea.OuterBull => BoardTarget.OuterBull(),
            BoardArea.Bull => BoardTarget.Bull(),
            _ => throw new InvalidOperationException("Unsupported board area in persistence.")
        };
    }
}
