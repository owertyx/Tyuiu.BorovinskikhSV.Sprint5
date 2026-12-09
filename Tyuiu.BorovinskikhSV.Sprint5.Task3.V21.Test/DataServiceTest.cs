using Tyuiu.BorovinskikhSV.Sprint5.Task3.V21.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task3.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            double res;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                res = reader.ReadDouble();
            }

            double wait = 1.741;

            Assert.IsTrue(File.Exists(path));
            Assert.AreEqual(wait, res);
        }
    }
}
