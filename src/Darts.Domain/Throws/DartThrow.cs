namespace Darts.Domain.Throws;

public readonly record struct DartThrow
{
    public BoardTarget Target { get; }

    public int Score => Target.Score;

    public bool IsDouble => Target.IsDouble;

    public bool IsMaster => Target.IsMaster;

    public DartThrow(BoardTarget target)
    {
        Target = target;
    }
}
