using Tyuiu.KonevkaAS.Sprint1.Task5.V7.Lib;
namespace Tyuiu.KonevkaAS.Sprint1.Task5.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Коневка А. С. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                              *");
            Console.WriteLine("* Тема: Создание итогового решения по спринту                             *");
            Console.WriteLine("*Задание #5                                                              *");
            Console.WriteLine("*Вариант #7                                                               *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("*Определить h – полное количество часов прошедших от начала суток до того"  );
            Console.WriteLine("\"момента (в первой половине дня), когда часовая стрелка повернулась на f"  );
            Console.WriteLine("градусов (0<f<360, f – вещественное число)"                                 );
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите градус от 0 до 360");
            double x = Convert.ToDouble(Console.ReadLine());
            int res = ds.AngleToHoursMinutes(x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(res);
        }
    }
}
