using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task1.V27.Lib
{
    public class DataService : ISprint5Task1V27
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            string str = "";

            for (int x = startValue; x <= stopValue; x++)
            {
                double den = Math.Sin(x) - 3 + x;
                double y;

                if (den == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (3 * x - 1.5) / den + 2;
                }

                y = Math.Round(y, 2);

                str += y.ToString();
                if (x != stopValue)
                {
                    str += Environment.NewLine;
                }
            }

            File.WriteAllText(path, str);

            return path;
        }
    }
}
