using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha4
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        public Book()
        {

        }

        public Book(string title, string author, int year)
        {
            this.title = title;
            this.author = author;
            this.year = year;
        }

        public string GetInfo()
        {
            return($"<<{title}>>, {author} ({year})");
        }
    }
}
