using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha_film
{
    internal class Filmi
    {
        static void Main(string[] args)
        {
            Console.Write("Брой филми: ");
            int BroiFilm = int.Parse(Console.ReadLine());
            string[] imeFilm = new string[BroiFilm];
            int[][] ocenki = new int[BroiFilm][];

            for (int i = 0; i < BroiFilm; i++)
            {
                Console.WriteLine($"Филм {i + 1}: ");
                Console.Write("Име: ");
                imeFilm[i] = Console.ReadLine();
                Console.Write("Брой зрители, които са го оценили: ");
                int zriteli = int.Parse(Console.ReadLine());
                ocenki[i] = new int[zriteli];  
                for (int j = 0;  j < zriteli; j++)
                {
                    Console.Write($"Оценка(1/10) на зрител {j + 1}: ");
                    ocenki[i][j] = int.Parse(Console.ReadLine());
                }
            }

            double[] SrednaOcenka = new double[BroiFilm];
            int bestFilmIndex = 0;

            for (int i = 0; i < BroiFilm; i++)
            {
                int sum = 0;
                for (int j = 0; j < ocenki[i].Length; j++)
                {
                    sum += ocenki[i][j];
                }
                SrednaOcenka[i] = sum / ocenki[i].Length;
                Console.WriteLine($"{imeFilm[i]} - средна оценка -> {SrednaOcenka[i]:F2}");
                if (SrednaOcenka[i] > SrednaOcenka[bestFilmIndex])
                {
                    bestFilmIndex = i;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Най-висока оценка: {imeFilm[bestFilmIndex]} -> {SrednaOcenka[bestFilmIndex]:F2}");
            
        }
    }
}
