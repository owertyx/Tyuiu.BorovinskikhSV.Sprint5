using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task4.V21.Lib
{
    public class DataService : ISprint5Task4V21
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            strX = strX.Replace('.', ',');

            double x = Convert.ToDouble(strX);

            double y = Math.Pow(x, 3) * Math.Cos(x) + 2 * x;
            y = Math.Round(y, 3);

            return y;

        }
    }
}
