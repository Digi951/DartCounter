using Darts.Domain.Common;
using Darts.Domain.Rules;
using Darts.Domain.Throws;

namespace Darts.Domain.Matches;

public sealed class Match
{
    private readonly List<MatchPlayer> _players;
    private readonly List<CommittedTurn> _turnHistory;
    private int _currentPlayerIndex;

    public Guid Id { get; }

    public GameRules Rules { get; }

    public IReadOnlyList<MatchPlayer> Players => _players;

    public IReadOnlyList<CommittedTurn> TurnHistory => _turnHistory;

    public CurrentTurn CurrentTurn { get; }

    public MatchStatus Status { get; private set; }

    public Guid? WinnerPlayerId { get; private set; }

    public int CurrentPlayerOrder => _currentPlayerIndex + 1;

    private Match(Guid id, GameRules rules, List<MatchPlayer> players)
    {
        Id = id;
        Rules = rules;
        _players = players;
        _turnHistory = new List<CommittedTurn>();
        CurrentTurn = new CurrentTurn();
        Status = MatchStatus.InProgress;
        WinnerPlayerId = null;
        _currentPlayerIndex = 0;
    }

    public static Match Start(Guid id, GameRules rules, IReadOnlyCollection<MatchPlayerDefinition> playerDefinitions)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("Match id cannot be empty.");
        }

        if (playerDefinitions.Count < 1 || playerDefinitions.Count > 4)
        {
            throw new DomainException("A match must contain between one and four players.");
        }

        HashSet<Guid> playerIds = new HashSet<Guid>();
        List<MatchPlayer> players = new List<MatchPlayer>();
        int playerOrder = 1;

        foreach (MatchPlayerDefinition playerDefinition in playerDefinitions)
        {
            if (!playerIds.Add(playerDefinition.PlayerId))
            {
                throw new DomainException("A match cannot contain the same player more than once.");
            }

            MatchPlayer player = new MatchPlayer(
                playerDefinition.PlayerId,
                playerDefinition.DisplayName,
                playerOrder,
                rules.StartingScore.ToScore());

            players.Add(player);
            playerOrder++;
        }

        return new Match(id, rules, players);
    }

    public void AddThrow(BoardTarget target)
    {
        AddThrow(new DartThrow(target));
    }

    public void AddThrow(DartThrow dartThrow)
    {
        EnsureMatchInProgress();

        if (CurrentTurn.IsFull)
        {
            throw new DomainException("The current turn already contains three throws.");
        }

        MatchPlayer currentPlayer = GetCurrentPlayer();

        if (!CurrentTurn.IsEmpty)
        {
            TurnProgress existingTurnProgress = EvaluateTurnProgress(currentPlayer.RemainingScore, CurrentTurn.Throws, false);

            if (existingTurnProgress.IsTerminal)
            {
                throw new DomainException("The current turn is already resolved and cannot accept more throws.");
            }
        }

        CurrentTurn.AddThrow(dartThrow);
    }

    public DartThrow RemoveLastThrow()
    {
        EnsureMatchInProgress();
        return CurrentTurn.RemoveLastThrow();
    }

    public CommittedTurn CommitCurrentTurn()
    {
        EnsureMatchInProgress();

        if (CurrentTurn.IsEmpty)
        {
            throw new DomainException("The current turn cannot be committed without any throws.");
        }

        MatchPlayer currentPlayer = GetCurrentPlayer();
        TurnProgress turnProgress = EvaluateTurnProgress(currentPlayer.RemainingScore, CurrentTurn.Throws, true);
        TurnOutcome turnOutcome = CreateTurnOutcome(turnProgress);
        CommittedTurn committedTurn = new CommittedTurn(
            _turnHistory.Count + 1,
            currentPlayer.Order,
            currentPlayer.RemainingScore,
            CurrentTurn.Throws,
            turnProgress.AppliedScore,
            turnProgress.EndingScore,
            turnOutcome);

        _turnHistory.Add(committedTurn);
        CurrentTurn.Clear();

        if (turnOutcome.Type == TurnOutcomeType.Bust)
        {
            AdvanceToNextPlayer();
            return committedTurn;
        }

        currentPlayer.SetRemainingScore(turnProgress.EndingScore);

        if (turnOutcome.Type == TurnOutcomeType.Won)
        {
            Status = MatchStatus.Finished;
            WinnerPlayerId = currentPlayer.PlayerId;
            return committedTurn;
        }

        AdvanceToNextPlayer();
        return committedTurn;
    }

    public CommittedTurn UndoLastCommittedTurn()
    {
        if (_turnHistory.Count == 0)
        {
            throw new DomainException("There is no committed turn to undo.");
        }

        if (!CurrentTurn.IsEmpty)
        {
            throw new DomainException("The current turn must be empty before undoing a committed turn.");
        }

        int lastTurnIndex = _turnHistory.Count - 1;
        CommittedTurn lastCommittedTurn = _turnHistory[lastTurnIndex];
        _turnHistory.RemoveAt(lastTurnIndex);

        MatchPlayer affectedPlayer = _players[lastCommittedTurn.PlayerOrder - 1];
        affectedPlayer.SetRemainingScore(lastCommittedTurn.StartingScore);

        _currentPlayerIndex = lastCommittedTurn.PlayerOrder - 1;
        Status = MatchStatus.InProgress;
        WinnerPlayerId = null;

        return lastCommittedTurn;
    }

    private MatchPlayer GetCurrentPlayer()
    {
        return _players[_currentPlayerIndex];
    }

    private void EnsureMatchInProgress()
    {
        if (Status != MatchStatus.InProgress)
        {
            throw new DomainException("The match is already finished.");
        }
    }

    private void AdvanceToNextPlayer()
    {
        _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
    }

    private TurnOutcome CreateTurnOutcome(TurnProgress turnProgress)
    {
        if (turnProgress.IsWinningTurn)
        {
            return TurnOutcome.Won();
        }

        if (turnProgress.IsTerminal)
        {
            return TurnOutcome.Bust(turnProgress.BustReason);
        }

        return TurnOutcome.Completed();
    }

    private TurnProgress EvaluateTurnProgress(
        Score startingScore,
        IReadOnlyList<DartThrow> throws,
        bool enforceNoThrowsAfterTerminalState)
    {
        Score remainingScore = startingScore;
        int appliedScore = 0;

        for (int throwIndex = 0; throwIndex < throws.Count; throwIndex++)
        {
            DartThrow dartThrow = throws[throwIndex];
            int nextScoreValue = remainingScore.Value - dartThrow.Score;
            bool hasFollowingThrows = throwIndex < throws.Count - 1;

            if (nextScoreValue < 0)
            {
                EnsureNoThrowsAfterTerminalState(enforceNoThrowsAfterTerminalState, hasFollowingThrows);
                return new TurnProgress(true, false, BustReason.BelowZero, startingScore, 0);
            }

            if (Rules.OutRule == OutRule.DoubleOut && nextScoreValue == 1)
            {
                EnsureNoThrowsAfterTerminalState(enforceNoThrowsAfterTerminalState, hasFollowingThrows);
                return new TurnProgress(true, false, BustReason.LeftScoreOne, startingScore, 0);
            }

            if (nextScoreValue == 0)
            {
                if (Rules.OutRule == OutRule.DoubleOut && !dartThrow.IsDouble)
                {
                    EnsureNoThrowsAfterTerminalState(enforceNoThrowsAfterTerminalState, hasFollowingThrows);
                    return new TurnProgress(true, false, BustReason.ZeroWithoutRequiredDouble, startingScore, 0);
                }

                EnsureNoThrowsAfterTerminalState(enforceNoThrowsAfterTerminalState, hasFollowingThrows);
                return new TurnProgress(true, true, BustReason.None, Score.Zero, startingScore.Value);
            }

            remainingScore = new Score(nextScoreValue);
            appliedScore += dartThrow.Score;
        }

        return new TurnProgress(false, false, BustReason.None, remainingScore, appliedScore);
    }

    private static void EnsureNoThrowsAfterTerminalState(bool enforceNoThrowsAfterTerminalState, bool hasFollowingThrows)
    {
        if (enforceNoThrowsAfterTerminalState && hasFollowingThrows)
        {
            throw new DomainException("A turn cannot contain throws after a bust or winning throw.");
        }
    }

    private readonly record struct TurnProgress(
        bool IsTerminal,
        bool IsWinningTurn,
        BustReason BustReason,
        Score EndingScore,
        int AppliedScore);
}
