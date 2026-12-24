#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using AocHelper;

namespace Aoc.Day13;

internal abstract partial class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 13: Knights of the Dinner Table ##",
        AdventOfCode = "https://adventofcode.com/2015/day/13",
        ExpectedPartOne = 0,
        ExpectedPartTwo = 0
    };

    private static Dictionary<(char, char), int> _happiness = [];
    private static HashSet<char> _names = [];
    
    private static Result PartOne(string input)
    {
        ParseInput(input);

        _happiestArrangement = 0;
        foreach (char name in _names) {
            char[] newRemaining = _names.Where(x => x != name).ToArray();
            FindHappiestArrangement(0, name, newRemaining, name);
        }
        
        return _happiestArrangement;
    }

    private static Result PartTwo(string input)
    {
        foreach (char name in _names) {
            _happiness.Add(('s', name), 0);
            _happiness.Add((name, 's'), 0);
        }

        _names.Add('s');
        
        _happiestArrangement = 0;
        foreach (char name in _names) {
            char[] newRemaining = _names.Where(x => x != name).ToArray();
            FindHappiestArrangement(0, name, newRemaining, name);
        }
        
        return _happiestArrangement;
    }

    private static int _happiestArrangement;
    
    private static void FindHappiestArrangement(int current, char name, char[] remainingPeople, char firstSeated)
    {
        if (remainingPeople.Length == 0) {
            int happiness1 = _happiness[(name, firstSeated)];
            int happiness2 = _happiness[(firstSeated, name)];
            _happiestArrangement = Math.Max(_happiestArrangement, current + happiness1 + happiness2);
        }
        
        foreach (char neighbour in remainingPeople.AsSpan()) {
            char[] newRemaining = remainingPeople.Where(x => x != neighbour).ToArray();
            int happiness1 = _happiness[(name, neighbour)];
            int happiness2 = _happiness[(neighbour, name)];
            
            FindHappiestArrangement(current + happiness1 + happiness2, neighbour, newRemaining, firstSeated);
        }
    }
    
    private const string RegexPattern = @"(?<name1>\w+)\swould\s(?<sign>\w+)\s(?<value>\d+)\shappiness\sunits\sby\ssitting\snext\sto\s(?<name2>\w+).";
    
    [GeneratedRegex(RegexPattern)]
    private static partial Regex AocRegex { get; }
    
    private static void ParseInput(string input)
    {
        _happiness = [];
        _names = [];
        MatchCollection matches = AocRegex.Matches(input);

        foreach (Match match in matches) {
            (string name1, string name2)  = (match.Groups["name1"].Value, match.Groups["name2"].Value);
            bool sign = match.Groups["sign"].Value == "gain";
            int value = match.Groups["value"].Value.ToInt();
            value *= sign ? 1 : -1;
            _happiness.Add((name1[0], name2[0]), value);
            _names.Add(name1[0]);
            _names.Add(name2[0]);
        }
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