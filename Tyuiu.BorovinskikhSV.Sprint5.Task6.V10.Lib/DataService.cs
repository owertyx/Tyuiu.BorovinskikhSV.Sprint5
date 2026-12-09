using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task6.V10.Lib
{
    public class DataService : ISprint5Task6V10
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] words = text.Split(
                new char[] { ' ', '\t', '\r', '\n', ',', '.', ';', ':', '!', '?', '-', '(', ')', '"' },
                StringSplitOptions.RemoveEmptyEntries);

            int res = 0;

            foreach (string word in words)
            {
                if (word.Length == 4)
                {
                    res++;
                }
            }

            return res;
        }
    }
}
