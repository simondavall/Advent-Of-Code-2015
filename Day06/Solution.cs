#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using System.Text.RegularExpressions;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day06;

internal abstract partial class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 6: Probably a Fire Hazard ##",
        AdventOfCode = "https://adventofcode.com/2015/day/6",
        ExpectedPartOne = 569999,
        ExpectedPartTwo = 17836115
    };
    
    private record Instruction(Command command, (int y, int x) from, (int x, int y) to);
    private static List<Instruction> _instructions = [];
    private const int LightsDimension = 1000;
    
    private enum Command
    {
        TurnOn,
        TurnOff,
        Toggle
    }
    
    private static Result PartOne(string input)
    {
        _instructions = ParseInput(input);
        bool[][] lights = CreateLights<bool>(LightsDimension);
        
        foreach ((Command command, (int x, int y) from, (int x, int y) to) in _instructions)
            for (int y = from.y; y <= to.y; y++)
                for (int x = from.x; x <= to.x; x++) {
                    lights[y][x] = command switch {
                        Command.TurnOn => true,
                        Command.TurnOff => false,
                        Command.Toggle => !lights[y][x],
                        _ => throw new UnreachableException($"Unknown instruction:[{command}]")
                    };
                }
        
        var tally = 0;
        for (var y = 0; y < LightsDimension; y++)
            for (var x = 0; x < LightsDimension; x++)
                tally += lights[y][x] ? 1 : 0;
        
        return tally;
    }

    private static Result PartTwo(string input)
    {
        int[][] lights = CreateLights<int>(LightsDimension);
        
        foreach ((Command command, (int x, int y) from, (int x, int y) to) in _instructions) {
            for (int y = from.y; y <= to.y; y++) {
                for (int x = from.x; x <= to.x; x++) {
                    lights[y][x] = command switch {
                        Command.TurnOn => lights[y][x] + 1,
                        Command.TurnOff => lights[y][x] > 0 ? lights[y][x] - 1 : lights[y][x],
                        Command.Toggle => lights[y][x] + 2,
                        _ => throw new UnreachableException($"Unknown instruction:[{command}]")
                    };
                }
            }
        }
        
        var tally = 0;
        for (var y = 0; y < LightsDimension; y++)
            for (var x = 0; x < LightsDimension; x++)
                tally += lights[y][x];
        
        return tally;
    }
    
    private static T[][] CreateLights<T>(int dimension)
    {
        var lights = new T[dimension][];
        for (var i = 0; i < dimension; i++)
            lights[i] = new T[dimension];

        return lights;
    }

    private const string RegexPattern = @"(?<instruction>\w+\s\w+|\w+)\s(?<x1>\d+),(?<y1>\d+)\sthrough\s(?<x2>\d+),(?<y2>\d+)";
    
    [GeneratedRegex(RegexPattern)]
    private static partial Regex AocRegex { get; }
    
    private static List<Instruction> ParseInput(string input)
    {
        List<Instruction> instructions = [];
        MatchCollection matches = AocRegex.Matches(input);

        foreach (Match match in matches) {
            Command command = match.Groups["instruction"].Value switch {
                "turn on" => Command.TurnOn,
                "turn off" => Command.TurnOff,
                "toggle" => Command.Toggle,
                _ => throw new UnreachableException($"Unknown instruction:[{match.Groups["instruction"].Value}]")
            };
            (int x1, int y1) = (match.Groups["x1"].Value.ToInt(), match.Groups["y1"].Value.ToInt());
            (int x2, int y2) = (match.Groups["x2"].Value.ToInt(), match.Groups["y2"].Value.ToInt());
            instructions.Add(new(command, (x1, y1), (x2, y2)));
        }

        return instructions;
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