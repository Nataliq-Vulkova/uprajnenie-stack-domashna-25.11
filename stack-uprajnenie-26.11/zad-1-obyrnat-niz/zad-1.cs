using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_1_obyrnat_niz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи думи: ");
            string dumi = Console.ReadLine();
            Stack<char> words = new Stack<char>();
            foreach (var word in dumi)
            {
                words.Push(word);
            }
            while(words.Count > 0)
            {
                Console.Write(words.Pop());
            }
            Console.WriteLine();
        }
    }
}
