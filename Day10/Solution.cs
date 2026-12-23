#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Text;

namespace Aoc.Day10;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 10: Elves Look, Elves Say ##",
        AdventOfCode = "https://adventofcode.com/2015/day/10",
        ExpectedPartOne = 360154,
        ExpectedPartTwo = 5103798
    };

    private static Result PartOne(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var result = "No result";
        foreach (string line in lines)
            result = PlayConwaysGame(line, 40);
        
        return result.Length;
    }

    private static Result PartTwo(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var result = "No result";
        foreach (string line in lines)
            result = PlayConwaysGame(line, 50);
        
        return result.Length;
    }

    private static string PlayConwaysGame(string gameString, int iterations)
    {
        while (iterations-- > 0) {
            var idx = 0;
            var newSequence = new StringBuilder(gameString.Length * 2);
            while (idx < gameString.Length) {
                var count = 1;
                while (idx < gameString.Length - 1 && gameString[idx + 1] == gameString[idx]) {
                    count++;
                    idx++;
                }

                newSequence.Append(count);
                newSequence.Append(gameString[idx++]);
            }
            gameString = newSequence.ToString();
        }

        return gameString;
    }
    
    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }
}