using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task1.V11.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task1.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);
            FileInfo fileInfo = new FileInfo(path);

            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);

            string[] lines = File.ReadAllLines(path);

            Assert.AreEqual(11, lines.Length);
            StringAssert.Contains(lines[0], "-5");
        }
    }
}
