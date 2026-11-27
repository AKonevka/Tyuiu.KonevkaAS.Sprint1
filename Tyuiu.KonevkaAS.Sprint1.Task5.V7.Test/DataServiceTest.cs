using Tyuiu.KonevkaAS.Sprint1.Task5.V7.Lib;
namespace Tyuiu.KonevkaAS.Sprint1.Task5.V7.Test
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
            double x = 30.1;
            int res = ds.AngleToHoursMinutes(x);
            Assert.AreEqual(1, res);
            
        }
    }
}