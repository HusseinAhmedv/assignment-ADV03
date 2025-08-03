
using System;
using System.Collections.Generic;

namespace AdvancedAssignment03
{
    #region Question 1
    public class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public Book(string title, string isbn, DateTime pubDate)
        {
            Title = title;
            ISBN = isbn;
            PublicationDate = pubDate;
        }
    }
    #endregion

    #region Question 2
    public class BookFunctions
    {
        public string GetTitle(Book b)
        {
            return b.Title;
        }

        public string GetISBN(Book b)
        {
            return b.ISBN;
        }

        public DateTime GetPublicationDate(Book b)
        {
            return b.PublicationDate;
        }
    }
    #endregion

    #region Question 3
    public delegate string BookStringDelegate(Book b);
    public delegate DateTime BookDateDelegate(Book b);
    #endregion

    #region Question 4
    public class Processor
    {
        public static void ProcessBooks(List<Book> books, BookStringDelegate stringFunc)
        {
            foreach (var book in books)
            {
                Console.WriteLine(stringFunc(book));
            }
        }

        public static void ProcessBooks(List<Book> books, BookDateDelegate dateFunc)
        {
            foreach (var book in books)
            {
                Console.WriteLine(dateFunc(book));
            }
        }

        internal static void ProcessBooks(List<Book> books, Func<Book, string> func)
        {
            throw new NotImplementedException();
        }
    }
    #endregion

    #region Question 5
    class Program
    {
        static void Main(string[] args)
        {
            var books = new List<Book>
            {
                new Book("C# Basics", "123-456", new DateTime(2020, 1, 1)),
                new Book("Advanced C#", "789-101", new DateTime(2021, 6, 15))
            };

            var bookFunctions = new BookFunctions();

          
            Console.WriteLine("User Defined Delegate - GetTitle:");
            Processor.ProcessBooks(books, new BookStringDelegate(bookFunctions.GetTitle));

            
            Console.WriteLine("Built-in Delegate Func - GetTitle:");
            Processor.ProcessBooks(books, new Func<Book, string>(bookFunctions.GetTitle));

          
            Console.WriteLine("Anonymous Method - GetISBN:");
            NewMethod(books);

            
            Console.WriteLine("Lambda Expression - GetPublicationDate:");
            Processor.ProcessBooks(books, b => b.PublicationDate);
        }

        private static void NewMethod(List<Book> books)
        {
            NewMethod1(books);

            static void NewMethod1(List<Book> books) => Processor.ProcessBooks(books, static delegate (Book b) { return b.ISBN; });
        }
    }
    #endregion
}
