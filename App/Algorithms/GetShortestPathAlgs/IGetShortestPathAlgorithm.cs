using Shturman.ValueObjects;

namespace Shturman.Algorithms.GetShortestPathAlgs;

public interface IGetShortestPathAlgorithm
{
    int GetShortestPath(Dictionary<char, List<Edge>> edges, char start, char end);
}