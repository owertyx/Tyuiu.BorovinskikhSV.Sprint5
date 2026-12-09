using Tyuiu.BorovinskikhSV.Sprint5.Task0.V2.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task0.V2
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

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 2";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Работа с текстовыми файлами");
            Line("Задание #0");
            Line("Вариант #2");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дано выражение y = e^x / x. Вычислить его значение при x = 3,");
            Line("результат сохранить в текстовый файл OutPutFileTask0.txt");
            Line("и вывести на консоль. Округлить до трёх знаков после запятой.");
            Line("");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            int x = 3;
            Console.WriteLine("x = " + x);

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            string path = ds.SaveToFileTextData(x);

            Console.WriteLine("Файл OutPutFileTask0.txt сохранён по пути:");
            Console.WriteLine(path);
            Console.WriteLine("Значение y = " + File.ReadAllText(path));
            Console.ReadKey();
        }
    }
}
