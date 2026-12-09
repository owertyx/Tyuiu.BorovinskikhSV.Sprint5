using Tyuiu.BorovinskikhSV.Sprint5.Task5.V7.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task5.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V7Test.txt");
            File.WriteAllText(path, "2,5 5 3 8");

            double res = ds.LoadFromDataFile(path);
            double wait = 120; // 5!

            Assert.AreEqual(wait, res);
        }
    }
}
