using tyuiu.cources.programming.interfaces.Sprint1;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Tyuiu.KonevkaAS.Sprint1.Task7.V12.Lib
{
    public class DataService : ISprint1Task7V12
    {
        public double Calculate(double x, double y)
        {
            double z = Math.Pow(((x + 1) / (x - 1)), x) + (18 * x * Math.Pow(y, 2));
            z = Math.Round(z, 3);
            return z;
        }
    }
}
