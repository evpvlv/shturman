using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Shturman.Algorithms.GetShortestPathAlgs;
using Shturman.ValueObjects;
using Xunit;

namespace Shturman.Tests.Algorithms;

[TestSubject(typeof(Dijkstra))]
public class DijkstraTest
{
    [Fact]
    public void GetShortestPath_ReturnsCorrectDistance()
    {
        // Arrange
        var edges = new Dictionary<char, List<Edge>>
        {
            ['A'] = [new Edge('A', 'B', 2), new Edge('A', 'C', 4)],
            ['B'] = [new Edge('B', 'D', 3)],
            ['C'] = [new Edge('C', 'D', 6), new Edge('C', 'E', 5)],
            ['D'] = [new Edge('D', 'E', 1)],
            ['E'] = []
        };
        var dijkstra = new Dijkstra();

        // Act
        var distance = dijkstra.GetShortestPath(edges, 'A', 'E');

        // Assert
        Assert.Equal(6, distance); // A->B->D->E = 2+3+1 = 6
    }
    
    [Fact]
    public void GetShortestPath_Throws_WhenNoPathExists()
    {
        // Arrange
        var edges = new Dictionary<char, List<Edge>>
        {
            ['A'] = [new Edge('A', 'B', 1)],
            ['B'] = [],
            ['C'] = [] // 'C' недостижима
        };
        var dijkstra = new Dijkstra();

        // Act & Assert
        var ex = Assert.Throws<Exception>(() => dijkstra.GetShortestPath(edges, 'A', 'C'));
        Assert.Contains("Not found path", ex.Message);
    }
    
    [Fact]
    public void GetShortestPath_SameStartAndEnd_ReturnsZero()
    {
        // Arrange
        var edges = new Dictionary<char, List<Edge>>
        {
            ['A'] = [new Edge('A', 'B', 1)]
        };
        var dijkstra = new Dijkstra();

        // Act
        var distance = dijkstra.GetShortestPath(edges, 'A', 'A');

        // Assert
        Assert.Equal(0, distance);
    }

    [Fact]
    public void GetShortestPath_SingleEdgeGraph()
    {
        // Arrange
        var edges = new Dictionary<char, List<Edge>>
        {
            ['A'] = [new Edge('A', 'B', 7)],
            ['B'] = []
        };
        var dijkstra = new Dijkstra();

        // Act
        var distance = dijkstra.GetShortestPath(edges, 'A', 'B');

        // Assert
        Assert.Equal(7, distance);
    }
}