using System.Globalization;
using System.IO;
using System.Text;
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
                    double number = Convert.ToDouble(line);

                    if (number == Math.Floor(number) && number >= -10 && number <= 10)
                    {
                        sum += number;
                        count++;
                    }
                }
            }

            if (count == 0) return 0;

            return Math.Round(sum / count, 3);
        }
    }
}
