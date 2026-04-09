using Darts.Domain.Common;
using Darts.Domain.Throws;

namespace Darts.Domain.Tests.Throws;

public sealed class BoardTargetTests
{
    [Fact]
    public void Double20_HasScore40()
    {
        BoardTarget target = BoardTarget.Double(20);

        target.Score.Should().Be(40);
        target.IsDouble.Should().BeTrue();
    }

    [Fact]
    public void Bull_HasScore50_AndCountsAsDouble()
    {
        BoardTarget target = BoardTarget.Bull();

        target.Score.Should().Be(50);
        target.IsDouble.Should().BeTrue();
    }

    [Fact]
    public void TripleSegmentOutsideRange_ThrowsDomainException()
    {
        Action action = () => BoardTarget.Triple(21);

        action.Should().Throw<DomainException>();
    }
}
