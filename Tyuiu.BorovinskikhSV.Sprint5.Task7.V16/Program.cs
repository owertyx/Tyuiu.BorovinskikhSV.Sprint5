using Tyuiu.BorovinskikhSV.Sprint5.Task7.V16.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task7.V16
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

            Console.Title = "Спринт #5 | Выполнил: Боровинских С. В. | Вариант 16";
            Console.WriteLine(new string('*', 75));
            Line("Спринт #5");
            Line("Тема: Чтение и сохранение данных в файл");
            Line("Задание #7");
            Line("Вариант #16");
            Line("Выполнил: Боровинских С. В. | СМАРТб-26-1");
            Console.WriteLine(new string('*', 75));
            Line("УСЛОВИЕ:");
            Line("Дан файл C:\\DataSprint5\\InPutDataFileTask7V16.txt, в котором");
            Line("есть набор символьных данных. Заменить все слова длиной");
            Line("2 символа на слово \"XY\". Полученный результат сохранить");
            Line("в файл OutPutDataFileTask7V16.txt.");
            Console.WriteLine(new string('*', 75));
            Line("ИСХОДНЫЕ ДАННЫЕ:");
            Console.WriteLine(new string('*', 75));

            string path = @"C:\DataSprint5\InPutDataFileTask7V16.txt";

            Console.WriteLine("Путь к файлу: " + path);
            Console.WriteLine("Данные из файла:");
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine(new string('*', 75));
            Line("РЕЗУЛЬТАТ:");
            Console.WriteLine(new string('*', 75));

            string pathSaveFile = ds.LoadDataAndSave(path);

            Console.WriteLine("Файл OutPutDataFileTask7V16.txt сохранён по пути:");
            Console.WriteLine(pathSaveFile);
            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(File.ReadAllText(pathSaveFile));
            Console.ReadKey();
        }
    }
}
