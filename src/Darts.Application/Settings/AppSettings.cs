namespace Darts.Application.Settings;

public sealed record AppSettings
{
    public int PreferredStartingScore { get; }

    public bool UseDoubleOutByDefault { get; }

    public AppSettings(int preferredStartingScore, bool useDoubleOutByDefault)
    {
        PreferredStartingScore = preferredStartingScore;
        UseDoubleOutByDefault = useDoubleOutByDefault;
    }

    public static AppSettings Default => new(501, false);
}
