using Tyuiu.BorovinskikhSV.Sprint5.Task1.V27.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task1.V27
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

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 27";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Работа с текстовыми файлами");
            Line("Задание #1");
            Line("Вариант #27");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дана функция F(x) = (3x - 1.5) / (sin(x) - 3 + x) + 2.");
            Line("Произвести табулирование f(x) на диапазоне [-5; 5] с шагом 1.");
            Line("При делении на ноль вернуть 0. Результат сохранить в файл");
            Line("OutPutFileTask1.txt и вывести на консоль в таблицу.");
            Line("Значения округлить до двух знаков после запятой.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine("Начало диапазона: " + startValue);
            Console.WriteLine("Конец диапазона: " + stopValue);

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            string path = ds.SaveToFileTextData(startValue, stopValue);
            string[] values = File.ReadAllLines(path);

            Console.WriteLine("+----------+------------+");
            Console.WriteLine("|    X     |    F(x)    |");
            Console.WriteLine("+----------+------------+");
            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine("| " + (startValue + i).ToString().PadLeft(8) + " | " + values[i].PadLeft(10) + " |");
            }
            Console.WriteLine("+----------+------------+");

            Console.WriteLine("Файл сохранён по пути:");
            Console.WriteLine(path);
            Console.ReadKey();
        }
    }
}
