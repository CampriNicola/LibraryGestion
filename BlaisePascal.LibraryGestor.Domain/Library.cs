using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.LibraryGestor.Domain
{
    public class Library
    {
        public string Name { get; private set; }
        public string Address { get; private set; }
        public TimeOnly Opening { get; private set; }
        public TimeOnly Closing { get; private set; }
        public List<Book> Books { get; private set; }

        public Library(string name, string address, TimeOnly opening, TimeOnly closing)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(nameof(name));
            Name = name;

            if(string.IsNullOrWhiteSpace(address))
                throw new ArgumentException(nameof(address));
            Address = address;

            Opening = opening;
            Closing = closing;

            Books = new List<Book>();
        }

        //Methods
        public void AddBook(string author, string title, int year, string editor, int pages) => Books.Add(new Book(author, title, year, editor, pages));

        public Book? FindBookFromTitle(string title)
        {
            foreach(Book b in Books)
            {
                if (title.ToLower() == b.Title.ToLower())
                    return b;
            }

            return null;
        }

        public List<Book> GetAllAuthorBooks(string author)
        {
            List<Book> result = new List<Book>();

            foreach(Book b in Books)
            {
                if (author.ToLower() == b.Author.ToLower())
                    result.Add(b);
            }

            return result;
        }

        public int GetBooksNumber() => Books.Count;
    }
}
