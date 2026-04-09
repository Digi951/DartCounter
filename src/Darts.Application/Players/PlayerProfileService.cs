using Darts.Application.Abstractions.Persistence;

namespace Darts.Application.Players;

public sealed class PlayerProfileService
{
    private readonly IPlayerProfileRepository _playerProfileRepository;

    public PlayerProfileService(IPlayerProfileRepository playerProfileRepository)
    {
        _playerProfileRepository = playerProfileRepository ?? throw new ArgumentNullException(nameof(playerProfileRepository));
    }

    public async Task<PlayerProfileListItem> CreatePlayerProfileAsync(
        CreatePlayerProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        PlayerProfileListItem playerProfile = new PlayerProfileListItem(
            Guid.NewGuid(),
            request.DisplayName,
            DateTime.UtcNow,
            false);

        await _playerProfileRepository.AddPlayerProfileAsync(playerProfile, cancellationToken);
        return playerProfile;
    }

    public Task<IReadOnlyList<PlayerProfileListItem>> GetSelectablePlayerProfilesAsync(
        CancellationToken cancellationToken = default)
    {
        return _playerProfileRepository.GetSelectablePlayerProfilesAsync(cancellationToken);
    }

    public Task DeletePlayerProfileAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        return _playerProfileRepository.DeletePlayerProfileAsync(playerId, cancellationToken);
    }

    public Task DeleteAllPlayerProfilesAsync(CancellationToken cancellationToken = default)
    {
        return _playerProfileRepository.DeleteAllPlayerProfilesAsync(cancellationToken);
    }
}
