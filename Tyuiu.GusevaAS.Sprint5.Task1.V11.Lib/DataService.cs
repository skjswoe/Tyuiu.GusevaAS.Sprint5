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

            FileInfo fileInfo = new FileInfo(path);

            if (fileInfo.Exists)
            {
                fileInfo.Delete();
            }

            double y;
            string strY;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x - 1;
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
                strY = Convert.ToString(y);

                if (x != stopValue)
                {
                    File.AppendAllText(path, $"{x}\t{strY}" + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(path, $"{x}\t{strY}");
                }
            }

            // 7. Возвращаем путь
            return path;
        }
    }
}
