using Darts.Application.Settings;
using Darts.Application.Tests.TestDoubles;

namespace Darts.Application.Tests.Settings;

public sealed class AppSettingsServiceTests
{
    [Fact]
    public async Task SaveAppSettingsAsync_PersistsSettings()
    {
        InMemoryAppSettingsRepository repository = new InMemoryAppSettingsRepository();
        AppSettingsService service = new AppSettingsService(repository);
        AppSettings settings = new AppSettings(501, true);

        await service.SaveAppSettingsAsync(settings);

        repository.Settings.UseDoubleOutByDefault.Should().BeTrue();
        repository.Settings.PreferredStartingScore.Should().Be(501);
    }
}
