using Tyuiu.BorovinskikhSV.Sprint5.Task6.V10.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task6.V10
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

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 10";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Чтение данных из файла");
            Line("Задание #6");
            Line("Вариант #10");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дан файл C:\\DataSprint5\\InPutDataFileTask6V10.txt, в котором");
            Line("есть набор символьных данных. Найти количество слов");
            Line("длиной четыре символа в заданной строке.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            string path = @"C:\DataSprint5\InPutDataFileTask6V10.txt";

            Console.WriteLine("Путь к файлу: " + path);
            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            int res = ds.LoadFromDataFile(path);

            Console.WriteLine("Количество слов длиной четыре символа = " + res);
            Console.ReadKey();
        }
    }
}
