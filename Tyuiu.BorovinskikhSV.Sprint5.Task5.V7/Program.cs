using Tyuiu.BorovinskikhSV.Sprint5.Task5.V7.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task5.V7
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

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 7";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Чтение данных из файла");
            Line("Задание #5");
            Line("Вариант #7");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дан файл C:\\DataSprint5\\InPutDataFileTask5V7.txt, в котором");
            Line("есть набор целых значений. Найти факториал первого целого");
            Line("числа в файле. Результат вывести на консоль.");
            Line("У вещественных значений округлить до трёх знаков после запятой.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            string path = @"C:\DataSprint5\InPutDataFileTask5V7.txt";

            Console.WriteLine("Путь к файлу: " + path);
            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Факториал первого целого числа = " + res);
            Console.ReadKey();
        }
    }
}
