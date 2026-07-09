using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SummerLibrary1217
{
    public class Book
    {
        public static List<Book> MyBooks = new List<Book>();

        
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
    }
}
