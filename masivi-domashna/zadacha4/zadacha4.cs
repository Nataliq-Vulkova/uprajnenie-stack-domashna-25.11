using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha4
{
    internal class zadacha4
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи числа, резделени с интервал: ");
            string chisla = Console.ReadLine();
            int[] numbers = Array.ConvertAll(chisla.Split(' '), int.Parse);
            while (numbers.Length > 1)
            {
                int[] newNumbers = new int[numbers.Length - 1];
                for (int i = 0; i < numbers.Length - 1; i++)
                {
                    newNumbers[i] = numbers[i] + numbers[i + 1];
                }
                numbers = newNumbers;
            }
            Console.WriteLine($"Резултатът е: {numbers[0]}");
        }
    }
}
