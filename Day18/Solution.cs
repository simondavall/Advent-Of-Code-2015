#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using AocHelper;

namespace Aoc.Day18;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 18: Like a GIF For Your Yard ##",
        AdventOfCode = "https://adventofcode.com/2015/day/18",
        ExpectedPartOne = 821,
        ExpectedPartTwo = 886
    };

    private static readonly (int dr, int dc)[] Directions = [(-1, 0), (-1, 1), (0, 1), (1, 1), (1, 0), (1, -1), (0, -1), (-1, -1)];

    private static Result PartOne(string input)
    {
        char[][] grid = Grids.CreateGrid(input);
        int target = grid.Length < 10 ? 4 : 100;
        char[][] gridCopy = grid.Copy2dArray();
        
        var steps = 0;
        while (steps++ < target) {
            AnimateLights(grid, gridCopy);
            gridCopy.Copy2dArray(grid);
        }

        var lightsSwitchedOn = 0;
        foreach (char[] row in grid)
            for (var c = 0; c < grid[0].Length; c++)
                if (row[c] == '#')
                    lightsSwitchedOn++;
        
        return lightsSwitchedOn;
    }

    private static Result PartTwo(string input)
    {
        char[][] grid = Grids.CreateGrid(input);
        ResetCorners(grid);
        int target = grid.Length < 10 ? 5 : 100;
        char[][] gridCopy = grid.Copy2dArray();
        
        var steps = 0;
        while (steps++ < target) {
            AnimateLights(grid, gridCopy);
            ResetCorners(gridCopy);
            gridCopy.Copy2dArray(grid);
        }

        var lightsSwitchedOn = 0;
        foreach (char[] row in grid)
            for (var c = 0; c < grid[0].Length; c++)
                if (row[c] == '#')
                    lightsSwitchedOn++;
        
        return lightsSwitchedOn;
    }

    private static void AnimateLights(char[][] grid, char[][] gridCopy)
    {
        for (var r = 0; r < grid.Length; r++) {
            for (var c = 0; c < grid[0].Length; c++) {
                bool currentLight = grid[r][c] == '#';
                var neighbourCount = 0;
                foreach ((int dr, int dc) in Directions) {
                    (int nr, int nc) = (r + dr, c + dc);
                    if (IsInBounds(nr, nc, grid) && grid[nr][nc] == '#')
                        neighbourCount++;
                    if (neighbourCount > 3)
                        break;
                }

                gridCopy[r][c] = currentLight switch {
                    true when neighbourCount is 2 or 3 => '#',
                    false when neighbourCount == 3 => '#',
                    _ => gridCopy[r][c] = '.'
                };
            }
        }
    }
    
    private static void ResetCorners(char[][] grid)
    {
        int length = grid.Length;
        int width = grid.Length;
        grid[0][0] = '#';
        grid[0][width - 1] = '#';
        grid[length - 1][0] = '#';
        grid[length - 1][width - 1] = '#';
    }
    private static bool IsInBounds(int r, int c, char[][] grid) => r >= 0 && r < grid.Length && c >= 0 && c < grid.Length;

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