namespace Shturman.ValueObjects;

public record Input
{
    public required char[] Vertexes { get; init; }
    public required char[] RouteVertexes { get; init; }
    public required IReadOnlyList<Edge> Edges { get; init; }
}