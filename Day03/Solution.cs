#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.Day01;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 3: Perfectly Spherical Houses in a Vacuum ##",
        AdventOfCode = "https://adventofcode.com/2015/day/3",
        ExpectedPartOne = 2572,
        ExpectedPartTwo = 2631
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static readonly Dictionary<char, (int, int)> Directions = new() {
        { '^', (0, -1) },
        { 'v', (0, 1) },
        { '<', (-1, 0) },
        { '>', (1, 0) },
    };

    private static Result PartOne(string input)
    {
        (int x, int y) santa = (0, 0);
        var visited = new HashSet<(int, int)> { santa };

        foreach (var ch in input) {
            var (dx, dy) = Directions[ch];
            santa.x += dx;
            santa.y += dy;
            visited.Add(santa);
        }

        return visited.Count;
    }

    private static Result PartTwo(string input)
    {
        (int x, int y) santa = (0, 0);
        (int x, int y) roboSanta = (0, 0);
        var visited = new HashSet<(int, int)> { santa };

        for (var idx = 0; idx < input.Length; idx++) {
            var ch = input[idx];
            var (dx, dy) = Directions[ch];
            if (idx % 2 == 1) {
                santa.x += dx;
                santa.y += dy;
                visited.Add(santa);
            }
            else {
                roboSanta.x += dx;
                roboSanta.y += dy;
                visited.Add(roboSanta);
            }
        }

        return visited.Count;
    }
}