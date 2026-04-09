using Darts.Domain.Common;
using Darts.Domain.Rules;

namespace Darts.Domain.Tests.Rules;

public sealed class GameRulesTests
{
    [Fact]
    public void Constructor_WhenDoubleInIsRequested_ThrowsDomainException()
    {
        Action action = () => new GameRules(StartingScore.Score501, InRule.DoubleIn, OutRule.StraightOut);

        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WhenMasterOutIsRequested_ThrowsDomainException()
    {
        Action action = () => new GameRules(StartingScore.Score501, InRule.StraightIn, OutRule.MasterOut);

        action.Should().Throw<DomainException>();
    }
}
