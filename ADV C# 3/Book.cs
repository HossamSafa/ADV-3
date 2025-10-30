using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__3
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string title, string author, string iSBN, DateTime publicationDate, decimal price)
        {
            Title = title;
            Author = author;
            ISBN = iSBN;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Title} by {Author} , ISBN: {ISBN} , Published: {PublicationDate:d} , Price: {Price:C}";
        }

    }
}
