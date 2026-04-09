using Darts.Application.Matches;
using Darts.Domain.Throws;

namespace Darts.Web.Services;

public static class ThrowDisplayFormatter
{
    public static string Format(BoardTarget target)
    {
        return target.Area switch
        {
            BoardArea.Miss => "Miss",
            BoardArea.OuterBull => "Outer Bull",
            BoardArea.Bull => "Bull",
            BoardArea.Single => $"Single {target.SegmentNumber}",
            BoardArea.Double => $"Double {target.SegmentNumber}",
            BoardArea.Triple => $"Triple {target.SegmentNumber}",
            _ => "Unknown"
        };
    }

    public static string Format(ThrowDto throwDto)
    {
        return throwDto.Area switch
        {
            BoardArea.Miss => "Miss",
            BoardArea.OuterBull => "Outer Bull",
            BoardArea.Bull => "Bull",
            BoardArea.Single => $"Single {throwDto.SegmentNumber}",
            BoardArea.Double => $"Double {throwDto.SegmentNumber}",
            BoardArea.Triple => $"Triple {throwDto.SegmentNumber}",
            _ => "Unknown"
        };
    }
}
