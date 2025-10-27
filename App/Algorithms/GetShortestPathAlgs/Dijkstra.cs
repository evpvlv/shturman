using Shturman.ValueObjects;

namespace Shturman.Algorithms.GetShortestPathAlgs;

public class Dijkstra : IGetShortestPathAlgorithm
{
    public int GetShortestPath(Dictionary<char, List<Edge>> edges, char start, char end)
    {
        // Инициализация
        var minDistances = new Dictionary<char, int>();
        var priorityQueue = new PriorityQueue<char, int>();

        // Устанавливаем всем вершинам "бесконечное" расстояние
        foreach (var vertex in edges.Keys)
        {
            minDistances[vertex] = int.MaxValue;
        }
        
        // Начальная вершина - дистанция 0
        minDistances[start] = 0;
        priorityQueue.Enqueue(start, 0);
        
        // Основной цикл
        while (priorityQueue.Count > 0)
        {
            priorityQueue.TryDequeue(out var current, out var currentDistance);
            
            // Если уже нашли лучший путь - пропускаем
            if (currentDistance > minDistances[current])
            {
                continue;
            }
            
            // Если достигли целевой вершины - возвращаем результат
            if (current == end)
            {
                return currentDistance;
            }
            
            // Если у вершины нет подходящих рёбер - пропускаем
            if (!edges.TryGetValue(current, out var neighborEdges))
            {
                continue;
            }

            foreach (var edge in neighborEdges)
            {
                var newDistance = currentDistance + edge.Weight;

                if (newDistance < minDistances[edge.End])
                {
                    minDistances[edge.End] = newDistance;
                    priorityQueue.Enqueue(edge.End, newDistance);
                }
            }
        }
        
        // Если путь не найден
        throw new Exception($"Not found path from {start} to {end}");
    }
}