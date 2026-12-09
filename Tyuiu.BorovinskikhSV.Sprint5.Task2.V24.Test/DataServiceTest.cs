using Tyuiu.BorovinskikhSV.Sprint5.Task2.V24.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task2.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3]
            {
                {  6,  0, 6 },
                { -1, -8, 7 },
                {  5,  1, 0 }
            };

            string path = ds.SaveToFileTextData(matrix);
            string res = File.ReadAllText(path);

            string wait = "1;0;1" + Environment.NewLine +
                          "0;0;1" + Environment.NewLine +
                          "1;1;0";

            Assert.IsTrue(File.Exists(path));
            Assert.AreEqual(wait, res);
        }
    }
}
