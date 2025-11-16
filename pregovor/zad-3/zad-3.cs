using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //напишете програма, която проверява дали дадена година е високосна
            Console.Write("Въведи година: ");
            int year = int.Parse(Console.ReadLine());
            if (year % 4 == 0)
            {
                Console.WriteLine("Годината е високосна.");
            }
            else
            {
                Console.WriteLine("Годината не е високосна.");
            }
            
        }
    }
}
