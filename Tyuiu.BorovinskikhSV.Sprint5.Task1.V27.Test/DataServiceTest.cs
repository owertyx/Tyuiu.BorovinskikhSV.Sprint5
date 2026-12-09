using Tyuiu.BorovinskikhSV.Sprint5.Task1.V27.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task1.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);
            string res = File.ReadAllText(path);

            double[] expected = { 4.34, 4.16, 3.71, 3.27, 2.93, 2.5, 0.71, -47.61, 55.15, 45.17, 14.97 };
            string wait = "";
            for (int i = 0; i < expected.Length; i++)
            {
                wait += expected[i].ToString();
                if (i != expected.Length - 1)
                {
                    wait += Environment.NewLine;
                }
            }

            Assert.IsTrue(File.Exists(path));
            Assert.AreEqual(wait, res);

        }
    }
}
