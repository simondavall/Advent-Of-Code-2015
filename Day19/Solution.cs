#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Text;
using AocHelper;

namespace Aoc.Day19;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 19: Medicine for Rudolph ##",
        AdventOfCode = "https://adventofcode.com/2015/day/19",
        ExpectedPartOne = 535,
        ExpectedPartTwo = 212
    };

    private static string _medicine = null!;
    private static readonly List<(string, string)> Replacements = [];

    private static Result PartOne(string input)
    {
        string[] lines = input.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
        Diagnostics.Assert(lines.Length == 2, $"Expected lines.Length == 2, found:{lines.Length}");
        _medicine = lines[1];

        foreach (string replacement in lines[0].Split('\n', StringSplitOptions.RemoveEmptyEntries)) {
            (string from, string to) = replacement.Split(" => ").ToTuplePair();
            Replacements.Add((from, to));
        }

        HashSet<string> newMolecules = [];
        foreach ((string from, string to) in Replacements) {
            var startIndex = 0;
            while (startIndex < _medicine.Length - 1 && _medicine.IndexOf(from, startIndex, StringComparison.Ordinal) > -1) {
                int foundAtIndex = _medicine.IndexOf(from, startIndex, StringComparison.Ordinal);
                var newMolecule = new StringBuilder(_medicine[..foundAtIndex]);
                newMolecule.Append(to);
                if (foundAtIndex + from.Length < _medicine.Length)
                    newMolecule.Append(_medicine[(foundAtIndex + from.Length)..]);
                newMolecules.Add(newMolecule.ToString());
                startIndex = foundAtIndex + 1;
            }
        }

        return newMolecules.Count;
    }

    private static Result PartTwo(string input)
    {
        var q = new PriorityQueue<(string, int), int>();
        q.Enqueue((_medicine, 0), _medicine.Length);

        while (q.Count > 0) {
            (string medicine, int depth) = q.Dequeue();
            
            if (medicine == "e")
                return depth;

            foreach ((string from, string to) in Replacements) {
                var startIndex = 0;
                while (startIndex < medicine.Length && medicine.IndexOf(to, startIndex, StringComparison.Ordinal) > -1) {
                    int foundAtIndex = medicine.IndexOf(to, startIndex, StringComparison.Ordinal);
                    var newMolecule = new StringBuilder(medicine[..foundAtIndex]);
                    newMolecule.Append(from);
                    if (foundAtIndex + to.Length < medicine.Length)
                        newMolecule.Append(medicine[(foundAtIndex + to.Length)..]);
                    if (from != "e" || newMolecule.Length == 1)
                        q.Enqueue((newMolecule.ToString(), depth + 1), newMolecule.Length);
                    
                    startIndex = foundAtIndex + 1;
                }
            }
        }
        
        return "No result found";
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