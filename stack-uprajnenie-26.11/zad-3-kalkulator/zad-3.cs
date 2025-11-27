using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_3_kalkulator
{
    internal class kalkulator
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи израз: ");
            string izraz = Console.ReadLine();
            string[] chasti = izraz.Split(' ');
            Stack<string> elementi = new Stack<string>();
            foreach (string ch in chasti)
            { 
                if (ch != "")
                {
                    elementi.Push(ch);
                }
            }
            Stack<string> reversed = new Stack<string>();
            while (elementi.Count > 0)
            {
                string element = elementi.Pop();
                reversed.Push(element);
            }
            if (reversed.Count == 0)
            {
                Console.WriteLine("Няма въведени числа!");
            }
            string FirstNumText = reversed.Pop();
            int rezult = int.Parse(FirstNumText);
            while (reversed.Count > 0)
            {
                string znak = reversed.Pop();
                string numText = reversed.Pop();
                int number = int.Parse(numText);

                switch(znak)
                {
                    case "+":
                        rezult += number;
                        break;
                    case "-":
                        rezult -= number;
                        break;
                    default:
                        Console.WriteLine("Грешка. Неправилен знак!");
                        return;
                }
            }
            Console.WriteLine($"Резултат -> {rezult}");
        }
    }
}
