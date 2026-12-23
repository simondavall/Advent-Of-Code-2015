#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj


using System.Buffers;
using AocHelper;

namespace Aoc.Day09;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 9: All in a Single Night ##",
        AdventOfCode = "https://adventofcode.com/2015/day/9",
        ExpectedPartOne = 117,
        ExpectedPartTwo = 909
    };

    private static Dictionary<(string, string), int> _connections = [];
    private static HashSet<string> _locations = [];

    private static Result PartOne(string input)
    {
        _connections = [];
        _locations = [];
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines) {
            string[] values = line.Split(" = ");
            //Diagnostics.Assert(values.Length == 2, "values.Length == 2");
            string[] locations = values[0].Split(" to ");
            //Diagnostics.Assert(locations.Length == 2, "locations.Length == 2");
            _connections.Add((locations[0], locations[1]), values[1].ToInt());
            _connections.Add((locations[1], locations[0]), values[1].ToInt());
            _locations.Add(locations[0]);
            _locations.Add(locations[1]);
        }
        
        string[] cities = _locations.ToArray();

        int shortestPath = int.MaxValue;
        foreach (string city in cities) {
            string[] newCities = [.. cities.Where(x => x != city)];
            int pathLength = FindShortestPath(0, city, newCities);
            shortestPath = Math.Min(shortestPath, pathLength);
        }
        
        return shortestPath;
    }

    private static Result PartTwo(string input)
    {
        string[] cities = _locations.ToArray();

        var longestPath = 0;
        foreach (string city in cities) {
            string[] newCities = [.. cities.Where(x => x != city)];
            int pathLength = FindLongestPath(0, city, newCities);
            longestPath = Math.Max(longestPath, pathLength);
        }
        
        return longestPath;
    }
    
    private static int FindShortestPath(int pathLength, string currentLocation, string[] remainingLocations)
    {
        if (remainingLocations.Length == 0) {
            return pathLength;
        }

        int shortestPath = int.MaxValue;
        foreach (string location in remainingLocations) {
            string[] newLocations = [.. remainingLocations.Where(x => x != location)];
            int length = FindShortestPath(pathLength + _connections[(currentLocation, location)], location, newLocations);
            shortestPath = Math.Min(shortestPath, length);
        }

        return shortestPath;
    }
    
    private static int FindLongestPath(int pathLength, string currentLocation, string[] remainingLocations)
    {
        if (remainingLocations.Length == 0) {
            return pathLength;
        }

        var longestPath = 0;
        foreach (string location in remainingLocations) {
            string[] newLocations = [.. remainingLocations.Where(x => x != location)];
            int length = FindLongestPath(pathLength + _connections[(currentLocation, location)], location, newLocations);
            longestPath = Math.Max(longestPath, length);
        }

        return longestPath;
    }

    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Write("No input files specified in command line");
            return 1;
        }
        
        return Execute(args, AocArgs, PartOne, PartTwo);    
    }
}