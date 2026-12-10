
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Biblioteksystem
{
    internal class App
    {
        Library library = new Library();
        public void Run()
        {
            Console.WriteLine("Welkommen til ditt bibliotek!");

            while (true)
            {
                Console.WriteLine("\nHva har du lyst til å gjøre?");
                Console.WriteLine("  1. Se hele biblioteket");
                Console.WriteLine("  2. Søk etter bok");
                Console.WriteLine("  4. Legg til bok");
                Console.WriteLine("  5. Avslutt");
                var choice = Console.ReadLine();
                if (choice == "5") System.Environment.Exit(0);
                else ChooseAction(choice);
            }
        }
        public void ChooseAction(string choice)
        {
            switch (choice)
            {
                case "1":
                    Console.Clear();
                    library.ShowAllBooks();
                    break;
                case "2":
                    Console.Clear();
                    Console.WriteLine("\nVil du søke etter tittle, forfatter eller utgivelsesår?");
                    Console.WriteLine("  1. Tittel");
                    Console.WriteLine("  2. Forfatter");
                    Console.WriteLine("  3. Utgivelsesår");
                    var filter = Console.ReadLine();
                    if (filter != "1" and "2" || "3");
                    library.SearchBook(filter);
                    break;
                case "3":
                    break;
                case "4":
                    break;
                default:
                    break;
            }

        }
    }
}
