namespace Darts.Web.Services;

public sealed class MatchStatisticsSummary
{
    private readonly IReadOnlyDictionary<Guid, PlayerMatchStatistics> _playersById;

    public MatchStatisticsSummary(IReadOnlyDictionary<Guid, PlayerMatchStatistics> playersById)
    {
        _playersById = playersById ?? throw new ArgumentNullException(nameof(playersById));
    }

    public PlayerMatchStatistics GetPlayerStatistics(Guid playerId)
    {
        if (_playersById.TryGetValue(playerId, out PlayerMatchStatistics? statistics))
        {
            return statistics;
        }

        throw new InvalidOperationException("Player statistics could not be resolved for the active match.");
    }
}
