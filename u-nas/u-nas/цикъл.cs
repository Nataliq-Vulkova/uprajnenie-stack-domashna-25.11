using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace u_nas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Колко числа ще въвеждаш?: ");
            var n = int.Parse(Console.ReadLine());
            int[] numbers = new int[n];
            //Вход1
            for (int i = 0; i < n; i++)
            {
                Console.Write("Въведи число: ");
                numbers[i] =int.Parse(Console.ReadLine());
            }
            //Изход1
            for (int i = 0; i < n; i++)
            {
                Console.Write(numbers[i]);
                if (i < n-1)
                {
                    Console.Write("-");
                }
            }
            Console.WriteLine();
            //Изход2
            for (int i = 0; i < n; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    Console.Write(numbers[i] + " ");
                }
            }
            Console.WriteLine();
            //Изход3
            for (int i = n - 1; i >= 0; i--)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
            //Изход4
            for (int i = 0; i < n; i++)
            {
                if (numbers[i] > 10 && numbers[i] < 20)
                {
                    Console.WriteLine(numbers[i] + " "); 
                }
            }
            Console.WriteLine();
            //Изход5
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine("Сумата на числата е: " + sum);


        }
    }
}
