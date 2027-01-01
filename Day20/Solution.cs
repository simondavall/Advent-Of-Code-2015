#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using AocHelper;

namespace Aoc.Day20;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 20: Infinite Elves and Infinite Houses ##",
        AdventOfCode = "https://adventofcode.com/2015/day/20",
        ExpectedPartOne = 786240,
        ExpectedPartTwo = 831600
    };
    
    private static Result PartOne(string input)
    {
        int target = input.ToInt() / 10;
        var house = 1;

        while (true) {
            var presentCount = 0;
            int max = house;
            // It is predicted the largest present count will be a multiple of all the small numbers
            // (i.e. 2 X 3 x 4 X 5 x 6) or 720.
            if (target > 3000) // only apply for the real input, not the sample
                while (house % 720 != 0)
                    house++;
            
            for (var i = 1; i <= max; i++) {
                if (house % i == 0) {
                    presentCount += i;
                    if (i != house / i)
                        presentCount += house / i;
                    max = house / i - 1;
                }
                if (presentCount >= target) {
                    _partOneAnswer = house;
                    return house;
                }
            }
            house++;
        }
    }

    private static int _partOneAnswer;
    
    private static Result PartTwo(string input)
    {
        // The number for part two will be larger than for part one, sop we can start our search from the
        // Part One answer.
        int target = input.ToInt();
        int house = _partOneAnswer;
        
        while (true) {

            var presentCount = 0;
            
            if (target > 3000) // only apply for the real input, not the sample
                while (house % 720 != 0)
                    house++;

            int max = house;
            var min =  (int)Math.Ceiling((double)house / 50);
            
            for (int i = min; i <= max; i++) {
                if (house % i == 0)
                    presentCount += i * 11;
                if (presentCount >= target)
                    return house;
            }

            house++;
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