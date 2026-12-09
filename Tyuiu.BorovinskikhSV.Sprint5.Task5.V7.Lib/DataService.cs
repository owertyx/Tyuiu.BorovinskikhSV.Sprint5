using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task5.V7.Lib
{
    public class DataService : ISprint5Task5V7
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] parts = text.Split(new char[] { ' ', ';', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int number = 0;
            bool found = false;

            foreach (string part in parts)
            {
                if (int.TryParse(part, out number))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                return 0;
            }

            double res = 1;
            for (int i = 2; i <= number; i++)
            {
                res *= i;
            }

            return Math.Round(res, 3);
        }
    }
}
