using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteksystem
{
    internal class Book
    {
        private int _id = 0;
        public string Title { get; private set; }
        public string Author { get; private set; }
        public int Year { get; private set; }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
            _id += 1;
            //Fix id count
        }

        public void PrintInfo()
        {
            Console.WriteLine($"{_id}");
            Console.WriteLine($"\nTittel: {Title}");
            Console.WriteLine($"Forfatter: {Author}");
            Console.WriteLine($"Utgivelsesår: {Year}");

        }
    }
}
