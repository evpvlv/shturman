// See https://aka.ms/new-console-template for more information

using Shturman.Algorithms.GetShortestPathAlgs;
using Shturman.Algorithms.OptimizeRouteAlgs;
using Shturman.Entities;

const string inputPath = "./input.txt";

var input = InputFileReader.ReadEdges(inputPath);

var getShortestPathAlgorithm = new Dijkstra();
// var optimizeRouteAlgorithm = new TwoOpt(getShortestPathAlgorithm);
var optimizeRouteAlgorithm = new TwoRefs(getShortestPathAlgorithm);

var graph = new Graph(input.Vertexes, input.Edges, getShortestPathAlgorithm, optimizeRouteAlgorithm);

var timeStart = DateTime.UtcNow;

var baseRoute = graph.GetRouteWithReturning(input.RouteVertexes);
var optimizedRoute = graph.OptimizeRoute(baseRoute);

var timeEnd = DateTime.UtcNow;

Console.WriteLine("Начальный маршрут: {0}", string.Join(" -> ", baseRoute.Vertexes));
Console.WriteLine("Общая стоимость начального маршрута: {0}", baseRoute.TotalDistance);

Console.WriteLine("Оптимизированный маршрут: {0}", string.Join(" -> ", optimizedRoute.Vertexes));
Console.WriteLine("Общая стоимость оптимизированного маршрута: {0}", optimizedRoute.TotalDistance);

Console.WriteLine("Время выполнения: {0} сек", (timeEnd - timeStart).TotalSeconds);