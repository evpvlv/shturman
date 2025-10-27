namespace Shturman.ValueObjects;

public record Route
{
    public required char[] Vertexes { get; init; }
    public required int TotalDistance { get; init; }

    public static Route Empty => new()
    {
        Vertexes = [],
        TotalDistance = 0
    };
}