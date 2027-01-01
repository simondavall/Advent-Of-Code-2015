#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day21;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 21: RPG Simulator 20XX ##",
        AdventOfCode = "https://adventofcode.com/2015/day/21",
        ExpectedPartOne = 91,
        ExpectedPartTwo = 158
    };

    private record Player(int hitPoints, int damage, int armor)
    {
        private readonly int _hitPoints = hitPoints;
        public int damage { get; set; } = damage;
        public int armor { get; set; } = armor;
        public int hitPoints { get; set; } = hitPoints;

        public void Reset() => hitPoints = _hitPoints;
    }

    private record ShopItem(string name, int cost, int damage, int armor);

    private record Inventory(ShopItem[] weapons, ShopItem[] armors, ShopItem[] rings);
    
    private static Result PartOne(string input)
    {
        (Player boss, Inventory inventory) = ParseInput(input);
        Player hero = boss.hitPoints == 12 ? new Player(8, 0, 0) : new Player(100, 0, 0); // playing the sample so player has 8 hit points

        PriorityQueue<(int damage, int armor), int> q = LoadQueueWithInventoryCombos(inventory);

        while (q.Count > 0) {
            if (!q.TryDequeue(out (int damage, int armor) current, out int cost))
                throw new UnreachableException("Ran out of inventory combos");

            boss.Reset();
            hero.Reset();
                
            hero.damage = current.damage;
            hero.armor = current.armor;

            //Console.WriteLine($"Hero has {hero.hitPoints} hit points, {hero.damage} damage, and {hero.armor} armour");

            bool success = PlayGame(hero, boss);

            if (success)
                return cost;
        }
        
        return "No result";
    }

    private static Result PartTwo(string input)
    {
        (Player boss, Inventory inventory) = ParseInput(input);
        Player hero = boss.hitPoints == 12 ? new Player(8, 0, 0) : new Player(100, 0, 0); // playing the sample so player has 8 hit points

        PriorityQueue<(int damage, int armor), int> q = LoadQueueWithInventoryCombos(inventory, new DescendingCost());

        while (q.Count > 0) {
            if (!q.TryDequeue(out (int damage, int armor) current, out int cost))
                throw new UnreachableException("Ran out of inventory combos");

            boss.Reset();
            hero.Reset();
                
            hero.damage = current.damage;
            hero.armor = current.armor;

            //Console.WriteLine($"Hero has {hero.hitPoints} hit points, {hero.damage} damage, and {hero.armor} armor");

            bool success = PlayGame(hero, boss);

            if (!success)
                return cost;
        }
        
        return "No result";
    }

    private static bool PlayGame(Player hero, Player boss)
    {
        if (IsPlayerDead(hero) || IsPlayerDead(boss))
            throw new UnreachableException($"Player dead before the start. Hero:{hero.hitPoints}, Boss:{boss.hitPoints}");
        
        while (true) {
            boss.hitPoints -= hero.damage - boss.armor;
            //Console.WriteLine($"The player deals {hero.damage}-{boss.armor} = {hero.damage - boss.armor} damage; the boss goes down to {boss.hitPoints} hit points.");
            if (IsPlayerDead(boss))
                return true;

            hero.hitPoints -= boss.damage - hero.armor;
            //Console.WriteLine($"The boss deals {boss.damage}-{hero.armor} = {boss.damage - hero.armor} damage; the player goes down to {hero.hitPoints} hit points.");
            if (IsPlayerDead(hero))
                return false;
        }
    }

    private static bool IsPlayerDead(Player player) => player.hitPoints <= 0;

    private static PriorityQueue<(int damage, int armor), int> LoadQueueWithInventoryCombos(Inventory inv, IComparer<int>? comparer = null)
    {
        var q = new PriorityQueue<(int damage, int armor), int>(comparer);
        foreach (ShopItem weapon in inv.weapons) {
            foreach (ShopItem armor in inv.armors) {
                for (var i = 0; i < inv.rings.Length - 1; i++) {
                    ShopItem ring1 = inv.rings[i];
                    for (int j = i + 1; j < inv.rings.Length; j++) {
                        ShopItem ring2 = inv.rings[j];
                        int damage = weapon.damage + ring1.damage + ring2.damage;
                        int defense = armor.armor + ring1.armor + ring2.armor;
                        int cost = weapon.cost + armor.cost + ring1.cost + ring2.cost;
                        q.Enqueue((damage, defense), cost);
                    }
                }
            }
        }

        return q;
    }

    private class DescendingCost : IComparer<int>
    {
        public int Compare(int x, int y) => y.CompareTo(x);
    }
    
    private static (Player, Inventory) ParseInput(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Diagnostics.Assert(lines.Length == 3, $"Expected: lines.Length == 3, fount:{lines.Length}");
        int hitPoints = lines[0][12..].ToInt();
        int damage = lines[1][8..].ToInt();
        int armor = lines[2][7..].ToInt();

        var boss = new Player(hitPoints, damage, armor);
        
        var weapons = new ShopItem[5];
        weapons[0] = new ShopItem("Dagger", 8, 4, 0);
        weapons[1] = new ShopItem("Shortsword", 10, 5, 0);
        weapons[2] = new ShopItem("Warhammer", 25, 6, 0);
        weapons[3] = new ShopItem("Longsword", 40, 7, 0);
        weapons[4] = new ShopItem("Greataxe", 74, 8, 0);

        var armors = new ShopItem[6];
        armors[0] = new ShopItem("None", 0, 0, 0);
        armors[1] = new ShopItem("Leather", 13, 0, 1);
        armors[2] = new ShopItem("Chainmail", 31, 0, 2);
        armors[3] = new ShopItem("Splintmail", 53, 0, 3);
        armors[4] = new ShopItem("Bandedmail", 75, 0, 4);
        armors[5] = new ShopItem("Platemail", 102, 0, 5);
        
        var rings = new ShopItem[8];
        rings[0] = new ShopItem("None 1", 0, 0, 0);
        rings[1] = new ShopItem("None 2", 0, 0, 0);
        rings[2] = new ShopItem("Damage +1", 25, 1, 0);
        rings[3] = new ShopItem("Damage +2", 50, 2, 0);
        rings[4] = new ShopItem("Damage +3", 100, 3, 0);
        rings[5] = new ShopItem("Defense +1", 20, 0, 1);
        rings[6] = new ShopItem("Defense +2", 40, 0, 2);
        rings[7] = new ShopItem("Defense +3", 80, 0, 3);

        var inventory = new Inventory(weapons, armors, rings);
        
        return (boss, inventory);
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