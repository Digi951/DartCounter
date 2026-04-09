using Darts.Application.Abstractions.Persistence;

namespace Darts.Application.Settings;

public sealed class AppSettingsService
{
    private readonly IAppSettingsRepository _appSettingsRepository;

    public AppSettingsService(IAppSettingsRepository appSettingsRepository)
    {
        _appSettingsRepository = appSettingsRepository ?? throw new ArgumentNullException(nameof(appSettingsRepository));
    }

    public Task<AppSettings> GetAppSettingsAsync(CancellationToken cancellationToken = default)
    {
        return _appSettingsRepository.GetAppSettingsAsync(cancellationToken);
    }

    public Task SaveAppSettingsAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return _appSettingsRepository.SaveAppSettingsAsync(settings, cancellationToken);
    }
}
