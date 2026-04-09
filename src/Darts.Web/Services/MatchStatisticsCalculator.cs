using Darts.Application.Matches;
using Darts.Domain.Matches;
using Darts.Domain.Rules;
using Darts.Domain.Throws;

namespace Darts.Web.Services;

public static class MatchStatisticsCalculator
{
    public static MatchStatisticsSummary Build(MatchStateDto match)
    {
        ArgumentNullException.ThrowIfNull(match);

        Dictionary<Guid, PlayerStatisticsAccumulator> accumulators = new Dictionary<Guid, PlayerStatisticsAccumulator>();
        Dictionary<int, Guid> playerIdsByOrder = new Dictionary<int, Guid>();

        foreach (MatchPlayerStateDto player in match.Players)
        {
            accumulators.Add(player.PlayerId, new PlayerStatisticsAccumulator(player.PlayerId, player.Order));
            playerIdsByOrder.Add(player.Order, player.PlayerId);
        }

        int checkoutThreshold = match.OutRule == OutRule.StraightOut ? 60 : 170;

        foreach (CommittedTurnDto turn in match.TurnHistory)
        {
            Guid playerId = playerIdsByOrder[turn.PlayerOrder];
            PlayerStatisticsAccumulator accumulator = accumulators[playerId];

            accumulator.DartsThrown += turn.Throws.Count;
            accumulator.AppliedScore += turn.AppliedScore;
            accumulator.Triple20Count += CountTriple20(turn.Throws);

            if (turn.AppliedScore > accumulator.BestTurnScore)
            {
                accumulator.BestTurnScore = turn.AppliedScore;
            }

            if (turn.StartingScore <= checkoutThreshold)
            {
                accumulator.CheckoutOpportunities++;
            }

            if (turn.OutcomeType == TurnOutcomeType.Won)
            {
                accumulator.CheckoutSuccesses++;
            }
        }

        MatchPlayerStateDto currentPlayer = ResolveCurrentPlayer(match);

        if (match.CurrentTurnThrows.Count > 0)
        {
            PlayerStatisticsAccumulator accumulator = accumulators[currentPlayer.PlayerId];

            accumulator.DartsThrown += match.CurrentTurnThrows.Count;
            accumulator.AppliedScore += match.CurrentTurnTotalScore;
            accumulator.Triple20Count += CountTriple20(match.CurrentTurnThrows);

            if (match.CurrentTurnTotalScore > accumulator.BestTurnScore)
            {
                accumulator.BestTurnScore = match.CurrentTurnTotalScore;
            }
        }

        Dictionary<Guid, PlayerMatchStatistics> playerStatistics = new Dictionary<Guid, PlayerMatchStatistics>();

        foreach (KeyValuePair<Guid, PlayerStatisticsAccumulator> pair in accumulators)
        {
            PlayerStatisticsAccumulator accumulator = pair.Value;
            double threeDartAverage = accumulator.DartsThrown == 0
                ? 0.0
                : (double)accumulator.AppliedScore / accumulator.DartsThrown * 3.0;

            playerStatistics.Add(pair.Key, new PlayerMatchStatistics(
                accumulator.PlayerId,
                accumulator.PlayerOrder,
                accumulator.DartsThrown,
                accumulator.AppliedScore,
                threeDartAverage,
                accumulator.Triple20Count,
                accumulator.BestTurnScore,
                accumulator.CheckoutOpportunities,
                accumulator.CheckoutSuccesses));
        }

        return new MatchStatisticsSummary(playerStatistics);
    }

    private static MatchPlayerStateDto ResolveCurrentPlayer(MatchStateDto match)
    {
        foreach (MatchPlayerStateDto player in match.Players)
        {
            if (player.IsCurrentPlayer)
            {
                return player;
            }
        }

        return match.Players[0];
    }

    private static int CountTriple20(IReadOnlyList<ThrowDto> throws)
    {
        int count = 0;

        foreach (ThrowDto dartThrow in throws)
        {
            if (dartThrow.Area == BoardArea.Triple && dartThrow.SegmentNumber == 20)
            {
                count++;
            }
        }

        return count;
    }

    private sealed class PlayerStatisticsAccumulator
    {
        public Guid PlayerId { get; }

        public int PlayerOrder { get; }

        public int DartsThrown { get; set; }

        public int AppliedScore { get; set; }

        public int Triple20Count { get; set; }

        public int BestTurnScore { get; set; }

        public int CheckoutOpportunities { get; set; }

        public int CheckoutSuccesses { get; set; }

        public PlayerStatisticsAccumulator(Guid playerId, int playerOrder)
        {
            PlayerId = playerId;
            PlayerOrder = playerOrder;
        }
    }
}
