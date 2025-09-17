using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    namespace Models
    {
        internal class Book
        {
            public string Title {  get; set; }
            public int Pages { get; set; }

            public Book()
            {
                Title = "Не задано";
                Pages = 0;
            }
            public Book(string Title) : this(Title, 0)
            {
                this.Title = Title;
            }
            public Book(string Title, int Pages)
            {
                this.Title = Title;
                this.Pages = Pages;
            }
        }
    }
}    
    
    

    

