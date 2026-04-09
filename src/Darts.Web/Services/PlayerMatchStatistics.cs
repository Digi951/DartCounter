namespace Darts.Web.Services;

public sealed record PlayerMatchStatistics
{
    public Guid PlayerId { get; }

    public int PlayerOrder { get; }

    public int DartsThrown { get; }

    public int AppliedScore { get; }

    public double ThreeDartAverage { get; }

    public int Triple20Count { get; }

    public int BestTurnScore { get; }

    public int CheckoutOpportunities { get; }

    public int CheckoutSuccesses { get; }

    public double CheckoutPercentage => CheckoutOpportunities == 0
        ? 0.0
        : (double)CheckoutSuccesses / CheckoutOpportunities * 100.0;

    public PlayerMatchStatistics(
        Guid playerId,
        int playerOrder,
        int dartsThrown,
        int appliedScore,
        double threeDartAverage,
        int triple20Count,
        int bestTurnScore,
        int checkoutOpportunities,
        int checkoutSuccesses)
    {
        PlayerId = playerId;
        PlayerOrder = playerOrder;
        DartsThrown = dartsThrown;
        AppliedScore = appliedScore;
        ThreeDartAverage = threeDartAverage;
        Triple20Count = triple20Count;
        BestTurnScore = bestTurnScore;
        CheckoutOpportunities = checkoutOpportunities;
        CheckoutSuccesses = checkoutSuccesses;
    }
}
