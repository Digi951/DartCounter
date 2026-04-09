using Darts.Domain.Common;
using Darts.Domain.Matches;
using Darts.Domain.Throws;

namespace Darts.Domain.Tests.Matches;

public sealed class CurrentTurnTests
{
    [Fact]
    public void AddThrow_WhenLessThanThreeThrows_AddsThrow()
    {
        CurrentTurn turn = new CurrentTurn();

        turn.AddThrow(new DartThrow(BoardTarget.Triple(20)));
        turn.AddThrow(new DartThrow(BoardTarget.Single(20)));

        turn.Throws.Should().HaveCount(2);
        turn.TotalScore.Should().Be(80);
    }

    [Fact]
    public void AddThrow_WhenThreeThrowsAlreadyExist_ThrowsDomainException()
    {
        CurrentTurn turn = new CurrentTurn();

        turn.AddThrow(new DartThrow(BoardTarget.Single(20)));
        turn.AddThrow(new DartThrow(BoardTarget.Single(19)));
        turn.AddThrow(new DartThrow(BoardTarget.Single(18)));

        Action action = () => turn.AddThrow(new DartThrow(BoardTarget.Single(17)));

        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void RemoveLastThrow_RemovesMostRecentThrow()
    {
        CurrentTurn turn = new CurrentTurn();
        turn.AddThrow(new DartThrow(BoardTarget.Single(20)));
        turn.AddThrow(new DartThrow(BoardTarget.Double(10)));

        DartThrow removedThrow = turn.RemoveLastThrow();

        removedThrow.Score.Should().Be(20);
        turn.Throws.Should().ContainSingle();
        turn.TotalScore.Should().Be(20);
    }
}
