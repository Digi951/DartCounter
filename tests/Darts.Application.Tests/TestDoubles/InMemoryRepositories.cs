using Darts.Application.Abstractions.Persistence;
using Darts.Application.Players;
using Darts.Application.Settings;
using Darts.Domain.Matches;

namespace Darts.Application.Tests.TestDoubles;

internal sealed class InMemoryPlayerProfileRepository : IPlayerProfileRepository
{
    public List<PlayerProfileListItem> PlayerProfiles { get; } = new List<PlayerProfileListItem>();

    public Task AddPlayerProfileAsync(PlayerProfileListItem playerProfile, CancellationToken cancellationToken)
    {
        PlayerProfiles.Add(playerProfile);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<PlayerProfileListItem>> GetPlayerProfilesByIdsAsync(
        IReadOnlyCollection<Guid> playerIds,
        CancellationToken cancellationToken)
    {
        List<PlayerProfileListItem> results = new List<PlayerProfileListItem>();

        foreach (Guid playerId in playerIds)
        {
            foreach (PlayerProfileListItem playerProfile in PlayerProfiles)
            {
                if (playerProfile.PlayerId == playerId)
                {
                    results.Add(playerProfile);
                }
            }
        }

        return Task.FromResult<IReadOnlyList<PlayerProfileListItem>>(results);
    }

    public Task<IReadOnlyList<PlayerProfileListItem>> GetSelectablePlayerProfilesAsync(CancellationToken cancellationToken)
    {
        List<PlayerProfileListItem> results = new List<PlayerProfileListItem>();

        foreach (PlayerProfileListItem playerProfile in PlayerProfiles)
        {
            if (!playerProfile.IsArchived)
            {
                results.Add(playerProfile);
            }
        }

        return Task.FromResult<IReadOnlyList<PlayerProfileListItem>>(results);
    }

    public Task DeletePlayerProfileAsync(Guid playerId, CancellationToken cancellationToken)
    {
        PlayerProfiles.RemoveAll(p => p.PlayerId == playerId);
        return Task.CompletedTask;
    }

    public Task DeleteAllPlayerProfilesAsync(CancellationToken cancellationToken)
    {
        PlayerProfiles.Clear();
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryMatchRepository : IMatchRepository
{
    public Match? ActiveMatch { get; set; }

    public int SaveMatchCallCount { get; private set; }

    public Task<Match?> GetActiveMatchAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(ActiveMatch);
    }

    public Task SaveMatchAsync(Match match, CancellationToken cancellationToken)
    {
        ActiveMatch = match;
        SaveMatchCallCount++;
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryAppSettingsRepository : IAppSettingsRepository
{
    public AppSettings Settings { get; set; } = AppSettings.Default;

    public Task<AppSettings> GetAppSettingsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(Settings);
    }

    public Task SaveAppSettingsAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        Settings = settings;
        return Task.CompletedTask;
    }
}
