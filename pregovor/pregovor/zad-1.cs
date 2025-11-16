using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.ExceptionServices;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace pregovor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //напишете програма която чете от конзолата 5 цели числа
            //намира най-малкото и най-голямото от тях и извежда резултата
            Console.WriteLine("Въведи 5 цели числа на един ред: ");
            int[] num = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
            for (int i = 0; i < num.Length; i++)
            {
                for (int j = 0; j < num.Length; j++)
                {
                    int a = num[j];
                    num[j] = num[j + 1];
                    num[j + 1] = a;
                }
            }
            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine($"Всички числа: {num}");
                Console.WriteLine($"Най-малко число: {num[0]}");
                Console.WriteLine($"Най-голямо число: {num.Length - 1}");
            }
        }
    }
}
