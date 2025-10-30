using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__3
{
    internal class LibraryEngine
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book b) => books.Add(b);

        public void DisplayBooks()
        {
            Console.WriteLine("Library Books:");
            foreach (var book in books)
                Console.WriteLine(book);
        }

        #region User Defined Delegate
        public void CaseA_UserDefinedDelegate()
        {
            Console.WriteLine("\n(a) User Defined Delegate: Books with price > 40");
            BookFunctions.BookFilter fPtr = delegate (Book b) { return b.Price > 40m; };
            var result = BookFunctions.GetBooksByFilter(books, fPtr);
            result.ForEach(Console.WriteLine);
        }
        #endregion

        #region BCL Delegate Predicate<Book>
        public void CaseB_BCLPredicate()
        {
            Console.WriteLine("\n(b) BCL Delegate: Books published after 2015");
            Predicate<Book> predicate = b => b.PublicationDate.Year > 2015;
            var result = BookFunctions.GetBooksByPredicate(books, predicate);
            result.ForEach(Console.WriteLine);
        }
        #endregion

        #region Anonymous Method (GetISBN)
        public void CaseC_AnonymousMethod()
        {
            Console.WriteLine("\n(c) Anonymous Method (GetISBN)");
            Func<Book, string> getISBN = delegate (Book b) { return b.ISBN; };
            var result = BookFunctions.MapBooks(books, getISBN);
            result.ForEach(Console.WriteLine);
        }
        #endregion

        #region Lambda Expression (GetPublicationDate)
        public void CaseD_LambdaExpression()
        {
            Console.WriteLine("\n(d) Lambda Expression (GetPublicationDate)");
            Func<Book, DateTime> getDate = b => b.PublicationDate;
            var result = BookFunctions.MapBooks(books, getDate);
            result.ForEach(d => Console.WriteLine(d.ToShortDateString()));
        }

        public List<Book> GetAllBooks() => books; 
        #endregion
    }
}
