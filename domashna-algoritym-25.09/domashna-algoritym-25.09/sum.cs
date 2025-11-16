using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domashna_algoritym_25._09
{
    internal class sum
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи числа на един ред: ");
            List<int> numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToList();
            int sum = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine($"Сумата на числата е: {sum}");

            //Времева сложност: О(n) - защото алгоритъмът обхожда всеки елемент от списъка по 1 път
            //Най-използвани алгоритми за сортиране са: Quicksort, Mergesort и Heapsort
            //Quicksort е бърз за големи списъци.
            //Mergesort е стабилен и работи добре при паралелна обработка.
            //Heapsort осигурява гарантирана времева сложност и е ефективен за сортиране "на място".
        }
    }
}
