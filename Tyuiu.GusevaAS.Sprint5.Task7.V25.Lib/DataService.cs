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

            string result = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {

                    string cleanedLine = Regex.Replace(line, @"\b[a-zA-Z]+\b", "");
                    cleanedLine = Regex.Replace(cleanedLine, @"\s+", " ");
                    cleanedLine = Regex.Replace(cleanedLine, @"\s+([.,!?])", "$1");

                    result += cleanedLine.Trim() + Environment.NewLine;
                }
            }

            File.WriteAllText(pathSaveFile, result.Trim());
            return pathSaveFile;
        }
    }
}