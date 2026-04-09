using Darts.Application.Abstractions.Persistence;
using Darts.Application.Matches;
using Darts.Application.Players;
using Darts.Application.Settings;
using Darts.Domain.Rules;
using Darts.Domain.Throws;

namespace Darts.Web.Services;

public sealed class PhaseOneMvpService
{
    private readonly PlayerProfileService _playerProfileService;
    private readonly MatchSetupService _matchSetupService;
    private readonly MatchPlayService _matchPlayService;
    private readonly AppSettingsService _appSettingsService;
    private readonly ICompletedMatchHistoryRepository _completedMatchHistoryRepository;

    public PhaseOneMvpService(
        PlayerProfileService playerProfileService,
        MatchSetupService matchSetupService,
        MatchPlayService matchPlayService,
        AppSettingsService appSettingsService,
        ICompletedMatchHistoryRepository completedMatchHistoryRepository)
    {
        _playerProfileService = playerProfileService ?? throw new ArgumentNullException(nameof(playerProfileService));
        _matchSetupService = matchSetupService ?? throw new ArgumentNullException(nameof(matchSetupService));
        _matchPlayService = matchPlayService ?? throw new ArgumentNullException(nameof(matchPlayService));
        _appSettingsService = appSettingsService ?? throw new ArgumentNullException(nameof(appSettingsService));
        _completedMatchHistoryRepository = completedMatchHistoryRepository ?? throw new ArgumentNullException(nameof(completedMatchHistoryRepository));
    }

    public string PlaceholderPersistenceMessage =>
        "SQLite persistence is active for player profiles, settings, active matches, and completed matches. The UI still follows a lightweight Phase 1 MVP flow.";

    public async Task<IReadOnlyList<PlayerProfileListItem>> GetPlayersAsync(CancellationToken cancellationToken = default)
    {
        return await _playerProfileService.GetSelectablePlayerProfilesAsync(cancellationToken);
    }

    public async Task<PlayerProfileListItem> CreatePlayerAsync(string displayName, CancellationToken cancellationToken = default)
    {
        CreatePlayerProfileRequest request = new CreatePlayerProfileRequest(displayName);
        return await _playerProfileService.CreatePlayerProfileAsync(request, cancellationToken);
    }

    public Task DeletePlayerAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        return _playerProfileService.DeletePlayerProfileAsync(playerId, cancellationToken);
    }

    public async Task<bool> GetDefaultDoubleOutAsync(CancellationToken cancellationToken = default)
    {
        AppSettings settings = await _appSettingsService.GetAppSettingsAsync(cancellationToken);
        return settings.UseDoubleOutByDefault;
    }

    public async Task<int> GetDefaultStartingScoreAsync(CancellationToken cancellationToken = default)
    {
        AppSettings settings = await _appSettingsService.GetAppSettingsAsync(cancellationToken);
        return settings.PreferredStartingScore;
    }

    public async Task SaveDefaultSettingsAsync(int startingScore, bool useDoubleOut, CancellationToken cancellationToken = default)
    {
        await _appSettingsService.SaveAppSettingsAsync(new AppSettings(startingScore, useDoubleOut), cancellationToken);
    }

    public async Task<MatchStateDto> StartMatchAsync(
        IReadOnlyCollection<Guid> playerIds,
        int startingScore,
        bool useDoubleOut,
        CancellationToken cancellationToken = default)
    {
        StartMatchRequest request = new StartMatchRequest(
            playerIds,
            new StartingScore(startingScore),
            InRule.StraightIn,
            useDoubleOut ? OutRule.DoubleOut : OutRule.StraightOut);

        MatchStateDto match = await _matchSetupService.StartMatchAsync(request, cancellationToken);
        await SaveDefaultSettingsAsync(startingScore, useDoubleOut, cancellationToken);
        return match;
    }

    public Task<MatchStateDto?> LoadActiveMatchAsync(CancellationToken cancellationToken = default)
    {
        return _matchPlayService.LoadActiveMatchAsync(cancellationToken);
    }

    public async Task<MatchStateDto> RegisterThrowAsync(BoardTarget target, CancellationToken cancellationToken = default)
    {
        return await _matchPlayService.RegisterThrowAsync(target, cancellationToken);
    }

    public async Task<MatchStateDto> RemoveLastThrowAsync(CancellationToken cancellationToken = default)
    {
        return await _matchPlayService.RemoveLastThrowAsync(cancellationToken);
    }

    public async Task<MatchStateDto> CommitTurnAsync(CancellationToken cancellationToken = default)
    {
        return await _matchPlayService.CommitTurnAsync(cancellationToken);
    }

    public async Task<MatchStateDto> UndoLastCommittedTurnAsync(CancellationToken cancellationToken = default)
    {
        return await _matchPlayService.UndoLastCommittedTurnAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CompletedMatchSummary>> GetCompletedMatchesAsync(CancellationToken cancellationToken = default)
    {
        return await _completedMatchHistoryRepository.GetCompletedMatchesAsync(cancellationToken);
    }

    public async Task<CompletedMatchDetail?> GetCompletedMatchDetailAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        return await _completedMatchHistoryRepository.GetCompletedMatchAsync(matchId, cancellationToken);
    }

    public Task DeleteMatchAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        return _completedMatchHistoryRepository.DeleteMatchAsync(matchId, cancellationToken);
    }

    public async Task ResetAllDataAsync(CancellationToken cancellationToken = default)
    {
        await _completedMatchHistoryRepository.DeleteAllMatchesAsync(cancellationToken);
        await _playerProfileService.DeleteAllPlayerProfilesAsync(cancellationToken);
    }

    public async Task<CompletedMatchDetail?> GetLatestCompletedMatchAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CompletedMatchSummary> completedMatches =
            await _completedMatchHistoryRepository.GetCompletedMatchesAsync(cancellationToken);

        if (completedMatches.Count == 0)
        {
            return null;
        }

        CompletedMatchSummary latestCompletedMatch = completedMatches[0];
        return await _completedMatchHistoryRepository.GetCompletedMatchAsync(latestCompletedMatch.MatchId, cancellationToken);
    }
}
