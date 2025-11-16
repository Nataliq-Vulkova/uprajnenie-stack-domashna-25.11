using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //напишете алгоритъм за намиране на лице на триъгълник по дадена страна и височина към нея
            // входни данни а и ha
            // резултат S - триъгълник
            Console.Write("a = ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("ha = ");
            int ha = int.Parse(Console.ReadLine());
            int S = 0;
            S = (a * ha) / 2;
            Console.WriteLine(S);
        }
    }
}
