using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AdventOfCode2025.Solutions
{
    static class Day2
    {
        public static void DoWork(string[] input)
        {
            DoWorkPart1(input);
            DoWorkPart2(input);
        }

        public static void DoWorkPart1(string[] input)
        {
            string inp = input[0];

            List<string> ranges = inp.Split(',').ToList();

            List<ulong> invalidIds = new List<ulong>();

            foreach (var range in ranges)
            {

                Console.WriteLine("Processing range: " + range);

                var bounds = range.Split('-');

                //Console.WriteLine("Bounds: " + bounds[0] + " to " + bounds[1]);

                //Console.WriteLine("Parsing bounds: " + bounds[0] + " and " + bounds[1]);

                ulong lower = ulong.Parse(bounds[0]);
                ulong upper = ulong.Parse(bounds[1]);

                //Console.WriteLine("Lower | Upper: " + lower.ToString()+ " | "+ upper.ToString());

                for (ulong i = lower; i <= upper; i++)
                {

                    if (IsStringRepeatingHalves(i.ToString()))
                    {
                        invalidIds.Add(i);
                    }

                }
            }

            ulong sum = 0;

            foreach (var id in invalidIds)
            {
                //Console.WriteLine("Invalid ID: " + id);
                sum += id;
            }

            Console.WriteLine("Sum of invalid IDs (PT 1): " + sum);
            Clipboard.SetText(sum.ToString());
        }

        public static bool IsStringRepeatingHalves(string check)
        {
            List<string> patterns = new List<string>();

            string firstHalf = check.Substring(0, check.Length / 2);
            string secondHalf = check.Substring(check.Length / 2);

            if(firstHalf == secondHalf)
            {
                return true;
            }

            return false;
        }

        public static bool IsStringRepeatingGroups(string check, int groupCount)
        {
            List<string> patterns = new List<string>();

            int groupLength = check.Length / groupCount;

            for (int i = 0; i < groupCount; i++)
            {
                patterns.Add(check.Substring(i * groupLength, groupLength));
            }
           

            if (patterns.Distinct().Count() == 1)
            {
                Console.WriteLine("--");

                foreach (var pattern in patterns.Distinct())
                {
                    Console.WriteLine("Distict: " + pattern);
                }
                Console.WriteLine("--");
                return true;
            }

            return false;
        }

        public static void DoWorkPart2(string[] input)
        {
            string inp = input[0];

            List<string> ranges = inp.Split(',').ToList();

            List<ulong> invalidIds = new List<ulong>();

            foreach (var range in ranges)
            {

                Console.WriteLine("Processing range: " + range);

                var bounds = range.Split('-');

                //Console.WriteLine("Bounds: " + bounds[0] + " to " + bounds[1]);

                //Console.WriteLine("Parsing bounds: " + bounds[0] + " and " + bounds[1]);

                ulong lower = ulong.Parse(bounds[0]);
                ulong upper = ulong.Parse(bounds[1]);

                //Console.WriteLine("Lower | Upper: " + lower.ToString()+ " | "+ upper.ToString());
                for (ulong i = lower; i <= upper; i++)
                {
                    for (int j = i.ToString().Length; j >= 2; j--)
                    {
                        if (IsStringRepeatingGroups(i.ToString(), j))
                        {
                            Console.WriteLine("Found repeating group for ID: " + i + " with group count: " + j);
                            invalidIds.Add(lower);
                            break;
                        }
                    }
                }
            }

            ulong sum = 0;

            foreach (var id in invalidIds)
            {
                //Console.WriteLine("Invalid ID: " + id);
                sum += id;
            }

            Console.WriteLine("Sum of invalid IDs (PT 2): " + sum);
            Clipboard.SetText(sum.ToString());
        }
    }
}
