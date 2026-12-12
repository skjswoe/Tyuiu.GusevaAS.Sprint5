using System;
using System.IO;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GusevaAS.Sprint5.Task7.V25.Lib
{
    public class DataService : ISprint5Task7V25
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V25.txt");

            FileInfo fileInfo = new FileInfo(pathSaveFile);
            if (fileInfo.Exists)
            {
                File.Delete(pathSaveFile);
            }

            string text = File.ReadAllText(path);

            string result = Regex.Replace(text, @"[a-zA-Z]+", "");
            result = Regex.Replace(result, @" {2,}", " ");
            result = Regex.Replace(result, @" +\.", ".").Trim();

            File.WriteAllText(pathSaveFile, result);
            return pathSaveFile;
        }
    }
}
