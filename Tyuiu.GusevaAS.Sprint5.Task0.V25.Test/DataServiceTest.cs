using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task0.V25.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task0.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);
            Assert.IsTrue(File.Exists(path));
            string result = File.ReadAllText(path);
            Assert.AreEqual("9,037", result);
        }
    }
}
