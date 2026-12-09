using Tyuiu.BorovinskikhSV.Sprint5.Task4.V21.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task4.V21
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
            Line("Тема: Чтение данных из файла");
            Line("Задание #4");
            Line("Вариант #21");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дан файл C:\\DataSprint5\\InPutDataFileTask4V0.txt, в котором");
            Line("есть вещественное значение. Прочитать значение из файла и");
            Line("подставить вместо X в формулу y = x^3 * cos(x) + 2x.");
            Line("Результат округлить до трёх знаков после запятой");
            Line("и вывести на консоль.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            string path = @"C:\DataSprint5\InPutDataFileTask4V0.txt";

            Console.WriteLine("Путь к файлу: " + path);
            Console.WriteLine("Значение из файла: " + File.ReadAllText(path).Trim());

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("y = " + res);
            Console.ReadKey();
        }
    }
}
