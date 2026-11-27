using Tyuiu.KonevkaAS.Sprint1.Task6.V16.Lib;
namespace Tyuiu.KonevkaAS.Sprint1.Task6.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #1 | Выполнил: Коневка А. С. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Создание итогового решения по спринту                             *");
            Console.WriteLine("*Задание #6                                                               *");
            Console.WriteLine("*Вариант #16                                                              *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("*Написать программу: пользователь вводит текст. Проверить, что в строке"    );
            Console.WriteLine("есть восклицание (!) и вопрос (?)"                                          );
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите строку");
            string s = Console.ReadLine();
            bool res = ds.CheckSpecSymbols(s);


            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            if (res)
            {
                Console.WriteLine("В строке есть ?!");
            }
            else
            {
                Console.WriteLine("В строке нет ?!");
            }

        }
    }
}
