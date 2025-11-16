using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha2
{
    internal class zadacha2
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи числа, разделени с интервал: ");
            string chisla = Console.ReadLine();
            int[] numbers = Array.ConvertAll(chisla.Split(' '), int.Parse);
            Array.Sort(numbers);

            int maxFrequency = 1;
            int currentFrequency = 1;
            int mostFreqencyNumber = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] == numbers[i - 1])
                {
                    currentFrequency++;
                }
                else
                {
                    currentFrequency = 1;
                }
                if (currentFrequency > maxFrequency)
                {
                    maxFrequency = currentFrequency;
                    mostFreqencyNumber = numbers[i];
                }
            }
            Console.WriteLine($"Най-често срещаното число е: {mostFreqencyNumber}");
        }
    }
}
