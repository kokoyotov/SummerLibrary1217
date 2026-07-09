using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SummerLibrary1217
{
    public class Display
    {
        public static void Menu()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== Моля изберете ===");
            Console.ResetColor();

            Console.WriteLine("[1] Добави нова книга");
            Console.WriteLine("[2] Търсене по точно заглавие (Заемане/Връщане)");
            Console.WriteLine("[3] Справка (по автор или жанр)");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[4] Изход");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.Write("Вашият избор: ");
            Console.ResetColor();

            int choose;
            if (!int.TryParse(Console.ReadLine(), out choose)) choose = 0;

            switch (choose)
            {
                case 1:
                    Book.AddNewBook();
                    break;
                case 2:
                    Book.SearchAndManageBook();
                    break;
                case 3:
                    Book.ShowReports();
                    break;
                case 4:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Невалиден избор!");
                    break;
            }


            Menu();
        }
    }
}
