using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack_words
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> words = new Stack<string>();
            Console.Write("Колко думи ще въвеждаш: ");
            int count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {              
                Console.Write($"Дума {i + 1}: ");
                string word = Console.ReadLine(); 
                words.Push(word);
            }
            words.Pop();
            Console.WriteLine($"Последната дума след изтриването е: {words.Peek()}");
            Console.WriteLine($"Броят на думите е: {words.Count()}");
            Console.WriteLine("Всички думи: " + string.Join(", ", words));
            string[] arrWords = words.ToArray();
            arrWords = arrWords.OrderBy(x => x).ToArray();
            Console.WriteLine($"Сортираните думи по азбучен ред са: " + string.Join(", ", arrWords));
        }
    }
}
