using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SummerLibrary1217
{
    public class Book
    {
        public static List<Book> MyBooks = new List<Book>(); //test directen edit

        
        public string ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public int Count { get; set; }
        public int AvbCounter { get; set; }

        public Book(string id, string title, string author, int year, string genre, int count, int avbCounter)
        {
            ID = id;
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
            Count = count;
            AvbCounter = avbCounter;
        }

        public static void AddNewBook()
        {
            Console.Write("Въведете ID: "); string id = Console.ReadLine();
            Console.Write("Въведете Заглавие: "); string title = Console.ReadLine();
            Console.Write("Въведете Автор: "); string author = Console.ReadLine();
            Console.Write("Въведете Година на издаване: "); int year = int.Parse(Console.ReadLine());
            Console.Write("Въведете Жанр: "); string genre = Console.ReadLine();
            Console.Write("Въведете Брой копия: "); int count = int.Parse(Console.ReadLine());

           
            Book newBook = new Book(id, title, author, year, genre, count, count);
            MyBooks.Add(newBook);

            
            ReadWrite.UpdateBookFile();
            Console.WriteLine("Книгата е добавена успешно!");
        }
        public static void SearchAndManageBook()
        {
            Console.Write("Въведете точно заглавие за търсене: ");
            string searchTitle = Console.ReadLine();

          
            Book foundBook = MyBooks.FirstOrDefault(b => b.Title.Equals(searchTitle, StringComparison.OrdinalIgnoreCase));

            if (foundBook == null)
            {
                Console.WriteLine("Книгата не присъства в каталога на библиотеката.");
                return;
            }

           
            Console.WriteLine($"\nНамерена книга: {foundBook.Title} от {foundBook.Author}");
            Console.WriteLine($"Наличност: {foundBook.AvbCounter} от общо {foundBook.Count}");
            Console.WriteLine("Изберете действие:");
            Console.WriteLine("[1] Заемане на книгата");
            Console.WriteLine("[2] Връщане на книгата");
            Console.WriteLine("[3] Само справка (изход)");
            Console.Write("Вашият избор: ");

            string action = Console.ReadLine();

            if (action == "1")
            {
                if (foundBook.AvbCounter > 0)
                {
                    foundBook.AvbCounter--;
                    ReadWrite.UpdateBookFile();
                    Console.WriteLine("Успешно заемане! Приятно четене.");
                }
                else
                {
                    Console.WriteLine("Няма налични бройки в момента.");
                }
            }
            else if (action == "2")
            {
                if (foundBook.AvbCounter < foundBook.Count)
                {
                    foundBook.AvbCounter++;
                    ReadWrite.UpdateBookFile();
                    Console.WriteLine("Книгата е върната успешно!");
                }
                else
                {
                    Console.WriteLine("Всички бройки от тази книга вече са в библиотеката!");
                }
            }
        }
        public static void ShowReports()
        {
            Console.WriteLine("Изберете вид справка:");
            Console.WriteLine("[1] По зададен автор");
            Console.WriteLine("[2] По зададен жанр");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            List<Book> result = new List<Book>();

            if (choice == "1")
            {
                Console.Write("Въведете автор: ");
                string author = Console.ReadLine();
                result = MyBooks.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            else if (choice == "2")
            {
                Console.Write("Въведете жанр: ");
                string genre = Console.ReadLine();
                result = MyBooks.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            
            if (result.Count == 0)
            {
                Console.WriteLine("Няма намерени книги по този критерий.");
            }
            else
            {
                Console.WriteLine("\n" + "Заглавие".PadRight(20) + "Автор".PadRight(20) + "Наличност");
                Console.WriteLine(new string('-', 55));
                foreach (var b in result)
                {
                    Console.WriteLine($"{b.Title.PadRight(20)}{b.Author.PadRight(20)}{b.AvbCounter}/{b.Count}");
                }
            }
        }
        public string BookInfoAsCSV() 
        {
            return $"{ID};{Title};{Author};{Year};{Genre};{Count};{AvbCounter}";
        }
    }
}
