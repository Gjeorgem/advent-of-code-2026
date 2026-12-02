using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace adventofcodeday2
{
    internal class Program
    {
        static char[] circular = { 'r', 'o', 'y', 'g', 'b', 'v' };
        static void Main(string[] args)
        {
            string input = File.ReadAllText("read.txt");
            int[] amts = { 0, 0, 0, 0, 0, 0 };
            foreach (char c in input)
            {
                for (int i = 0; i < circular.Count(); i++)
                {
                    if (circular[i] == c) amts[i]++;
                }
            }
            string longestPath = "";
            for (int i = 0; i < amts[0]; i++)
            {
                longestPath += 'r';
            }
            for (int i = 5; i > 0; i--)
            {
                for (int j = 0; j < amts[i]; j++)
                {
                    longestPath += circular[i];
                }
            }


            Console.WriteLine(totalDist(longestPath));
            Console.ReadKey();
        }

        static int totalDist(string input)
        {
            int totalDist = 0;
            int count = 0;
            foreach (char c in input)
            {
                while (true)
                {
                    count = (count + 1) % 6;
                    totalDist++;
                    if (circular[count] == c)
                    {
                        break;
                    }
                }
            }
            return totalDist;
        }
    }
}
