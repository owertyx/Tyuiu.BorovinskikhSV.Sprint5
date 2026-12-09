using Tyuiu.BorovinskikhSV.Sprint5.Task2.V24.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task2.V24
{
    class Program
    {
        static void Line(string text)
        {
            Console.WriteLine("* " + text.PadRight(71) + " *");
        }

        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 24";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Работа с CSV-файлами");
            Line("Задание #2");
            Line("Вариант #24");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дан двумерный целочисленный массив 3 на 3 элементов,");
            Line("заполненный значениями с клавиатуры.");
            Line("Заменить положительные элементы массива на 1, отрицательные на 0.");
            Line("Результат сохранить в файл OutPutFileTask2.csv и вывести на консоль.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            int rows = 3;
            int columns = 3;
            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int value;
                    while (true)
                    {
                        Console.Write("Введите элемент [" + i + "," + j + "]: ");
                        if (int.TryParse(Console.ReadLine(), out value))
                        {
                            break;
                        }
                        Console.WriteLine("Ошибка! Введите целое число.");
                    }
                    matrix[i, j] = value;
                }
            }

            Console.WriteLine("Исходный массив:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(matrix[i, j].ToString().PadLeft(4));
                }
                Console.WriteLine();
            }

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            string path = ds.SaveToFileTextData(matrix);

            Console.WriteLine("Файл OutPutFileTask2.csv сохранён по пути:");
            Console.WriteLine(path);
            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(File.ReadAllText(path));
            Console.ReadKey();
        }
    }
}
