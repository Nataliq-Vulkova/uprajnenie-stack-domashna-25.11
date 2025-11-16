using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace raztegliv_masiv_16._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList<int> numbers = new ArrayList<int>();
            numbers.Add(112);
            numbers.Add(911);
            numbers.Add(365);
            Console.WriteLine("Integers: {0}", string.Join(" ", numbers));

            ArrayList<string> words = new ArrayList<string>();
            words.Add("Hello");
            words.Add("World");
            Console.WriteLine("Words: {0}", string.Join(" ", words));
        }
    }
}
