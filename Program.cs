

// See https://aka.ms/new-console-template for more information
using AdventOfCode2025.Solutions;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;
using System.Xml;

namespace AdventOfCode;
class AdventOfCode
{
    [STAThread]
    static void Main(string[] args)
    {
        var starttime = DateTime.Now;
        string[] rawInput = File.ReadAllLines("Input\\testing.txt");
        Day2.DoWork(rawInput);
        Console.WriteLine($"Runtime: {DateTime.Now - starttime}");
    }

}