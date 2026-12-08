using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task4.V17.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task4.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task4.V17.Lib\bin\Debug\net8.0\InPutDataFileTask4V17.txt";

            File.WriteAllText(path, "4.68");

            double res = ds.LoadFromDataFile(path);
            double wait = 22.044;

            Assert.AreEqual(wait, res);
        }
    }
}
