# Advent-Of-Code-2015
Complete solutions for Advent Of Code 2015 written using C# with .net11.0

### Execute an individual day with JIT compilation ###

Each solution is written as a file-based C# app, and can be executed independently.
For example to execute Day01 against the sample.txt and input.txt files:

```bash
cd .\Day01
dotnet run .\Solution.cs sample.txt input.txt 
```
This will execute using JIT, which will have more overhead than Native AOT compilation.

### Compile to Native AOT ###
To compile all projects, execute:

```bash
dotnet run NativeAotPublish.cs
```

in the root directory.
This produces a Native AOT compilation of each day's solution in an 'out' folder for each day. This executes significantly faster than the JIT equivalent.

To compile specific days' solutions, add the days as params to the command.
For example, to compile days 2 and 3 use:

```bash
dotnet run NativeAotPublish.cs Day02 Day03
```
This will only compile/recompile Day02 and Day03

### Execute an individual day with Native AOT compilation ###

See `Compile to Native AOT`
To execute the Native AOT solution for a single day, navigate to the day's folder and run the following:

For Windows:
```bash
cd Day01
.\out\Solution.exe sample.txt input.txt
```
For Linux:
```bash
cd Day01
.out\Solution sample.txt input.txt
```

List the files that you want to execute the solution for. Only use input.txt to find the solution for that file only.

### Execute every solution ###

Make sure all solutions are compiled to Native AOT. See `Compile to Native AOT`

To run all solutions execute the following from the root directory:

```bash
dotnet run .\Aoc.cs
```

**Note:** All txt files used for input have '\n' as line endings, not '\r\n'. If you have different the solutions will not work, and code changes for file parsing will need to be changed.

# All results with execution timings #

## Day 1: Not Quite Lisp ##
https://adventofcode.com/2015/day/1

File: .\input.txt

Part 1 Result: 74 in 0.0323ms\
Part 2 Result: 1795 in 0.0069ms

Great Success!!!


## Day 2: I Was Told There Would Be No Math ##
https://adventofcode.com/2015/day/2

File: .\input.txt

Part 1 Result: 1606483 in 0.4131ms\
Part 2 Result: 3842356 in 0.3315ms

Great Success!!!


## Day 3: Perfectly Spherical Houses in a Vacuum ##
https://adventofcode.com/2015/day/3

File: .\input.txt

Part 1 Result: 2572 in 0.394ms\
Part 2 Result: 2631 in 0.2638ms

Great Success!!!


## Day 4: The Ideal Stocking Stuffer ##
https://adventofcode.com/2015/day/4

File: .\input.txt

Part 1 Result: 282749 in 28.1832ms\
Part 2 Result: 9962624 in 968.7342ms

Great Success!!!

All solutions ran in (ms): 1085.6989
4/4 solutions passed successfully!.