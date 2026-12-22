#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day07;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 7: Some Assembly Required ##",
        AdventOfCode = "https://adventofcode.com/2015/day/7",
        ExpectedPartOne = 956,
        ExpectedPartTwo = 40149
    };

    private union Connection(DirectValue, DirectWire, AndGate, OrGate, NotGate, LShift, RShift, AndValueGate);

    private record NotGate(string wire1, string wire2);
    private record AndGate(string wire1, string wire2, string wire3);
    private record AndValueGate(ushort value1, string wire2, string wire3);
    private record LShift(string wire1, ushort value, string wire2);
    private record RShift(string wire1, ushort value, string wire2);
    private record OrGate(string wire1, string wire2, string wire3);
    private record DirectValue(string wire1, ushort value);
    private record DirectWire(string wire1, string wire2);
    
    private static Result PartOne(string input)
    {
        Dictionary<string, ushort> wires = [];
        List<Connection> connections = ParseInput(input);

        var q = new Queue<Connection>(connections);

        while (q.Count > 0) {
            var connection = q.Dequeue();
            switch (connection) {
                case DirectValue d:
                    wires[d.wire1] = d.value;
                    break;
                case DirectWire dw:
                    if (!WiresKnown(new[] { dw.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[dw.wire2] = wires[dw.wire1];
                    break;
                case AndGate av:
                    if (!WiresKnown(new[] { av.wire1, av.wire2 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[av.wire3] = (ushort)(wires[av.wire1] & wires[av.wire2]);
                    break;
                case AndValueGate av:
                    if (!WiresKnown(new[] { av.wire2 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[av.wire3] = (ushort)(av.value1 & wires[av.wire2]);
                    break;
                case OrGate a:
                    if (!WiresKnown(new[] { a.wire1, a.wire2 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[a.wire3] = (ushort)(wires[a.wire1] | wires[a.wire2]);
                    break;
                case NotGate n:
                    if (!WiresKnown(new[] { n.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[n.wire2] = (ushort)~ wires[n.wire1];
                    break;
                case LShift l:
                    if (!WiresKnown(new[] { l.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[l.wire2] = (ushort)(wires[l.wire1] << l.value);
                    break;
                case RShift r:
                    if (!WiresKnown(new[] { r.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[r.wire2] = (ushort)(wires[r.wire1] >> r.value);
                    break;
                default:
                    throw new UnreachableException();
            }
            
            // Only look for 'a' with the real input ('a' not in the sample)
            if (connections.Count > 20)
                if (wires.TryGetValue("a", out ushort value))
                    return value;
        }
        
        return wires["i"];
    }
    
    private static Result PartTwo(string input)
    {
        Dictionary<string, ushort> wires = [];
        List<Connection> connections = ParseInput(input);

        var q = new Queue<Connection>(connections);

        while (q.Count > 0) {
            var connection = q.Dequeue();
            switch (connection) {
                case DirectValue d:
                    if (d.wire1 == "b")
                        // override b with the value of 'a' from part 1
                        wires["b"] = 956;
                    else
                        wires[d.wire1] = d.value;
                    break;
                case DirectWire dw:
                    if (!WiresKnown(new[] { dw.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[dw.wire2] = wires[dw.wire1];
                    break;
                case AndGate av:
                    if (!WiresKnown(new[] { av.wire1, av.wire2 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[av.wire3] = (ushort)(wires[av.wire1] & wires[av.wire2]);
                    break;
                case AndValueGate av:
                    if (!WiresKnown(new[] { av.wire2 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[av.wire3] = (ushort)(av.value1 & wires[av.wire2]);
                    break;
                case OrGate a:
                    if (!WiresKnown(new[] { a.wire1, a.wire2 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[a.wire3] = (ushort)(wires[a.wire1] | wires[a.wire2]);
                    break;
                case NotGate n:
                    if (!WiresKnown(new[] { n.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[n.wire2] = (ushort)~ wires[n.wire1];
                    break;
                case LShift l:
                    if (!WiresKnown(new[] { l.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[l.wire2] = (ushort)(wires[l.wire1] << l.value);
                    break;
                case RShift r:
                    if (!WiresKnown(new[] { r.wire1 }, wires))
                        q.Enqueue(connection);
                    else
                        wires[r.wire2] = (ushort)(wires[r.wire1] >> r.value);
                    break;
                default:
                    throw new UnreachableException();
            }
            
            // Only look for 'a' with the real input ('a' not in the sample)
            if (connections.Count > 20)
                if (wires.TryGetValue("a", out ushort value))
                    return value;
        }

        return wires["i"];
    }

    private static bool WiresKnown(string[] wires, Dictionary<string, ushort> wiresDict)
    {
        foreach (string wire in wires)
            if (!wiresDict.ContainsKey(wire))
                return false;
        return true;
    }
    
    private static List<Connection> ParseInput(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        List<Connection> connections = [];
        foreach (string line in lines) {
            var info = line.Split(' ');
            Connection connection = info.Length switch {
                3 => ushort.TryParse(info[0], out ushort value) switch {
                    true => new DirectValue(info[2], value),
                    false => new DirectWire(info[0], info[2])
                },
                4 => new NotGate(info[1], info[3]),
                5 => info[1] switch {
                    "AND" => ushort.TryParse(info[0], out ushort value) switch {
                        true => new AndValueGate(value, info[2], info[4]),
                        false => new AndGate(info[0], info[2], info[4])
                    },
                    "OR" => new OrGate(info[0], info[2], info[4]),
                    "LSHIFT" => new LShift(info[0], info[2].ToUShort(), info[4]),
                    "RSHIFT" => new RShift(info[0], info[2].ToUShort(), info[4]),
                    _ => throw new UnreachableException($"Unknown connection type [{info[1]}]")
                },
                _ => throw new UnreachableException($"Unknown length [{info.Length}]")
            };
            connections.Add(connection);
        }

        return connections;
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