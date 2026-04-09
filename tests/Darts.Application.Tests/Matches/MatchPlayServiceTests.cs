using Darts.Application.Matches;
using Darts.Application.Tests.TestDoubles;
using Darts.Domain.Matches;
using Darts.Domain.Rules;
using Darts.Domain.Throws;

namespace Darts.Application.Tests.Matches;

public sealed class MatchPlayServiceTests
{
    [Fact]
    public async Task RegisterThrowAsync_LoadsActiveMatch_RegistersThrow_AndPersists()
    {
        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository
        {
            ActiveMatch = CreateMatch()
        };

        MatchPlayService service = new MatchPlayService(matchRepository);

        MatchStateDto result = await service.RegisterThrowAsync(BoardTarget.Triple(20));

        result.CurrentTurnThrows.Should().ContainSingle();
        result.CurrentTurnTotalScore.Should().Be(60);
        matchRepository.SaveMatchCallCount.Should().Be(1);
    }

    [Fact]
    public async Task RemoveLastThrowAsync_RemovesThrow_AndPersists()
    {
        Match match = CreateMatch();
        match.AddThrow(BoardTarget.Triple(20));
        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository
        {
            ActiveMatch = match
        };

        MatchPlayService service = new MatchPlayService(matchRepository);

        MatchStateDto result = await service.RemoveLastThrowAsync();

        result.CurrentTurnThrows.Should().BeEmpty();
        result.CurrentTurnTotalScore.Should().Be(0);
        matchRepository.SaveMatchCallCount.Should().Be(1);
    }

    [Fact]
    public async Task CommitTurnAsync_CommitsTurn_UpdatesScores_AndPersists()
    {
        Match match = CreateMatch();
        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));

        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository
        {
            ActiveMatch = match
        };

        MatchPlayService service = new MatchPlayService(matchRepository);

        MatchStateDto result = await service.CommitTurnAsync();

        result.TurnHistory.Should().ContainSingle();
        result.Players[0].RemainingScore.Should().Be(321);
        result.CurrentPlayerOrder.Should().Be(2);
        matchRepository.SaveMatchCallCount.Should().Be(1);
    }

    [Fact]
    public async Task UndoLastCommittedTurnAsync_RestoresPreviousState_AndPersists()
    {
        Match match = CreateMatch();
        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));
        match.AddThrow(BoardTarget.Triple(20));
        match.CommitCurrentTurn();

        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository
        {
            ActiveMatch = match
        };

        MatchPlayService service = new MatchPlayService(matchRepository);

        MatchStateDto result = await service.UndoLastCommittedTurnAsync();

        result.TurnHistory.Should().BeEmpty();
        result.Players[0].RemainingScore.Should().Be(501);
        result.CurrentPlayerOrder.Should().Be(1);
        matchRepository.SaveMatchCallCount.Should().Be(1);
    }

    [Fact]
    public async Task LoadActiveMatchAsync_WhenNoActiveMatchExists_ReturnsNull()
    {
        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository();
        MatchPlayService service = new MatchPlayService(matchRepository);

        MatchStateDto? result = await service.LoadActiveMatchAsync();

        result.Should().BeNull();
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
