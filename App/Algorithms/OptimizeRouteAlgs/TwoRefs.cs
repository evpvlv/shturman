using Shturman.Algorithms.GetShortestPathAlgs;
using Shturman.Extensions;
using Shturman.ValueObjects;

namespace Shturman.Algorithms.OptimizeRouteAlgs;

public class TwoRefs(IGetShortestPathAlgorithm getShortestPathAlgorithm) : IOptimizeRouteAlgorithm
{
    public Route OptimizeRoute(Route route, Dictionary<char, List<Edge>> edges)
    {
        var bestRoute = route.Vertexes.CloneAndCast();
        var bestDistance = route.TotalDistance;
        var improved = true;
        var routeLength = bestRoute.Length;

        while (improved)
        {
            improved = false;

            var left = 1;
            var right = routeLength - 2;

            while (left < right)
            {
                // Создаём потенциально новый маршрут, разворачивая участок
                var newRoute = bestRoute.CloneAndCast();
                Array.Reverse(newRoute, left, right - left + 1);

                var newDistance = CalculateRouteDistance(newRoute, edges);

                if (newDistance < bestDistance)
                {
                    bestRoute = newRoute;
                    bestDistance = newDistance;
                    improved = true;
                    
                    // После улучшения начинаем заново с более узкого диапазона
                    left = 1;
                    right = routeLength - 2;
                }
                else
                {
                    // Сдвигаем указатели к центру
                    left++;
                    right--;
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