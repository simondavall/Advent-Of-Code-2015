#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Aoc.Day08;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 8: Matchsticks ##",
        AdventOfCode = "https://adventofcode.com/2015/day/8",
        ExpectedPartOne = 1350,
        ExpectedPartTwo = 2085
    };

    private static Result PartOne(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var stringLiterals = 0;
        foreach (string line in lines)
            stringLiterals += line.Length;

        var memoryString = 0;
        foreach (string line in lines)
            memoryString += Decode(line[1..^1]).Length;
        
        return stringLiterals - memoryString;
    }

    private static Result PartTwo(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        var stringLiterals = 0;
        foreach (string line in lines)
            stringLiterals += line.Length;
        
        var escapedString = 0;
        foreach (string line in lines)
            escapedString += Encode(line).Length + 2;
        
        return escapedString - stringLiterals;
    }
    
    private static string Encode(string str)
    {
        var encodedString = new StringBuilder();
        foreach (char ch in str) {
            if (ch is '"' or '\\') {
                encodedString.Append('\\');
            }

            encodedString.Append(ch);
        }
        return encodedString.ToString();
    }
    
    private static string Decode(string str)
    {
        var decodedString = new StringBuilder(); 
        for (var i = 0; i < str.Length; i++) {
            if (str[i] == '\\') {
                if (i >= str.Length - 1) continue;
                switch (str[i + 1])
                {
                    case 'x':
                        Debug.Assert(str.Length >= i + 4);
                        string hex = str[(i + 2)..(i + 4)];
                        int intValue = Convert.ToInt32(hex, 16);
                        decodedString.Append(Convert.ToChar(intValue));
                        i += 3;
                        break;
                    
                    case '\\':
                        decodedString.Append('\\');
                        i++;
                        break;
                }
            } else {
                decodedString.Append(str[i]);
            }
        }

        return decodedString.ToString();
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