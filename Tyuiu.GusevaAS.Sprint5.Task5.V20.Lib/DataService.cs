using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GusevaAS.Sprint5.Task5.V20.Lib
{
    public class DataService : ISprint5Task5V20
    {
        public double LoadFromDataFile(string path)
        {
            double sum = 0;
            int count = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');

                    foreach (string part in parts)
                    {
                        if (string.IsNullOrWhiteSpace(part)) continue;

                        double number = Convert.ToDouble(part.Replace('.', ','));

                        if (number == Math.Floor(number) && number >= -10 && number <= 10)
                        {
                            sum += number;
                            count++;
                        }
                    }
                }
            }

            if (count == 0) return 0;

            return Math.Round(sum / count, 3);
        }
    }
}