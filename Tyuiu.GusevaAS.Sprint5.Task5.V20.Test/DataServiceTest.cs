using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task5.V20.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task5.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task5.V20.Lib\bin\Debug\net8.0\InPutDataFileTask5V20.txt";
            
            File.WriteAllText(path, "5\n2.5\n15\n-3");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
