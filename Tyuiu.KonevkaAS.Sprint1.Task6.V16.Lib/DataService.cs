using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.KonevkaAS.Sprint1.Task6.V16.Lib
{
    public class DataService : ISprint1Task6V16
    {
        public bool CheckSpecSymbols(string value)
        {
            bool hasExclamation = value.Contains("!");
            bool hasQuestion = value.Contains("?");

            if (hasExclamation && hasQuestion)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
