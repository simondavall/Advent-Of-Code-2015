#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using AocHelper;

namespace Aoc.Day01;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 2: I Was Told There Would Be No Math ##",
        AdventOfCode = "https://adventofcode.com/2015/day/2",
        ExpectedPartOne = 1606483,
        ExpectedPartTwo = 3842356
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static Result PartOne(string input)
    {
        long tally = 0;
        var lines = input.Split('\n',  StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var dimension = line.Split('x').ToIntArray();
            var surface = new int[3];
            for (var i = 0; i < dimension.Length; i++)
                surface[i] = dimension[i] * dimension[(i + 1) % 3];

            var subTally = 2 * surface.Sum() + surface.Min();
            tally += subTally;
        }

        return tally;
    }

    private static Result PartTwo(string input)
    {
        long tally = 0;
        var lines = input.Split('\n',  StringSplitOptions.RemoveEmptyEntries);
        foreach (string line in lines)
        {
            var dimension = line.Split('x').ToIntArray().ToList();
            dimension.Sort();
            
            var surface = 2 * dimension[0] + 2 *  dimension[1];
            var volume = dimension[0] * dimension[1] * dimension[2];
           
            var subTally = surface + volume;
            tally += subTally;
        }
        return tally;
    }
}