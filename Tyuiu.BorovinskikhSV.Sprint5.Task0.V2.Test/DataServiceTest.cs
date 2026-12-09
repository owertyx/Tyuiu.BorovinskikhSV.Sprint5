using Tyuiu.BorovinskikhSV.Sprint5.Task0.V2.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task0.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);
            string res = File.ReadAllText(path);

            string wait = 6.695.ToString();

            Assert.AreEqual(wait, res);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
