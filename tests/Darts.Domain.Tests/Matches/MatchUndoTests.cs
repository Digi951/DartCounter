using Darts.Domain.Matches;
using Darts.Domain.Rules;
using Darts.Domain.Throws;

namespace Darts.Domain.Tests.Matches;

public sealed class MatchUndoTests
{
    [Fact]
    public void UndoLastCommittedTurn_RestoresPreviousScoreAndCurrentPlayer()
    {
        Match match = CreateMatch();
        Guid firstPlayerId = match.Players[0].PlayerId;

        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));
        match.CommitCurrentTurn();

        CommittedTurn undoneTurn = match.UndoLastCommittedTurn();

        match.Players[0].PlayerId.Should().Be(firstPlayerId);
        match.Players[0].RemainingScore.Value.Should().Be(501);
        match.CurrentPlayerOrder.Should().Be(1);
        match.TurnHistory.Should().BeEmpty();
        undoneTurn.AppliedScore.Should().Be(180);
    }

    private static Match CreateMatch()
    {
        GameRules rules = new GameRules(StartingScore.Score501, InRule.StraightIn, OutRule.StraightOut);

        List<MatchPlayerDefinition> players = new List<MatchPlayerDefinition>
        {
            new MatchPlayerDefinition(Guid.NewGuid(), "Alice"),
            new MatchPlayerDefinition(Guid.NewGuid(), "Bob")
        };

        return Match.Start(Guid.NewGuid(), rules, players);
    }
}
