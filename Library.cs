using System;
using System.Collections.Generic;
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
        public void Data()
        {
            books.Add(new Book("Mistborn", "Brandon Sanderson", 2006));
            books.Add(new Book("A Song of Ice and Fire", "George R.R. Martin", 2996));
            books.Add(new Book("The Murders at Fleat House", "Lucinda Riley", 2022));
            books.Add(new Book("The Wheel of Time", "Robert Jordan", 1990));
            books.Add(new Book("Yumi and the Nightmare Painter", "Brandon Sanderson", 2023));
        }
    }
}
