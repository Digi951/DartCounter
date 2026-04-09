using Darts.Application.Abstractions.Persistence;
using Darts.Domain.Matches;
using Darts.Domain.Throws;

namespace Darts.Application.Matches;

public sealed class MatchPlayService
{
    private readonly IMatchRepository _matchRepository;

    public MatchPlayService(IMatchRepository matchRepository)
    {
        _matchRepository = matchRepository ?? throw new ArgumentNullException(nameof(matchRepository));
    }

    public async Task<MatchStateDto?> LoadActiveMatchAsync(CancellationToken cancellationToken = default)
    {
        Match? match = await _matchRepository.GetActiveMatchAsync(cancellationToken);

        if (match is null)
        {
            return null;
        }

        return MatchStateMapper.Map(match);
    }

    public async Task<MatchStateDto> RegisterThrowAsync(
        BoardTarget target,
        CancellationToken cancellationToken = default)
    {
        Match match = await GetRequiredActiveMatchAsync(cancellationToken);
        match.AddThrow(target);
        await _matchRepository.SaveMatchAsync(match, cancellationToken);
        return MatchStateMapper.Map(match);
    }

    public async Task<MatchStateDto> RemoveLastThrowAsync(CancellationToken cancellationToken = default)
    {
        Match match = await GetRequiredActiveMatchAsync(cancellationToken);
        match.RemoveLastThrow();
        await _matchRepository.SaveMatchAsync(match, cancellationToken);
        return MatchStateMapper.Map(match);
    }

    public async Task<MatchStateDto> CommitTurnAsync(CancellationToken cancellationToken = default)
    {
        Match match = await GetRequiredActiveMatchAsync(cancellationToken);
        match.CommitCurrentTurn();
        await _matchRepository.SaveMatchAsync(match, cancellationToken);
        return MatchStateMapper.Map(match);
    }

    public async Task<MatchStateDto> UndoLastCommittedTurnAsync(CancellationToken cancellationToken = default)
    {
        Match match = await GetRequiredActiveMatchAsync(cancellationToken);
        match.UndoLastCommittedTurn();
        await _matchRepository.SaveMatchAsync(match, cancellationToken);
        return MatchStateMapper.Map(match);
    }

    private async Task<Match> GetRequiredActiveMatchAsync(CancellationToken cancellationToken)
    {
        Match? match = await _matchRepository.GetActiveMatchAsync(cancellationToken);

        if (match is null)
        {
            throw new InvalidOperationException("There is no active match.");
        }

        return match;
    }
}
