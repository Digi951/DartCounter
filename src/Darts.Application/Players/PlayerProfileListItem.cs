namespace Darts.Application.Players;

public sealed record PlayerProfileListItem
{
    public Guid PlayerId { get; }

    public string DisplayName { get; }

    public DateTime CreatedUtc { get; }

    public bool IsArchived { get; }

    public PlayerProfileListItem(Guid playerId, string displayName, DateTime createdUtc, bool isArchived)
    {
        if (playerId == Guid.Empty)
        {
            throw new ArgumentException("Player id cannot be empty.", nameof(playerId));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        PlayerId = playerId;
        DisplayName = displayName.Trim();
        CreatedUtc = createdUtc;
        IsArchived = isArchived;
    }
}
