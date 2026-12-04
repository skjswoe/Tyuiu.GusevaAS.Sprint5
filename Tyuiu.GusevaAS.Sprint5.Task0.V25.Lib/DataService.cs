using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GusevaAS.Sprint5.Task0.V25.Lib
{
    public class DataService : ISprint5Task0V25
    {
        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");

            FileInfo fileInfo = new FileInfo(path);

            double numerator = 3 * Math.Pow(x, 4) + 1;
            double denominator = Math.Pow(x, 3);
            double y = numerator / denominator;
            y = Math.Round(y, 3);

            File.WriteAllText(path, Convert.ToString(y));

            return path;
        }
    }
}
