using Tyuiu.BorovinskikhSV.Sprint5.Task6.V10.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint5.Task6.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V10Test.txt");
            File.WriteAllText(path, "Эта мама мыла раму, пока папа читал книгу.");

            int res = ds.LoadFromDataFile(path);
            int wait = 5; // Эта, мама, мыла, пока

            Assert.AreEqual(wait, res);
        }
    }
}
