using Tyuiu.KonevkaAS.Sprint1.Task6.V16.Lib;
namespace Tyuiu.KonevkaAS.Sprint1.Task6.V16.Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            DataService ds = new DataService();
            bool res = ds.CheckSpecSymbols("Уууууу?!");
            Assert.AreEqual(true, res);
        }
    }
}