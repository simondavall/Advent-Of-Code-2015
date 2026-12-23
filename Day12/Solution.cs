#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.Day12;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 12: JSAbacusFramework.io ##",
        AdventOfCode = "https://adventofcode.com/2015/day/12",
        ExpectedPartOne = 191164,
        ExpectedPartTwo = 87842
    };

    private static Result PartOne(string input)
    {
        long tally = 0;

        var length = input.Length;
        var current = 0;
        var multiplier = 1;

        for (int i = length - 1; i >= 0; i--) {
            if (input[i] >= 48 && input[i] <= 57) {
                current += (input[i] - 48) * multiplier;
                multiplier *= 10;
            } else {
                if (input[i] == '-') {
                    current *= -1;
                }

                tally += current;
                current = 0;
                multiplier = 1;
            }
        }

        return tally;
    }
    
    private static Result PartTwo(string input)
    {
        (int total, int _) = FindTotal(0, input, false, 0);

        return total;
    }

    private static (int total, int idx) FindTotal(int idx, ReadOnlySpan<char> input, bool isObject, int depth)
    {
        var current = 0;
        var currentTotal = 0;
        var negated = false;
        var isRedObject = false;

        while (idx < input.Length) {
            char ch = input[idx];
            switch (ch)
            {
                case '}' or ']':
                {
                    if (current != 0) {
                        if (negated)
                            current *= -1;
                        currentTotal += current;
                    }
                    return (isRedObject ? 0 : currentTotal, idx);
                }
                case '{':
                {
                    (int total, idx) = FindTotal(idx + 1, input, true, depth + 1);
                    currentTotal += total;
                    break;
                }
                case '[':
                {
                    (int total, idx) = FindTotal(idx + 1, input, false, depth + 1);
                    currentTotal += total;
                    break;
                }
                default: {
                    if (isObject && ch == 'r' && idx < input.Length - 2 && input[idx + 1] == 'e' && input[idx + 2] == 'd') {
                        isRedObject = true;
                    } else {
                        if (ch >= 48 && ch <= 57) {
                            current *= 10;
                            current += ch - 48;
                        } else if (ch == '-') {
                            negated = true;
                        } else {
                            if (negated)
                                current *= -1;
                            currentTotal += current;
                            current = 0;
                            negated = false;
                        }
                    }
                    break;
                }
            }

            idx++;
        }

        return (currentTotal, -1);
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