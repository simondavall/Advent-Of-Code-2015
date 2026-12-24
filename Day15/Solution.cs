#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Text.RegularExpressions;
using AocHelper;

// ReSharper disable InconsistentNaming

namespace Aoc.Day15;

internal abstract partial class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 15: Science for Hungry People ##",
        AdventOfCode = "https://adventofcode.com/2015/day/15",
        ExpectedPartOne = 21367368,
        ExpectedPartTwo = 1766400
    };

    private record struct Ingredient(int capacity, int durability, int flavour, int texture, int calories);

    private static List<Ingredient> Ingredients = [];
    
    private static Result PartOne(string input)
    {
        Ingredients = ParseInput(input);

        const int calorieRestriction = -1;
        return FindPerfectMix(100, 0, calorieRestriction);
    }

    private static Result PartTwo(string input)
    {
        const int calorieRestriction = 500;
        return FindPerfectMix(100, 0, calorieRestriction);
    }

    private static int FindPerfectMix(int remaining, int depth, int calories, Ingredient? ingredient = null)
    {
        if (depth == Ingredients.Count - 1) {
            Ingredient lastIngredient = Ingredients[depth];
            Ingredient multipliedLastIngredient = MultiplyIngredient(lastIngredient, remaining);
            Ingredient totals = AddIngredients(ingredient!.Value, multipliedLastIngredient);

            if (calories > -1 && totals.calories != calories)
                return 0;

            if (totals.capacity <= 0 || totals.durability <= 0 || totals.flavour <= 0 || totals.texture <= 0)
                return 0;

            int total = totals.capacity * totals.durability * totals.flavour * totals.texture;
            
            return total;
        }

        var perfectMix = 0;
        var amount = 0;

        while (remaining >= 0) {
            Ingredient next = MultiplyIngredient(Ingredients[depth], amount);
            if (ingredient is not null)
                next = AddIngredients(next, ingredient.Value);
            int value = FindPerfectMix(remaining, depth + 1, calories, next);
            perfectMix = Math.Max(perfectMix, value);
            amount++;
            remaining--;
        }

        return perfectMix;
    }
    
    private static Ingredient MultiplyIngredient(Ingredient ing, int amount)
    {
        var multiplied = new Ingredient(
            ing.capacity * amount, 
            ing.durability * amount, 
            ing.flavour * amount, 
            ing.texture * amount,
            ing.calories * amount);

         return multiplied;
    }

    private static Ingredient AddIngredients(Ingredient a, Ingredient b)
    {
        return new Ingredient(
            a.capacity + b.capacity,
            a.durability + b.durability,
            a.flavour + b.flavour,
            a.texture + b.texture,
            a.calories + b.calories);
    }

    private const string RegexPattern =
        @"(?<name>\w+):\scapacity\s(?<capacity>-?\d+),\sdurability\s(?<durability>-?\d+),\sflavor\s(?<flavour>-?\d+),\stexture\s(?<texture>-?\d+),\scalories\s(?<calories>-?\d+)";

    [GeneratedRegex(RegexPattern)]
    private static partial Regex AocRegex { get; }

    private static List<Ingredient> ParseInput(string input)
    {
        MatchCollection matches = AocRegex.Matches(input);

        List<Ingredient> ingredients = [];
        foreach (Match match in matches) {
            int capacity = match.Groups["capacity"].Value.ToInt();
            int durability = match.Groups["durability"].Value.ToInt();
            int flavour = match.Groups["flavour"].Value.ToInt();
            int texture = match.Groups["texture"].Value.ToInt();
            int calories = match.Groups["calories"].Value.ToInt();

            ingredients.Add(new Ingredient(capacity, durability, flavour, texture, calories));
        }

        return ingredients;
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