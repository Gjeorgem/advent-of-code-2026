using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace day3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("read.txt");
            int total = 0;
            for (int i = 0; i < input.Length - 1; i++)
            {
                for(int j = 0; j < input.Length - 1; j++)
                {
                    if (input[i][j] == '#')
                    {
                        // normal squares
                        //for (int k = i + 1; k < input.Length; k++)
                        //{
                        //    if (input[k][j] == '#')
                        //    {
                        //        if (j+k-i < input.Length && input[i][j + k - i] == '#')
                        //        {
                        //            if (input[k][j+k-i] == '#')
                        //            {
                        //                total++;
                        //            }
                        //        }
                        //    }
                        //}

                        //rotated squares
                        for (int x = 1; i + x < input.Length; x++)
                        {
                           for (int y = 0; j + y < input.Length; y++)
                           {
                                if (!(i + x < input.Length && j + y < input.Length && i - y < input.Length && j + x < input.Length && i + x - y < input.Length && j + y + x < input.Length)) continue;
                                if (!(i + x >= 0 && j + y >= 0 && i - y >= 0 && j + x >= 0 && i + x - y >= 0 && j + y + x >= 0)) continue;
                                if (input[i + x][j + y] == '#')
                                {
                                    if (input[i + x - y][j + y + x] == '#')
                                    {
                                        if (input[i - y][j + x] == '#')
                                        {
                                            total++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine(total);
        }
    }
}