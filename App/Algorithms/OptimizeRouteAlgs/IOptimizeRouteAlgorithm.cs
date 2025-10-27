using Shturman.ValueObjects;

namespace Shturman.Algorithms.OptimizeRouteAlgs;

public interface IOptimizeRouteAlgorithm
{
    Route OptimizeRoute(Route route, Dictionary<char, List<Edge>> edges);
}