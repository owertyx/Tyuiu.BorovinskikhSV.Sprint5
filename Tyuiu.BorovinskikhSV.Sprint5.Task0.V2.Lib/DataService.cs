using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task0.V2.Lib
{
    public class DataService : ISprint5Task0V2
    {
        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            double y = Math.Exp(x) / x;
            y = Math.Round(y, 3);

            File.AppendAllText(path, y.ToString());

            return path;

        }
    }
}
