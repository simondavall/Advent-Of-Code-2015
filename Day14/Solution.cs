#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Text.RegularExpressions;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day14;

internal abstract partial class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 14: Reindeer Olympics ##",
        AdventOfCode = "https://adventofcode.com/2015/day/14",
        ExpectedPartOne = 2660,
        ExpectedPartTwo = 1256
    };

    private enum ReindeerState { Moving, Resting }

    private record Reindeer(string name, int speed, int speedTime, int restTime)
    {
        public ReindeerState state { get; set; } = ReindeerState.Moving;
        public int timeInState { get; set; }
        public int distance { get; set; }
        public int points { get; set; }
    }
    
    private static Result PartOne(string input)
    {
        var reindeer = ParseInput(input);
        
        var timer = 1;
        while (timer <= 2503) {
            foreach (Reindeer r in reindeer)
                MoveReindeer(r);
            
            timer++;
        }

        var largestDistance = 0;
        foreach (Reindeer r in reindeer) {
            largestDistance = Math.Max(largestDistance, r.distance);
        }
        
        return largestDistance;
    }
    
    private static Result PartTwo(string input)
    {
        List<Reindeer> reindeer = ParseInput(input);
        
        var timer = 1;
        while (timer <= 2503) {
            var currentLeadDistance = 0;
            foreach (Reindeer r in reindeer) {
                MoveReindeer(r);
                currentLeadDistance = Math.Max(currentLeadDistance, r.distance);
            }

            foreach (Reindeer r in reindeer)
                if (r.distance == currentLeadDistance)
                    r.points++;
            
            timer++;
        }

        var winningPoints = 0;
        foreach (Reindeer r in reindeer) {
            winningPoints = Math.Max(winningPoints, r.points);
        }
        
        return winningPoints;
    }

    private static void MoveReindeer(Reindeer r)
    {
        if (r.state == ReindeerState.Moving)
            if (r.timeInState == r.speedTime) {
                r.state = ReindeerState.Resting;
                r.timeInState = 1;
            } else {
                r.distance += r.speed;
                r.timeInState++;
            }
        else
            if (r.timeInState == r.restTime) {
                r.state = ReindeerState.Moving;
                r.distance += r.speed;
                r.timeInState = 1;
            } else {
                r.timeInState++;
            }
    }
    
    private const string RegexPattern = @"(?<name>\w+)\scan\sfly\s(?<speed>\d+)\skm\/s\sfor\s(?<speed_time>\d+)\sseconds,\sbut\sthen\smust\srest\sfor\s(?<rest_time>\d+)\sseconds.";
    
    [GeneratedRegex(RegexPattern)]
    private static partial Regex AocRegex { get; }
    
    private static List<Reindeer> ParseInput(string input)
    {
        MatchCollection matches = AocRegex.Matches(input);

        List<Reindeer> reindeers = [];
        foreach (Match match in matches) {
            string name  = match.Groups["name"].Value;
            int speed  = match.Groups["speed"].Value.ToInt();
            int speedTime  = match.Groups["speed_time"].Value.ToInt();
            int restTime  = match.Groups["rest_time"].Value.ToInt();
            reindeers.Add(new Reindeer(name, speed, speedTime, restTime));
        }

        return reindeers;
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