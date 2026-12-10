using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteksystem
{
    internal class Book
    {
        public string Title;
        public string Author;
        public int Year;

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"\nTittel: {Title}");
            Console.WriteLine($"Forfatter: {Author}");
            Console.WriteLine($"Utgivelsesår: {Year}");

        }
    }
}
