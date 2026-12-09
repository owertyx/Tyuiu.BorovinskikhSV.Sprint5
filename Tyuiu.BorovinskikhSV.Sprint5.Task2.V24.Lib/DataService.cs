using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task2.V24.Lib
{
    public class DataService : ISprint5Task2V24
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int value = matrix[i, j];

                    if (value > 0)
                    {
                        value = 1;
                    }
                    else if (value < 0)
                    {
                        value = 0;
                    }

                    str += value;

                    if (j != columns - 1)
                    {
                        str += ";";
                    }
                }

                if (i != rows - 1)
                {
                    str += Environment.NewLine;
                }
            }

            File.WriteAllText(path, str);

            return path;
        }
    }
}
