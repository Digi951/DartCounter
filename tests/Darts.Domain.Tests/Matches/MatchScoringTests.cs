using Darts.Domain.Common;
using Darts.Domain.Matches;
using Darts.Domain.Rules;
using Darts.Domain.Throws;

namespace Darts.Domain.Tests.Matches;

public sealed class MatchScoringTests
{
    [Fact]
    public void CommitCurrentTurn_WhenScoreRemainsAboveZero_ReducesRemainingScore()
    {
        Match match = CreateMatch(OutRule.StraightOut);

        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));

        CommittedTurn committedTurn = match.CommitCurrentTurn();

        committedTurn.Outcome.Type.Should().Be(TurnOutcomeType.Completed);
        committedTurn.AppliedScore.Should().Be(180);
        match.Players[0].RemainingScore.Value.Should().Be(321);
        match.CurrentPlayerOrder.Should().Be(2);
    }

    [Fact]
    public void CommitCurrentTurn_WhenScoreWouldGoBelowZero_ResolvesAsBust()
    {
        Match match = CreateMatch(OutRule.StraightOut);
        SetRemainingScore(match, 40);

        match.AddThrow(BoardTarget.Triple(20));

        CommittedTurn committedTurn = match.CommitCurrentTurn();

        committedTurn.Outcome.Type.Should().Be(TurnOutcomeType.Bust);
        committedTurn.Outcome.BustReason.Should().Be(BustReason.BelowZero);
        match.Players[0].RemainingScore.Value.Should().Be(40);
        committedTurn.AppliedScore.Should().Be(0);
    }

    [Fact]
    public void CommitCurrentTurn_WhenDoubleOutRequiredAndPlayerLeavesOne_ResolvesAsBust()
    {
        Match match = CreateMatch(OutRule.DoubleOut);
        SetRemainingScore(match, 32);

        match.AddThrow(BoardTarget.Single(15));
        match.AddThrow(BoardTarget.Single(16));

        CommittedTurn committedTurn = match.CommitCurrentTurn();

        committedTurn.Outcome.Type.Should().Be(TurnOutcomeType.Bust);
        committedTurn.Outcome.BustReason.Should().Be(BustReason.LeftScoreOne);
        match.Players[0].RemainingScore.Value.Should().Be(32);
    }

    [Fact]
    public void CommitCurrentTurn_WhenDoubleOutRequiredAndPlayerReachesZeroWithoutDouble_ResolvesAsBust()
    {
        Match match = CreateMatch(OutRule.DoubleOut);
        SetRemainingScore(match, 50);

        match.AddThrow(BoardTarget.Single(20));
        match.AddThrow(BoardTarget.Single(20));
        match.AddThrow(BoardTarget.Single(10));

        CommittedTurn committedTurn = match.CommitCurrentTurn();

        committedTurn.Outcome.Type.Should().Be(TurnOutcomeType.Bust);
        committedTurn.Outcome.BustReason.Should().Be(BustReason.ZeroWithoutRequiredDouble);
        match.Players[0].RemainingScore.Value.Should().Be(50);
    }

    [Fact]
    public void CommitCurrentTurn_WhenDoubleOutRequiredAndPlayerFinishesOnDouble_WinsMatch()
    {
        Match match = CreateMatch(OutRule.DoubleOut);
        Guid winningPlayerId = match.Players[0].PlayerId;
        SetRemainingScore(match, 40);

        match.AddThrow(BoardTarget.Double(20));

        CommittedTurn committedTurn = match.CommitCurrentTurn();

        committedTurn.Outcome.Type.Should().Be(TurnOutcomeType.Won);
        match.Status.Should().Be(MatchStatus.Finished);
        match.Players[0].RemainingScore.Value.Should().Be(0);
        match.WinnerPlayerId.Should().Be(winningPlayerId);
    }

    [Fact]
    public void AddThrow_WhenTurnAlreadyBusted_ThrowsDomainException()
    {
        Match match = CreateMatch(OutRule.DoubleOut);
        SetRemainingScore(match, 32);

        match.AddThrow(BoardTarget.Single(15));
        match.AddThrow(BoardTarget.Single(16));

        Action action = () => match.AddThrow(BoardTarget.Single(1));

        action.Should().Throw<DomainException>();
    }

    private static Match CreateMatch(OutRule outRule)
    {
        GameRules rules = new GameRules(StartingScore.Score501, InRule.StraightIn, outRule);

        List<MatchPlayerDefinition> players = new List<MatchPlayerDefinition>
        {
            new MatchPlayerDefinition(Guid.NewGuid(), "Alice"),
            new MatchPlayerDefinition(Guid.NewGuid(), "Bob")
        };

        return Match.Start(Guid.NewGuid(), rules, players);
    }

    private static void SetRemainingScore(Match match, int remainingScore)
    {
        match.Players[0].SetRemainingScore(new Score(remainingScore));
    }
}
