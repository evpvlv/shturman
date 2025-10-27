using Shturman.Algorithms.GetShortestPathAlgs;
using Shturman.Extensions;
using Shturman.ValueObjects;

namespace Shturman.Algorithms.OptimizeRouteAlgs;

public class TwoOpt(IGetShortestPathAlgorithm getShortestPathAlgorithm) : IOptimizeRouteAlgorithm
{
    public Route OptimizeRoute(Route route, Dictionary<char, List<Edge>> edges)
    {
        var bestRoute = route.Vertexes.CloneAndCast();
        var bestDistance = route.TotalDistance;
        var improved = true;

        while (improved)
        {
            improved = false;

            for (var i = 1; i < bestRoute.Length - 2; i++)
            {
                for (var j = i + 1; j < bestRoute.Length - 1; j++)
                {
                    // Переворачиваем сегмент между i и j
                    var newRoute = bestRoute.CloneAndCast();
                    Array.Reverse(newRoute, i, j - i + 1);

                    var newDistance = CalculateRouteDistance(newRoute, edges);

                    if (newDistance < bestDistance)
                    {
                        bestRoute = newRoute;
                        bestDistance = newDistance;
                        improved = true;
                    }
                }
            }
        }

        return new Route
        {
            Vertexes = bestRoute,
            TotalDistance = bestDistance
        };
    }
    
    private int CalculateRouteDistance(char[] route, Dictionary<char, List<Edge>> edges)
    {
        var total = 0;
        for (var i = 0; i < route.Length - 1; i++)
        {
            var dist = getShortestPathAlgorithm.GetShortestPath(edges, route[i], route[i + 1]);
            total += dist;
        }
        return total;
    }
}