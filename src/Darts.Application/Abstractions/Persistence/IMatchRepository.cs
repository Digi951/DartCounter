using Darts.Domain.Matches;

namespace Darts.Application.Abstractions.Persistence;

public interface IMatchRepository
{
    Task<Match?> GetActiveMatchAsync(CancellationToken cancellationToken);

    Task SaveMatchAsync(Match match, CancellationToken cancellationToken);
}
