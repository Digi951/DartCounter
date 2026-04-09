using Darts.Domain.Matches;
using Darts.Domain.Throws;

namespace Darts.Application.Matches;

internal static class MatchStateMapper
{
    public static MatchStateDto Map(Match match)
    {
        List<MatchPlayerStateDto> players = new List<MatchPlayerStateDto>();

        foreach (MatchPlayer player in match.Players)
        {
            MatchPlayerStateDto playerState = new MatchPlayerStateDto(
                player.PlayerId,
                player.DisplayName,
                player.Order,
                player.RemainingScore.Value,
                player.Order == match.CurrentPlayerOrder && match.Status == MatchStatus.InProgress);

            players.Add(playerState);
        }

        List<ThrowDto> currentTurnThrows = new List<ThrowDto>();

        foreach (DartThrow dartThrow in match.CurrentTurn.Throws)
        {
            currentTurnThrows.Add(MapThrow(dartThrow));
        }

        List<CommittedTurnDto> turnHistory = new List<CommittedTurnDto>();

        foreach (CommittedTurn committedTurn in match.TurnHistory)
        {
            List<ThrowDto> committedThrows = new List<ThrowDto>();

            foreach (DartThrow dartThrow in committedTurn.Throws)
            {
                committedThrows.Add(MapThrow(dartThrow));
            }

            CommittedTurnDto turnDto = new CommittedTurnDto(
                committedTurn.Number,
                committedTurn.PlayerOrder,
                committedTurn.StartingScore.Value,
                committedTurn.RawScore,
                committedTurn.AppliedScore,
                committedTurn.EndingScore.Value,
                committedTurn.Outcome.Type,
                committedTurn.Outcome.BustReason,
                committedThrows);

            turnHistory.Add(turnDto);
        }

        return new MatchStateDto(
            match.Id,
            match.Status,
            match.CurrentPlayerOrder,
            match.WinnerPlayerId,
            match.Rules.StartingScore.Value,
            match.Rules.InRule,
            match.Rules.OutRule,
            players,
            currentTurnThrows,
            match.CurrentTurn.TotalScore,
            turnHistory);
    }

    private static ThrowDto MapThrow(DartThrow dartThrow)
    {
        BoardTarget target = dartThrow.Target;
        return new ThrowDto(target.Area, target.SegmentNumber, dartThrow.Score);
    }
}
