using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GusevaAS.Sprint5.Task1.V11.Lib
{
    public class DataService : ISprint5Task1V11
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            StringBuilder sb = new StringBuilder();

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x - 1;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    double numerator = Math.Sin(x) - 2 * x;
                    y = (numerator / denominator) + Math.Sin(x) - 3 * x + 2;
                }

                y = Math.Round(y, 2);

                sb.AppendLine($"{x}\t{y}");
            }
            File.WriteAllText(path, sb.ToString());
            return path;
        }
    }
}
