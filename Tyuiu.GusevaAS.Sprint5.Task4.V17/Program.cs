using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task4.V17.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task4.V17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнила: Гусева А. С. | РППб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #17                                                             *");
            Console.WriteLine("* Выполнила: Гусева Алиса Степановна | РППб-26-1                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл, в котором есть вещественное значение. Прочитать значение,     *");
            Console.WriteLine("* подставить в формулу y = sin(2/(3x)) + x^2. Вычислить и вывести на      *");
            Console.WriteLine("* консоль. Округлить до трёх знаков.                                      *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task4.V17.Lib\bin\Debug\net8.0\InPutDataFileTask4V17.txt"; ";

            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine("Значение функции = " + res);

            Console.ReadLine();
        }
    }
}
