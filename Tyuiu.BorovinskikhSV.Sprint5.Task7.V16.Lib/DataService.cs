using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task7.V16.Lib
{
    public class DataService : ISprint5Task7V16
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V16.txt");

            if (File.Exists(pathSaveFile))
            {
                File.Delete(pathSaveFile);
            }

            string text = File.ReadAllText(path);

            // слово из ровно 2 букв (не часть более длинного слова)
            string res = Regex.Replace(text, @"(?<!\p{L})\p{L}{2}(?!\p{L})", "XY");

            File.WriteAllText(pathSaveFile, res);

            return pathSaveFile;
        }
    }
}
