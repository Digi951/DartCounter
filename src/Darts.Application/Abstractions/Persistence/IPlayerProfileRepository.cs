using Darts.Application.Players;

namespace Darts.Application.Abstractions.Persistence;

public interface IPlayerProfileRepository
{
    Task AddPlayerProfileAsync(PlayerProfileListItem playerProfile, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlayerProfileListItem>> GetPlayerProfilesByIdsAsync(
        IReadOnlyCollection<Guid> playerIds,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PlayerProfileListItem>> GetSelectablePlayerProfilesAsync(CancellationToken cancellationToken);

    Task DeletePlayerProfileAsync(Guid playerId, CancellationToken cancellationToken);

    Task DeleteAllPlayerProfilesAsync(CancellationToken cancellationToken);
}
