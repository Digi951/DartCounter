using Darts.Application.Matches;
using Darts.Application.Players;
using Darts.Application.Tests.TestDoubles;
using Darts.Domain.Matches;
using Darts.Domain.Rules;

namespace Darts.Application.Tests.Matches;

public sealed class MatchSetupServiceTests
{
    [Fact]
    public async Task StartMatchAsync_WithSelectedPlayers_CreatesAndPersistsActiveMatch()
    {
        InMemoryPlayerProfileRepository playerProfileRepository = new InMemoryPlayerProfileRepository();
        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository();
        MatchSetupService service = new MatchSetupService(playerProfileRepository, matchRepository);

        Guid firstPlayerId = Guid.NewGuid();
        Guid secondPlayerId = Guid.NewGuid();

        playerProfileRepository.PlayerProfiles.Add(new PlayerProfileListItem(firstPlayerId, "Alice", DateTime.UtcNow, false));
        playerProfileRepository.PlayerProfiles.Add(new PlayerProfileListItem(secondPlayerId, "Bob", DateTime.UtcNow, false));

        StartMatchRequest request = new StartMatchRequest(
            new List<Guid> { firstPlayerId, secondPlayerId },
            StartingScore.Score501,
            InRule.StraightIn,
            OutRule.DoubleOut);

        MatchStateDto result = await service.StartMatchAsync(request);

        result.MatchId.Should().NotBe(Guid.Empty);
        result.Players.Should().HaveCount(2);
        result.CurrentPlayerOrder.Should().Be(1);
        matchRepository.SaveMatchCallCount.Should().Be(1);
        matchRepository.ActiveMatch.Should().NotBeNull();
        matchRepository.ActiveMatch!.Players[0].RemainingScore.Value.Should().Be(501);
    }

    [Fact]
    public async Task StartMatchAsync_WhenAPlayerIsMissing_ThrowsInvalidOperationException()
    {
        InMemoryPlayerProfileRepository playerProfileRepository = new InMemoryPlayerProfileRepository();
        InMemoryMatchRepository matchRepository = new InMemoryMatchRepository();
        MatchSetupService service = new MatchSetupService(playerProfileRepository, matchRepository);

        Guid firstPlayerId = Guid.NewGuid();
        Guid missingPlayerId = Guid.NewGuid();

        playerProfileRepository.PlayerProfiles.Add(new PlayerProfileListItem(firstPlayerId, "Alice", DateTime.UtcNow, false));

        StartMatchRequest request = new StartMatchRequest(
            new List<Guid> { firstPlayerId, missingPlayerId },
            StartingScore.Score501,
            InRule.StraightIn,
            OutRule.StraightOut);

        Func<Task> action = async () => await service.StartMatchAsync(request);

        await action.Should().ThrowAsync<InvalidOperationException>();
    }
}
