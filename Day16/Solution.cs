#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using System.Text.RegularExpressions;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day16;

internal abstract partial class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 16: Aunt Sue ##",
        AdventOfCode = "https://adventofcode.com/2015/day/16",
        ExpectedPartOne = 373,
        ExpectedPartTwo = 260
    };

    private record struct Analysis(
        int children,
        int cats,
        int samoyeds,
        int pomeranians,
        int akitas,
        int vizslas,
        int goldfish,
        int trees,
        int cars,
        int perfumes);
    
    private static readonly Analysis TestResult = new(3, 7, 2, 3, 0, 0, 5, 3, 2, 1);
    
    private static Result PartOne(string input)
    {
        MatchCollection matches = AocRegex.Matches(input);
        next_match: foreach (Match match in matches) {
            int id = match.Groups["id"].Value.ToInt();
            
            string categories = match.Groups["categories"].Value;
            foreach (string data in categories.Split(", ")) {
                (string name, string strValue) = data.Split(": ").ToTuplePair();
                (name, int value) = (name.Trim(), strValue.ToInt());
                
                switch (name.Trim()) {
                    case "children":
                        if (TestResult.children != value)
                            continue next_match;
                        break;
                    case "cats":
                        if (TestResult.cats != value)
                            continue next_match;
                        break;
                    case "samoyeds":
                        if (TestResult.samoyeds != value)
                            continue next_match;
                        break;
                    case "pomeranians":
                        if (TestResult.pomeranians != value)
                            continue next_match;
                        break;
                    case "akitas":
                        if (TestResult.akitas != value)
                            continue next_match;
                        break;
                    case "vizslas":
                        if (TestResult.vizslas != value)
                            continue next_match;
                        break;
                    case "goldfish":
                        if (TestResult.goldfish != value)
                            continue next_match;
                        break;
                    case "trees":
                        if (TestResult.trees != value)
                            continue next_match;
                        break;
                    case "cars":
                        if (TestResult.cars != value)
                            continue next_match;
                        break;
                    case "perfumes":
                        if (TestResult.perfumes != value)
                            continue next_match;
                        break;
                    default:
                        throw new UnreachableException($"Unknown category:[{name}]");
                }
            }

            return id;
        }
        
        return "No result found";
    }

    // 212 too low
    private static Result PartTwo(string input)
    {
        MatchCollection matches = AocRegex.Matches(input);
        next_match: foreach (Match match in matches) {
            int id = match.Groups["id"].Value.ToInt();
            
            string categories = match.Groups["categories"].Value;
            foreach (string data in categories.Split(", ")) {
                (string name, string strValue) = data.Split(": ").ToTuplePair();
                
                (name, int value) = (name.Trim(), strValue.ToInt());
                
                switch (name.Trim()) {
                    case "children":
                        if (TestResult.children != value)
                            continue next_match;
                        break;
                    case "cats":
                        if (TestResult.cats > value)
                            continue next_match;
                        break;
                    case "samoyeds":
                        if (TestResult.samoyeds != value)
                            continue next_match;
                        break;
                    case "pomeranians":
                        if (TestResult.pomeranians < value)
                            continue next_match;
                        break;
                    case "akitas":
                        if (TestResult.akitas != value)
                            continue next_match;
                        break;
                    case "vizslas":
                        if (TestResult.vizslas != value)
                            continue next_match;
                        break;
                    case "goldfish":
                        if (TestResult.goldfish < value)
                            continue next_match;
                        break;
                    case "trees":
                        if (TestResult.trees > value)
                            continue next_match;
                        break;
                    case "cars":
                        if (TestResult.cars != value)
                            continue next_match;
                        break;
                    case "perfumes":
                        if (TestResult.perfumes != value)
                            continue next_match;
                        break;
                    default:
                        throw new UnreachableException($"Unknown category:[{name}]");
                }
            }

            return id;
        }
        
        return "No result found";
    }

    private const string RegexPattern = @"Sue\s(?<id>\d+):(?<categories>(?:\s(?<name>\w+):\s(?<value>\d+),?)+)";
    [GeneratedRegex(RegexPattern)] private static partial Regex AocRegex { get; }
    
    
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