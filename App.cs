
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
                Console.WriteLine("  3. Legg til bok");
                Console.WriteLine("  4. Fjern bok");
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
                    Console.WriteLine("\nVil du søke etter tittel, forfatter eller utgivelsesår?");
                    Console.WriteLine("  1. Tittel");
                    Console.WriteLine("  2. Forfatter");
                    Console.WriteLine("  3. Utgivelsesår");
                    var filter = Console.ReadLine();
                    if (filter is not "1" or "2" or "3")
                    {
                        Console.Clear();
                        return;
                    }
                    library.SearchBook(filter);
                    break;
                case "3":
                    AddBook();
                    break;
                case "4":

                    break;
                default:
                    Console.Clear();
                    return;
            }
            Console.WriteLine("\nTrykk på en tast for å gå tilbake til hovedmenyen");
            Console.ReadKey();
            Console.Clear();
        }

        public void AddBook()
        {
            Console.WriteLine("\nHvilken bok vil du legge til?");
            Console.WriteLine("Skriv tittel:");
            var name = Console.ReadLine();
            Console.WriteLine("\nSkriv forfatter:");
            var author = Console.ReadLine();
            Console.WriteLine("\nSkriv utgivelsesår:");
            var year = Console.ReadLine();
            try
            {
                int yearInt = Convert.ToInt16(year);
                library.AddBook(new Book(name, author, yearInt));
                Console.WriteLine("Boken er lagt til i biblioteket");
            }
            catch 
            {
                Console.WriteLine("Utgivelsesår må være et heltall");
                AddBook();
            }
            
        }
    }
}
