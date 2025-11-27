using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_2_suma_stek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Колко числа ще въвеждаш: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Въведи числа на един ред: ");
            int[] numbers = Console.ReadLine().Split().Select(int.Parse).ToArray();
            Console.Write("Напиши команда: ");
            Stack<int> nums = new Stack<int>(numbers);
            string[] comand = Console.ReadLine().ToLower().Split();
            
            while (comand[0] != "end")
            { 
                
                switch (comand[0])
                {
                    case "add": 
                        Console.Write("Число 1 -> ");
                        int FirstNumber = int.Parse(Console.ReadLine());
                        Console.Write("Число 2 -> ");
                        int SecondNumber = int.Parse(Console.ReadLine());
                        nums.Push(FirstNumber);
                        nums.Push(SecondNumber);      
                    break;

                    case "remove":                        
                        int count = int.Parse(comand[1]);
                        if (count <= nums.Count)
                        {                           
                            for (int i = 0; i < count; i++)
                            {
                               nums.Pop();
                            }
                        }
                    break;
                    
                }      
                comand = Console.ReadLine().ToLower().Split();
            }
            
            Console.WriteLine($"Сума -> {nums.Sum()}");
        }
    }
}
