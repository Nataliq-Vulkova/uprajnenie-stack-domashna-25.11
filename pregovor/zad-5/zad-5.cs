using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_5
{
    internal class z
    {
        static void Main(string[] args)
        {
            // да се въведе масив от цели числа и да се отпечата средно аритметично
            Console.Write("Колко числа ще въвеждаш: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Въведи числата: ");
            int[] nums = new int[n];
            int sum = 0;
            int srednoar = 0;
            for (int i = 0; i < n; i++)
            {
                nums[i] = int.Parse(Console.ReadLine());
                sum += nums[i];
                
            } 
            srednoar = sum / n;
            Console.WriteLine("Средното аритметично е: " + srednoar);
           
        }
    }
}
