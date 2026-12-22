#!/usr/bin/env -S dotnet --

using System.Diagnostics;

namespace Aoc;

internal static class AocPublish
{
    /// <summary>
    /// Discovers all of the days' solutions from the referenced projects. Publishes each
    /// solution to an 'out' folder in each day.
    /// </summary>
    internal static async Task<int> Main(string[] args)
    {
        string baseWorkingDirectory = Directory.GetCurrentDirectory();
        var count = 0;
        var exitCode = 0;
        
        if (args.Length > 0) {
            foreach (string arg in args) {
                int status = await PublishNativeAot(arg, baseWorkingDirectory);
                if  (status != 0)
                    exitCode = status;
                count++;
            }
        }
        else {
            foreach (string day in Enumerable.Range(1, 25).ToString("Day00"))
            {
                int status = await PublishNativeAot(day, baseWorkingDirectory);
                if  (status != 0)
                    exitCode = status;
                if (status != 2)
                    count++;
            }
        }
        
        Console.WriteLine($"\nPublished {count} solutions");
        return exitCode;
    }

    private static async Task<int> PublishNativeAot(string day, string baseWorkingDirectory)
    {
        if (!Directory.Exists($@"{baseWorkingDirectory}\{day}"))
            return 2;
            
        Console.WriteLine($"Publishing {day}");
            
        var startInfo = new ProcessStartInfo {
            FileName = "dotnet",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        startInfo.ArgumentList.Add("publish");
        startInfo.ArgumentList.Add($@".\Solution.cs");
            
        startInfo.ArgumentList.Add("-c");
        startInfo.ArgumentList.Add("Release");
        startInfo.ArgumentList.Add("-o");
        startInfo.ArgumentList.Add("out");

        startInfo.ArgumentList.Add("-p");
        startInfo.ArgumentList.Add("DebugType=None");
        startInfo.ArgumentList.Add("-p");
        startInfo.ArgumentList.Add("DebugSymbols=false");
        startInfo.ArgumentList.Add("-p");
        startInfo.ArgumentList.Add("CopyOutputSymbolsToPublishDirectory=false");
                
        Directory.SetCurrentDirectory($@"{baseWorkingDirectory}\{day}");
            
        using var process = Process.Start(startInfo)!;
        await process.WaitForExitAsync();
            
        string output = await process.StandardOutput.ReadToEndAsync();
        Console.WriteLine("Output");
        Console.WriteLine(output);
            
        int exitCode = process.ExitCode;
        if (exitCode == 0) 
            return exitCode;
        
        Console.WriteLine($"Exit code: {exitCode}");
        string error = await process.StandardError.ReadToEndAsync();
        Console.WriteLine(error);

        return exitCode;
    }
    
    private static IEnumerable<string> ToString(this IEnumerable<int> list, string format)
    {
        foreach (int item in list)
            yield return item.ToString(format);
    }
}