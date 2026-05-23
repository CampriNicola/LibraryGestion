using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.LibraryGestor.Domain
{
    public class Book
    {
        public string Author { get; private set; }
        public string Title { get; private set; }
        public int Year { get; private set; }
        public string Editor { get; private set; }
        public int Pages { get; private set; }

        public Book(string author, string title, int year, string editor, int pages)
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException(nameof(author));
            Author = author;

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException(nameof(title));
            Title = title;

            Year = year;

            if (string.IsNullOrWhiteSpace(editor))
                throw new ArgumentException(nameof(editor));
            Editor = editor;

            if (pages <= 0)
                throw new ArgumentException(nameof(pages));
            Pages = pages;
        }

        public override string ToString()
        {
            return $"Title: {Title} \n Author: {Author}, Year: {Year}, Editor: {Editor}, Pages: {Pages}";
        }

        public string GetReadingHours()
        {
            if(Pages < 100)
            {
                return "1 Hour";
            }
            else if(Pages >= 100 && Pages < 200)
            {
                return "2 Hours";
            }
            else
            {
                return "More than 2 Hours";
            }
        }
    }
}
