using System.Globalization;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GusevaAS.Sprint5.Task4.V17.Lib
{
    public class DataService : ISprint5Task4V17
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();

            strX = strX.Replace(',', '.');

            double x = double.Parse(strX, CultureInfo.InvariantCulture);
            double res = Math.Sin(2.0 / (3.0 * x)) + Math.Pow(x, 2);

            return Math.Round(res, 3);
        }
    }
}
