using Shturman.ValueObjects;

namespace Shturman.Entities;

public static class InputFileReader
{
    private const string VertexesLinePrefix = "# вершины: ";
    private const string RouteVertexesPrefix = "# точки для маршрута ";
    
    public static Input ReadEdges(string path)
    {
        var edges = new List<Edge>();
        char[] vertexes = null!;
        char[] routeVertexes = null!;
        
        foreach (var line in File.ReadLines(path))
        {
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            if (line.StartsWith(VertexesLinePrefix))
            {
                vertexes = ParseVertexesLines(line, VertexesLinePrefix);
                continue;
            }
            
            if (line.StartsWith(RouteVertexesPrefix))
            {
                routeVertexes = ParseVertexesLines(line, RouteVertexesPrefix);
                continue;
            }

            try
            {
                var edge = ParseEdgeLine(line);
                edges.Add(edge);
            }
            catch (Exception e)
            {
                throw new Exception($"Line {line} parsing error", e);
            }
        }

        if (vertexes == null || routeVertexes == null)
        {
            throw new Exception($"Input file must contain lines with \"{VertexesLinePrefix}\" and \"{RouteVertexesPrefix}\" prefixes");
        }

        return new Input
        {
            Edges = edges,
            Vertexes = vertexes,
            RouteVertexes = routeVertexes
        };
    }

    private static char[] ParseVertexesLines(string line, string prefixForDelete)
    {
        var vertexes = line
            .Replace(prefixForDelete, "")
            .Split(", ")
            .Select(char.Parse)
            .ToArray();

        return vertexes;
    }

    private static Edge ParseEdgeLine(string line)
    {
        var lineParts = line.Split(' ');
        
        var start = char.Parse(lineParts[0]);
        var end = char.Parse(lineParts[1]);
        var weight = int.Parse(lineParts[2]);

        if (weight < 0)
        {
            throw new Exception("Weight must be >= 0");
        }

        return new Edge
        {
            Start = start,
            End = end,
            Weight = weight
        };
    }
}