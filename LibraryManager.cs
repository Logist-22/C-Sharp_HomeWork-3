using Library.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Library
{
    namespace Services
    {
        internal class LibraryManager
        {
            private Book[] books;
            private int count;

            public LibraryManager()
            {
                books = new Book[5];
                count = 0;
            }
            public LibraryManager(int numberBook)
            {
                if (count < 0)
                {
                    Console.WriteLine("Ошибка ввода данных (количесвто не может быть отрицательным)");
                    books = null;
                    return;
                }
                else
                {
                    books = new Book[numberBook];
                    count = 0;
                }
            }         

            public void AddBook (Book book)
            {
                if (count == books.Length)
                {
                    Array.Resize(ref books, books.Length * 2);
                }
                books[count] = book;
                count++;
            }

            public void PrintBooks()
            {
                Console.WriteLine($"Всего книг библиотеке: {count}");
                for (int i = 0; i < count; i++)                           
                {
                    Console.WriteLine($"Наименование книги: {books[i].Title}, количество страниц: {books[i].Pages}");
                }
            }
        }
    }
}
