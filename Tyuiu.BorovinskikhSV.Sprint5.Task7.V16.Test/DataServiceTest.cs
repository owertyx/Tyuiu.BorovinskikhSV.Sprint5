using Tyuiu.BorovinskikhSV.Sprint5.Task7.V16.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task7.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();

            string pathIn = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V16Test.txt");
            File.WriteAllText(pathIn, "Мы идем в лес по грибы");

            string pathOut = ds.LoadDataAndSave(pathIn);
            string res = File.ReadAllText(pathOut);

            string wait = "XY идем в лес XY грибы";

            Assert.IsTrue(File.Exists(pathOut));
            Assert.AreEqual(wait, res);

        }
    }
}
