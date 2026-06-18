using System;
using Tyuiu.BogunovaEV.Sprint2.Task6.V12.Lib;
namespace Tyuiu.BogunovaEV.Sprint2.Task6.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнила: Богунова Ева Валерьевна | ПКТб-25-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("*                                  Спринт #2                              *");
            Console.WriteLine("* Тема: <Опрации сравнения>                                                *");
            Console.WriteLine("* Задание #7                                                               *");
            Console.WriteLine("* Вариант #12                                                              *");
            Console.WriteLine("* Выполнила: Богунова Ева Валерьевна | ПКТб-25-1                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Условие:                                                                 *");
            Console.WriteLine("*      Написать программу, которая отвечает всем требованиям задания.     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Исходные данные:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.Write("Введите год (g): ");
            int g = int.Parse(Console.ReadLine());

            Console.Write("Введите месяц (m): ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Введите число (n): ");
            int n = int.Parse(Console.ReadLine());





            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:                                                                *");
            Console.WriteLine("***************************************************************************");

            // Вычисление предыдущего дня


            Console.WriteLine($"Предыдущий день: {ds.FindDateOfPreviousDay(g, m, n)}");

            Console.ReadKey();
        }
    }
}