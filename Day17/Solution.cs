#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using AocHelper;

namespace Aoc.Day17;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 17: No Such Thing as Too Much ##",
        AdventOfCode = "https://adventofcode.com/2015/day/17",
        ExpectedPartOne = 1304,
        ExpectedPartTwo = 18
    };

    private static int _combinationsFound;
    private static int[] _containers = [];
    private static int _target;
    
    private static Result PartOne(string input)
    {
        _combinationsFound = 0;
        _containers = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();
        Array.Sort(_containers, new DescendingInts());

        _target = _containers.Length < 10 ? 25 : 150; // differentiate between sample and real input
        GetCombinations(0, 0);
        
        return _combinationsFound;
    }
    
    private static int _minimumContainersUsed = int.MaxValue;
    
    private static Result PartTwo(string input)
    {
        _combinationsFound = 0;
        _minimumContainersUsed = int.MaxValue;

        GetMinimumContainerCombinations(0, 0, 0);
        
        return _combinationsFound;
    }
    
    private static void GetMinimumContainerCombinations(int tally, int containersUsed, int depth)
    {
        if (tally == _target) {
            if (containersUsed < _minimumContainersUsed) {
                _minimumContainersUsed = containersUsed;
                _combinationsFound = 1;
            } else if (containersUsed == _minimumContainersUsed)
                _combinationsFound++;
            return;
        }
        
        if (tally > _target || depth > _containers.Length - 1)
            return;

        int nextContainer = _containers[depth];
        int newTally = tally + nextContainer;
        int newContainersUsed = containersUsed + 1;
        
        GetMinimumContainerCombinations(tally, containersUsed, depth + 1);
        GetMinimumContainerCombinations(newTally, newContainersUsed, depth + 1);
    }
    
    private static void GetCombinations(int tally, int depth)
    {
        if (tally == _target) {
            _combinationsFound++;
            return;
        }

        if (tally > _target || depth > _containers.Length - 1)
            return;

        int nextContainer = _containers[depth];
        int newTally = tally + nextContainer;
        
        GetCombinations(tally, depth + 1);
        GetCombinations(newTally, depth + 1);
    }
    
    private class DescendingInts : IComparer<int>
    {
        public int Compare(int x, int y) => y.CompareTo(x);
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