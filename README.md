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

Part 1 Result: 74 in 0.0325ms\
Part 2 Result: 1795 in 0.007ms

Great Success!!!


## Day 2: I Was Told There Would Be No Math ##
https://adventofcode.com/2015/day/2

File: .\input.txt

Part 1 Result: 1606483 in 0.429ms\
Part 2 Result: 3842356 in 0.3807ms

Great Success!!!


## Day 3: Perfectly Spherical Houses in a Vacuum ##
https://adventofcode.com/2015/day/3

File: .\input.txt

Part 1 Result: 2572 in 0.4396ms\
Part 2 Result: 2631 in 0.2995ms

Great Success!!!


## Day 4: The Ideal Stocking Stuffer ##
https://adventofcode.com/2015/day/4

File: .\input.txt

Part 1 Result: 282749 in 28.4646ms\
Part 2 Result: 9962624 in 1128.8461ms

Great Success!!!


## Day 5: Doesn't He Have Intern-Elves For This? ##
https://adventofcode.com/2015/day/5

File: .\input.txt

Part 1 Result: 238 in 0.4855ms\
Part 2 Result: 69 in 0.1961ms

Great Success!!!


## Day 6: Probably a Fire Hazard ##
https://adventofcode.com/2015/day/6

File: .\input.txt

Part 1 Result: 569999 in 49.3605ms\
Part 2 Result: 17836115 in 59.3885ms

Great Success!!!


## Day 7: Some Assembly Required ##
https://adventofcode.com/2015/day/7

File: .\input.txt

Part 1 Result: 956 in 1.492ms\
Part 2 Result: 40149 in 1.4104ms

Great Success!!!


## Day 8: Matchsticks ##
https://adventofcode.com/2015/day/8

File: .\input.txt

Part 1 Result: 1350 in 0.2929ms\
Part 2 Result: 2085 in 0.1074ms

Great Success!!!


## Day 9: All in a Single Night ##
https://adventofcode.com/2015/day/9

File: .\input.txt

Part 1 Result: 117 in 29.155ms\
Part 2 Result: 909 in 27.684ms

Great Success!!!


## Day 10: Elves Look, Elves Say ##
https://adventofcode.com/2015/day/10

File: .\input.txt

Part 1 Result: 360154 in 9.8026ms\
Part 2 Result: 5103798 in 122.5662ms

Great Success!!!


## Day 11: Corporate Policy ##
https://adventofcode.com/2015/day/11

File: .\input.txt

Part 1 Result: hxbxxyzz in 0.1713ms\
Part 2 Result: hxcaabcc in 7.2317ms

Great Success!!!


## Day 12: JSAbacusFramework.io ##
https://adventofcode.com/2015/day/12

File: .\input.txt

Part 1 Result: 191164 in 0.152ms\
Part 2 Result: 87842 in 0.217ms

Great Success!!!


## Day 13: Knights of the Dinner Table ##
https://adventofcode.com/2015/day/13

File: .\input.txt

Part 1 Result: 664 in 20.0624ms\
Part 2 Result: 640 in 182.2962ms

Great Success!!!


## Day 14: Reindeer Olympics ##
https://adventofcode.com/2015/day/14

File: .\input.txt

Part 1 Result: 2660 in 0.5406ms\
Part 2 Result: 1256 in 0.2279ms

Great Success!!!


## Day 15: Science for Hungry People ##
https://adventofcode.com/2015/day/15

File: .\input.txt

Part 1 Result: 21367368 in 5.2415ms\
Part 2 Result: 1766400 in 4.8962ms

Great Success!!!

All solutions ran in (ms): 1959.6605\
15/15 solutions passed successfully!.
