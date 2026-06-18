using System;
using Tyuiu.BogunovaEV.Sprint2.Task7.V10.Lib;
namespace Tyuiu.BogunovaEV.Sprint2.Task7.V10
{
    internal class Program
    {
        private static void Main(string[] args)
        {



            Console.Title = "Спринт #2 | Выполнила: Богунова Ева Валерьевна | ПКТб-25-1";
            Console.WriteLine("**************************************************************************");
            Console.WriteLine("* Спритн #2                                                              *");
            Console.WriteLine("* Тема: Создания итогого решения по спринту                              *");
            Console.WriteLine("* Задание #6                                                             *");
            Console.WriteLine("* Вариант #8                                                             *");
            Console.WriteLine("* Выполнила: Богунова Ева Валерьевна | ПКТб-25-1                         *");
            Console.WriteLine("**************************************************************************");
            Console.WriteLine("*                                                                        *");
            Console.WriteLine("**************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("**************************************************************************");


            Console.WriteLine("Введите значение Х:");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите значение Y:");
            double y = Convert.ToDouble(Console.ReadLine());
            DataService ds = new DataService();
            bool res = ds.CheckDotInShadedArea(x, y);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            if (res)
            {
                Console.WriteLine("Точка находится в заштрихованой области");
            }
            else
            {
                Console.WriteLine("Точка не находится в заштрихованой области");
            }
            Console.ReadKey();
        }
    }
}