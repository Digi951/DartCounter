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
            BoardArea.OuterBull => "25",
            BoardArea.Bull => "Bull",
            BoardArea.Single => $"{target.SegmentNumber}",
            BoardArea.Double => $"D{target.SegmentNumber}",
            BoardArea.Triple => $"T{target.SegmentNumber}",
            _ => "Unknown"
        };
    }

    public static string Format(ThrowDto throwDto)
    {
        return throwDto.Area switch
        {
            BoardArea.Miss => "Miss",
            BoardArea.OuterBull => "25",
            BoardArea.Bull => "Bull",
            BoardArea.Single => $"{throwDto.SegmentNumber}",
            BoardArea.Double => $"D{throwDto.SegmentNumber}",
            BoardArea.Triple => $"T{throwDto.SegmentNumber}",
            _ => "Unknown"
        };
    }
}
