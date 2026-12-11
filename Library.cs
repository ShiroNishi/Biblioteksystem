using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Biblioteksystem
{
    internal class Library
    {
        List<Book> books = new List<Book>();

        public Library()
        {
            Data();
        }

        public void AddBook(Book book)
        {
            books.Add(book);
        }
        public void Data()
        {
            books.Add(new Book("Mistborn", "Brandon Sanderson", 2006));
            books.Add(new Book("A Song of Ice and Fire", "George R.R. Martin", 2996));
            books.Add(new Book("The Murders at Fleat House", "Lucinda Riley", 2022));
            books.Add(new Book("The Wheel of Time", "Robert Jordan", 1990));
            books.Add(new Book("Yumi and the Nightmare Painter", "Brandon Sanderson", 2023));
        }
        
        public void ShowAllBooks()
        {
            foreach (Book book in books)
            {
                book.PrintInfo();
            }
        }

        public void SearchBook(string? filter)
        {
            Console.WriteLine("\nSkriv søketekst:");
            var search = Console.ReadLine();
            if (filter == "1")
            {
                foreach (Book book in books)
                {
                    if (book.Title.Contains(search))
                    {
                        book.PrintInfo();
                    }
                }
            }
            else if (filter == "2")
            {
                foreach (Book book in books)
                {
                    if (book.Author.Contains(search))
                    {
                        book.PrintInfo();
                    }
                }
            }
            else if (filter == "3")
            {
                foreach (Book book in books)
                {
                    if (Convert.ToString(book.Year).Contains(search))
                    {
                        book.PrintInfo();
                    }
                }
            }
        }
        
    }
}
