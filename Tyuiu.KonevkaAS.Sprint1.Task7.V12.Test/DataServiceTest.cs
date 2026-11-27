using Tyuiu.KonevkaAS.Sprint1.Task7.V12.Lib;
namespace Tyuiu.KonevkaAS.Sprint1.Task7.V12.Test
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
            double res = ds.Calculate(1.1, 5.2);
            Assert.AreEqual(res, 1);
            
        }
    }
}