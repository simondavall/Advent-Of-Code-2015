#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.Day05;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 5: Doesn't He Have Intern-Elves For This? ##",
        AdventOfCode = "https://adventofcode.com/2015/day/5",
        ExpectedPartOne = 238,
        ExpectedPartTwo = 69
    };

    private static Result PartOne(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var tally = 0;
        foreach (string line in lines) {
            if (HasInvalidChars(line))
                continue;

            if (HasConsecutiveLetters(line) && HasThreeVowels(line))
                tally++;
        }

        return tally;
    }

    private static Result PartTwo(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var tally = 0;
        foreach (string line in lines) {
            if (HasRepeatedPairs(line) && HasLetterThatRepeatsWithOneBetween(line))
                tally++;
        }

        return tally;
    }

    private static bool HasInvalidChars(string line)
    {
        foreach (string badChars in new[] { "ab", "cd", "pq", "xy" })
            if (line.IndexOf(badChars, StringComparison.Ordinal) > -1)
                return true;

        return false;
    }

    private static bool HasConsecutiveLetters(string line)
    {
        for (var i = 0; i < line.Length - 1; i++)
            if (line[i] == line[i + 1])
                return true;
        
        return false;
    }
    
    private static bool HasLetterThatRepeatsWithOneBetween(string line)
    {
        for (var i = 0; i < line.Length - 2; i++)
            if (line[i] == line[i + 2])
                return true;
        
        return false;
    }
    
    private static bool HasRepeatedPairs(string line)
    {
        for (var i = 0; i < line.Length - 3; i++)
            for (int j = i + 2; j < line.Length - 1; j++)
                if (line[i] == line[j] && line[i + 1] == line[j + 1])
                    return true;
        return false;
    }

    private static bool HasThreeVowels(string line)
    {
        var vowels = "aeiou".ToHashSet();
        var count = 0;
        foreach (char ch in line)
            if (vowels.Contains(ch) && ++count >= 3)
                return true;
        
        return false;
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