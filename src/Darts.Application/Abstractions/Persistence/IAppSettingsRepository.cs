using Darts.Application.Settings;

namespace Darts.Application.Abstractions.Persistence;

public interface IAppSettingsRepository
{
    Task<AppSettings> GetAppSettingsAsync(CancellationToken cancellationToken);

    Task SaveAppSettingsAsync(AppSettings settings, CancellationToken cancellationToken);
}
