using Darts.Application.Matches;

namespace Darts.Application.Abstractions.Persistence;

public interface ICompletedMatchHistoryRepository
{
    Task<IReadOnlyList<CompletedMatchSummary>> GetCompletedMatchesAsync(CancellationToken cancellationToken);

    Task<CompletedMatchDetail?> GetCompletedMatchAsync(Guid matchId, CancellationToken cancellationToken);

    Task DeleteMatchAsync(Guid matchId, CancellationToken cancellationToken);

    Task DeleteAllMatchesAsync(CancellationToken cancellationToken);
}
