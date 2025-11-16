using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace onlain
{
    internal class onlain
    {
        static void Main(string[] args)
        {
            int[] NumberInClass = { 19 };
            string[] firstName = { "Nataliq" };
            string[] lastName = { "Vulkova" };
            string[] examTimes = { "11:15" };
            //Изход1: Всички променливи на отделни редове 
            Console.WriteLine("Всичкo: ");
            for (int i = 0; i < NumberInClass.Length; i++)
            {
                Console.WriteLine($"Numberinklas: {NumberInClass[i]}");
                Console.WriteLine($"First Name: {firstName[i]}");
                Console.WriteLine($"Last Name: {lastName[i]}");
                Console.WriteLine($"Exam Time: {examTimes[i]}");
            }
            //Изход2: Само име и час на изпитване
            Console.Write("ime i chas:");
            for (int i = 0; i < NumberInClass.Length; i++)
            {
                Console.WriteLine($"{firstName[i]} - {examTimes[i]}");
            }
            Console.Write("Дробни числа разделени с #: ");
            string a = Console.ReadLine();
            string[] num1 = a.Split('#');
            double[] number = new double[num1.Length];
            for (int i = 0; i < num1.Length; i++)
            {
                if (double.TryParse(num1[i], out double result))
                {
                    number[i] = result;
                }
                else
                {
                    Console.WriteLine($"Невалидни числа: {num1}");
                }
            }
            //Изход3: Всички числа на един ред
            Console.Write("Въведи ги на един ред: ");
            for (int i = 0; i < number.Length; i++)
            {
                Console.Write($"{number[i]}");
            }
            //Изход4: Първото и последното число
            if (number.Length > 0)
            {
                Console.WriteLine($"Първо число: {number[0]}");
                Console.WriteLine($"Последно число: {number[number.Length - 1]}");
            }
            //Изход5: Всички четни позиции
            Console.Write("Въведи четни числа: ");
            for (int i = 0; i < number.Length; i += 2)
            {
                Console.Write($"{number[i]}");
            }
            //Изход6: Всички числа да са закръглени
            Console.WriteLine("");
            for (int i = 0; i < number.Length; i++)
            {
                Console.Write($"{Math.Round(number[i])}");
            }
          
        }
    }
}
