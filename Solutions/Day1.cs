using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdventOfCode2025.Day1
{
    static class Day1
    {
        public static void DoWork(string[] input)
        {
            DoWorkPart1(input);
            DoWorkPart2(input);
        }

        public static void DoWorkPart1(string[] input)
        {
            int currNum = 50;

            int timesHitZero = 0;

            foreach (var line in input)
            {
                int amount = int.Parse(line.Substring(1));

                if (line.StartsWith("L"))
                {
                    currNum -= amount;
                }
                else if (line.StartsWith("R"))
                {
                    currNum += amount;
                }

                //GPT
                currNum = ((currNum % 100) + 100) % 100;

                if (currNum == 0)
                {
                    timesHitZero++;
                }
            }
            Console.WriteLine("Total times hit zero (PT 1): " + timesHitZero);
            Clipboard.SetText(timesHitZero.ToString());
        }

        public static void DoWorkPart2(string[] input)
        {
            int currNum = 50;

            int timesHitZero = 0;

            foreach (var line in input)
            {
                int amount = int.Parse(line.Substring(1));

                int direction = line.StartsWith("L") ? -1 : 1;

                //Console.WriteLine("Processing line: " + line);
                for (int i = 0; i < amount; i++)
                {
                    currNum += direction;
                    if (currNum < 0)
                    {
                        currNum = 99;
                    }
                    else if (currNum > 99)
                    {
                        currNum = 0;
                    }
                    //Console.WriteLine("Number is now: " + currNum);
                    if (currNum == 0)
                    {
                        timesHitZero++;
                        //Console.WriteLine("Hit zero!");
                    }
                    
                }

            }
            Console.WriteLine("Total times hit zero (PT 2): " + timesHitZero);
            Clipboard.SetText(timesHitZero.ToString());

        }
    }
}
