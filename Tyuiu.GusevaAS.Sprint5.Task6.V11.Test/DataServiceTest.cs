using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task6.V11.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task6.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task6.V11.Lib\bin\Debug\net8.0\InPutDataFileTask6V11.txt";

            int res = ds.LoadFromDataFile(path);
            int wait = 3;

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task6.V11.Lib\bin\Debug\net8.0\InPutDataFileTask6V11.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}