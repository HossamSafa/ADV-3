using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__3
{
    internal class BookFunctions
    {
        #region User defined delegate
        public delegate bool BookFilter(Book b); 

        public static List<Book> GetBooksByFilter(List<Book> books, BookFilter fPtr)
        {
            List<Book> result = new List<Book>();
            foreach (var book in books)
            {
                if (fPtr(book))
                    result.Add(book);
            }
            return result;
        }

        #endregion
        #region Using BCL delegate Predicate<T>
        public static List<Book> GetBooksByPredicate(List<Book> books, Predicate<Book> predicate)
        {
            List<Book> result = new List<Book>();
            foreach (var book in books)
            {
                if (predicate(book))
                    result.Add(book);
            }
            return result;
        }
        #endregion

        #region Mapping using Func<Book,T>
        public static List<TResult> MapBooks<TResult>(List<Book> books, Func<Book, TResult> selector)
        {
            List<TResult> list = new List<TResult>();
            foreach (var book in books)
                list.Add(selector(book));
            return list;
        } 
        #endregion
    }
}
