using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //напишете функция която приема списък от цели числа и връща: мин и макс стойност 
            Console.Write("Колко числа ще въвеждаш: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Въведи числaта: ");
            int[] nums = new int[n];
            for (int i = 0; i < n; i++)
            {
                nums[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < nums.Length - 1; i++)
            {
                for (int j = 0; j < nums.Length - i -1; j++) 
                {
                   if (nums[j] > nums[j +1])
                    {
                        int a = nums[j];
                        nums[j] = nums[j + 1];
                        nums[j + 1] = a;
                    }
                }
            }
            int min  = nums[0];
           int max = nums[n-1];
            Console.WriteLine($"Най-малко число: {min}");
            Console.WriteLine($"Най-голямо число: {max}");
        }
    }
}
