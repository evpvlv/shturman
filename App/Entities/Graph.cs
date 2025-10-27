using Shturman.Algorithms.GetShortestPathAlgs;
using Shturman.Algorithms.OptimizeRouteAlgs;
using Shturman.Extensions;
using Shturman.ValueObjects;

namespace Shturman.Entities;

public class Graph
{
    private readonly IGetShortestPathAlgorithm _getShortestPathAlgorithm;
    private readonly IOptimizeRouteAlgorithm _optimizeRouteAlgorithm;
    
    private readonly Dictionary<char, List<Edge>> _edges;

    public Graph(char[] vertexes, IEnumerable<Edge> edges, IGetShortestPathAlgorithm getShortestPathAlgorithm, IOptimizeRouteAlgorithm optimizeRouteAlgorithm)
    {
        _getShortestPathAlgorithm = getShortestPathAlgorithm;
        _optimizeRouteAlgorithm = optimizeRouteAlgorithm;
        
        _edges = vertexes.ToDictionary(k => k, _ => new List<Edge>());
        
        foreach (var edge in edges)
        {
            try
            {
                _edges[edge.Start].Add(edge);
            }
            catch (Exception e)
            {
                Console.WriteLine("Edge \"{0}\" importing error: {1}", edge, e.Message);
            }
        }
    }

    /// <summary>
    /// Получить маршрут с возвращением в начальную точку
    /// </summary>
    public Route GetRouteWithReturning(char[] route)
    {
        if (!route.Any())
        {
            return Route.Empty;
        }

        var routeWithReturning = route[0] == route[^1] 
            ? route.CloneAndCast()
            : route.Append(route[0]).ToArray();

        var totalDistance = 0;
        for (var i = 0; i < routeWithReturning.Length - 1; i++)
        {
            var distance = _getShortestPathAlgorithm.GetShortestPath(_edges, routeWithReturning[i], routeWithReturning[i + 1]);
            totalDistance += distance;
        }
        
        return new Route
        {
            Vertexes = routeWithReturning,
            TotalDistance = totalDistance
        };
    }
    
    /// <summary>
    /// Оптимизировать маршрут
    /// </summary>
    public Route OptimizeRoute(Route route)
    {
        var optimizedRoute = _optimizeRouteAlgorithm.OptimizeRoute(route, _edges);
        return optimizedRoute;
    }
}