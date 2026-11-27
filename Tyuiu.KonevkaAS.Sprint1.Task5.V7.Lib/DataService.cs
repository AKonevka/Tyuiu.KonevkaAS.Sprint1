using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.KonevkaAS.Sprint1.Task5.V7.Lib
{
    public class DataService : ISprint1Task5V7
    {
        public int AngleToHoursMinutes(double f)
        {
            if (f > 0 && f < 360)
            {
                int h = (int)(f / 30);
                return h;
            } else
            {

                return 0;
            }
               
        }
    }
}
