using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task2.V1.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task2.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[3, 3] {
                { 6, 9, 4 },
                { 7, 2, 4 },
                { 4, 8, 3 }
            };

            string path = ds.SaveToFileTextData(mtrx);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);

            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual("6;0;4", lines[0]);
        }
    }
}
