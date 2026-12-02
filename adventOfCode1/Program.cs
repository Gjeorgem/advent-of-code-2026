using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace adventOfCode1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("read.txt");
            List<int> numbers = new List<int>();
            List<int> quantity = new List<int>();
            for (int i = 0; i < input.Length; i++)
            {
                int number = int.Parse(input[i]);
                bool b = false;
                for (int j = 0; j < numbers.Count; j++)
                {
                    if (numbers[j] == number)
                    {
                        b = true;
                        quantity[j]++;
                    }
                }
                if (!b)
                {
                    numbers.Add(number);
                    quantity.Add(1);
                }
            }
            // lists of numbers and their frequency
            int[] mode = {-1, -1, -1 };
            for (int x = 0; x < 3; x++)
            {
                int largest = 100;
                for (int i = 0; i < quantity.Count; i++)
                {
                    int temp = quantity[i];
                    int num = numbers[i];
                    if (num != mode[0] && num != mode[1] && largest > temp)
                    {
                        largest = temp;
                        mode[x] = num;
                    }
                }
            }
            Console.WriteLine(mode[0]);
            Console.WriteLine(mode[1]);
            Console.WriteLine(mode[2]);
            Console.WriteLine(mode[0] * mode[1] * mode[2]);
        }
    }
}
