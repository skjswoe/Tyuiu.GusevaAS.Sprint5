using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GusevaAS.Sprint5.Task7.V25.Lib;

namespace Tyuiu.GusevaAS.Sprint5.Task7.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint5\Tyuiu.GusevaAS.Sprint5.Task7.V25.Lib\bin\Debug\net8.0\InPutDataFileTask7V25.txt";

            string pathSaveFile = ds.LoadDataAndSave(path);

            FileInfo fileInfo = new FileInfo(pathSaveFile);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}