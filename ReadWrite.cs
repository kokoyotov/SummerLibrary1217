using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SummerLibrary1217
{
    public class ReadWrite
    {
        static string filePath = @"..\..\DataLibrary.txt";


        public static List<Book> ReadBooks()
        {
            List<Book> books = new List<Book>();

            if (!File.Exists(filePath))
            {
                
                string antetka = "ID;Title;Author;Year;Genre;Count;AvbCounter";
                File.WriteAllLines(filePath, new string[] { antetka });
                return books;
            }

            string[] lines = File.ReadAllLines(filePath);

           
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');

                if (parts.Length == 7)
                {
                    string id = parts[0];
                    string title = parts[1];
                    string author = parts[2];
                    int year = int.Parse(parts[3]);
                    string genre = parts[4];
                    int count = int.Parse(parts[5]);
                    int avbCounter = int.Parse(parts[6]);

                    Book book = new Book(id, title, author, year, genre, count, avbCounter);
                    books.Add(book);
                }
            }

            return books;
        }

        
        public static void UpdateBookFile()
        {
            string antetka = "ID;Title;Author;Year;Genre;Count;AvbCounter";
            List<string> lines = new List<string>();
            lines.Add(antetka);

            foreach (Book b in Book.MyBooks)
            {
                string info = b.BookInfoAsCSV(); 
                lines.Add(info);
            }

            File.WriteAllLines(filePath, lines);
        }
    }
}

