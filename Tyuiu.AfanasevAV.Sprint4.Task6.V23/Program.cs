using System;
using Tyuiu.AfanasevAV.Sprint4.Task6.V23.Lib;

namespace Tyuiu.AfanasevAV.Sprint4.Task6.V23
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнил: Афанасьев А. В. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #23                                                             *");
            Console.WriteLine("* Выполнил: Афанасьев Адам Викторович | РППб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Microsoft\", \"Google\", \"Apple\",           *");
            Console.WriteLine("* \"Amazon\", \"Facebook\", \"Tesla\", \"Netflix\"] используя класс Array         *");
            Console.WriteLine("* подсчитайте количество элементов, длина которых равна 6.                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            var companies = new string[] { "Microsoft", "Google", "Apple", "Amazon", "Facebook", "Tesla", "Netflix" };

            Console.WriteLine("Исходный массив:");
            for (int i = 0; i <= companies.Length - 1; i++)
            {
                Console.WriteLine(companies[i]);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int nums = ds.Calculate(companies);
            Console.WriteLine("Количество элементов, длина которых равна 6 = " + nums);

            Console.ReadKey();
        }
    }
}
