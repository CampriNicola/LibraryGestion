using System;
using System.Collections.Generic;
using System.Linq;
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

    }
}
