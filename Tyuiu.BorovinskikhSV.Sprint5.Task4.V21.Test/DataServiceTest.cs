using Tyuiu.BorovinskikhSV.Sprint5.Task4.V21.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task4.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V21Test.txt");
            File.WriteAllText(path, "2,5");

            double res = ds.LoadFromDataFile(path);

            double x = 2.5;
            double wait = Math.Round(Math.Pow(x, 3) * Math.Cos(x) + 2 * x, 3);

            Assert.AreEqual(wait, res);
        }
    }
}
