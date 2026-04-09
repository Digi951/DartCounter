using Darts.Application.Abstractions.Persistence;
using Darts.Application.Players;
using Darts.Domain.Matches;
using Darts.Domain.Rules;

namespace Darts.Application.Matches;

public sealed class MatchSetupService
{
    private readonly IPlayerProfileRepository _playerProfileRepository;
    private readonly IMatchRepository _matchRepository;

    public MatchSetupService(
        IPlayerProfileRepository playerProfileRepository,
        IMatchRepository matchRepository)
    {
        _playerProfileRepository = playerProfileRepository ?? throw new ArgumentNullException(nameof(playerProfileRepository));
        _matchRepository = matchRepository ?? throw new ArgumentNullException(nameof(matchRepository));
    }

    public async Task<MatchStateDto> StartMatchAsync(
        StartMatchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        GameRules rules = new GameRules(request.StartingScore, request.InRule, request.OutRule);
        IReadOnlyCollection<Guid> requestedPlayerIds = request.PlayerIds;

        if (requestedPlayerIds.Count < 1 || requestedPlayerIds.Count > 4)
        {
            throw new InvalidOperationException("A match must contain between one and four players.");
        }

        IReadOnlyList<PlayerProfileListItem> playerProfiles =
            await _playerProfileRepository.GetPlayerProfilesByIdsAsync(requestedPlayerIds, cancellationToken);

        if (playerProfiles.Count != requestedPlayerIds.Count)
        {
            throw new InvalidOperationException("All selected player profiles must exist.");
        }

        List<MatchPlayerDefinition> playerDefinitions = new List<MatchPlayerDefinition>();

        foreach (Guid playerId in requestedPlayerIds)
        {
            PlayerProfileListItem? matchingProfile = null;

            foreach (PlayerProfileListItem playerProfile in playerProfiles)
            {
                if (playerProfile.PlayerId == playerId)
                {
                    matchingProfile = playerProfile;
                    break;
                }
            }

            if (matchingProfile is null || matchingProfile.IsArchived)
            {
                throw new InvalidOperationException("Archived or missing players cannot be used to start a match.");
            }

            playerDefinitions.Add(new MatchPlayerDefinition(matchingProfile.PlayerId, matchingProfile.DisplayName));
        }

        Match match = Match.Start(Guid.NewGuid(), rules, playerDefinitions);

        await _matchRepository.SaveMatchAsync(match, cancellationToken);
        return MatchStateMapper.Map(match);
    }
}
