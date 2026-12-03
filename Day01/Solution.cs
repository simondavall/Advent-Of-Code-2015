#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.Day01;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 1: Not Quite Lisp ##",
        AdventOfCode = "https://adventofcode.com/2015/day/1",
        ExpectedPartOne = 74,
        ExpectedPartTwo = 1795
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
        long floor = 0;

        foreach (var c in input)
            floor += c == '(' ? 1 : -1;

        return floor;
    }

    private static Result PartTwo(string input)
    {
        long floor = 0;
        int i;

        for (i = 0; i < input.Length; i++) {
            var ch = input[i];
            floor += ch == '(' ? 1 : -1;
            if (floor < 0)
                break;
        }

        return i + 1;
    }
}