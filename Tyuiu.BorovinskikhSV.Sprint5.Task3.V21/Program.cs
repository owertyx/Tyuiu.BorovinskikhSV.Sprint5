using Tyuiu.BorovinskikhSV.Sprint5.Task3.V21.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task3.V21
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

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 21";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Работа с бинарными файлами");
            Line("Задание #3");
            Line("Вариант #21");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дано выражение y(x) = (x^2 + 1) / sqrt(4x^2 - 3).");
            Line("Вычислить его значение при x = 3, результат сохранить");
            Line("в бинарный файл OutPutFileTask3.bin и вывести на консоль.");
            Line("Округлить до трёх знаков после запятой.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            int x = 3;
            Console.WriteLine("x = " + x);

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            string path = ds.SaveToFileTextData(x);

            double y;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                y = reader.ReadDouble();
            }

            Console.WriteLine("Файл OutPutFileTask3.bin сохранён по пути:");
            Console.WriteLine(path);
            Console.WriteLine("Значение y = " + y);
            Console.ReadKey();
        }
    }
}
