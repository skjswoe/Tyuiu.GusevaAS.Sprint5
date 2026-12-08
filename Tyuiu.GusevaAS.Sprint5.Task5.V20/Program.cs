using System;
using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task5.V20.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task5.V20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнила: Гусева А. С. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #20                                                             *");
            Console.WriteLine("* Выполнила: Гусева Алиса Степановна | РППб-26-1                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Прочитать файл, найти среднее арифметическое всех целых чисел,          *");
            Console.WriteLine("* которые попадают в промежуток от -10 до 10.                             *");
            Console.WriteLine("* Округлить до 3 знаков после запятой.                                    *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task5.V20.Lib\bin\Debug\net8.0\InPutDataFileTask5V20.txt";

            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine("Среднее арифметическое = " + res);

            Console.ReadLine();
        }
    }
}