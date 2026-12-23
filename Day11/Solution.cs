#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.Day11;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 11: Corporate Policy ##",
        AdventOfCode = "https://adventofcode.com/2015/day/11",
        ExpectedPartOne = "hxbxxyzz",
        ExpectedPartTwo = "hxcaabcc"
    };

    private static char[] _newPassword = [];
    private static Result PartOne(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines) {
            char[] password = line.ToCharArray();

            while (!HasRepeatedPairs(password) || !HasIncreasingStraight(password))
                IncrementPassword(password);
            
            _newPassword = password;
        }
        
        return new string(_newPassword);
    }

    private static Result PartTwo(string input)
    {
        char[] password = _newPassword;
        IncrementPassword(password);
        
        while (!HasRepeatedPairs(password) || !HasIncreasingStraight(password))
            IncrementPassword(password);

        return new string(password);
    }

    private static void IncrementPassword(char[] password)
    {
        for (var i = password.Length - 1; i >= 0; i--) {
            if (password[i] < 'z') {
                password[i]++;
                if (password[i] is 'i' or 'o' or 'l')
                    password[i]++;
                return;
            }

            password[i] = 'a';
        }
    }
    
    private static bool HasRepeatedPairs(char[] password)
    {
        var previousPair = '\0';
        for (var i = 0; i < password.Length - 1; i++) {
            if (password[i] != password[i + 1]) 
                continue;
            
            if (previousPair != '\0') {
                if (previousPair != password[i])
                    return true;
            } else {
                i++;
                previousPair = password[i];
            }
        }
        
        return false;
    }
    
    private static bool HasIncreasingStraight(char[] password)
    {
        for (var i = 0; i < password.Length - 2; i++) {
            if (password[i] + 1 == password[i + 1] && password[i] + 2 == password[i + 2])
                return true;
        }
        
        return false;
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