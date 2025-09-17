


using HomeWork_3;
using Library.Models;
using Library.Services;
using System;
using System.Xml.Linq;
using Lib = Library.Services.LibraryManager;


public struct Book
{
    public string Title;
    public int Pages;
    public Book (string title, int pages)
    {
        Title=title;
        Pages=pages;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Наименование книги: {Title}, количество страниц: {Pages}");
    }

    public static Book maxBookPages(Book[] books)
    {
        Book maxBook = books[0];        
        foreach (Book book in books)
        {
            if(book.Pages > maxBook.Pages)
            {
                maxBook=book;
            }
        }
        return maxBook;
    }
}

class Program
{
    static void Main(string[] args)
    {
                //Задание № 1
        Console.WriteLine("\tЗадание № 1");
        //1.Структуры
//Создайте структуру Book с полями Title(строка) и Pages(целое).Добавьте метод PrintInfo(), который выводит название и количество страниц.
//Создайте массив из 3–5 книг и выведите информацию о каждой. Дополнительно: реализуйте метод, который возвращает книгу с наибольшим количеством страниц.
        //Book[] books = new Book[5];
        //books[0]= new Book("Война и мир", 1376);
        //books[1] = new Book("Архипелаг ГУЛАГ", 1472);
        //books[2] = new Book("Мастер и Маргарита", 384);
        //books[3] = new Book("Братья Карамазовы", 832);
        //books[4] = new Book("Судьба человека", 352);
        //Console.WriteLine("Книга с наибольшим количество страниц: ");
        //Book.maxBookPages(books).PrintInfo();


        //Задание № 2
        Console.WriteLine("\tЗадание № 2");
        //2.Классы и конструкторы
//Создайте класс Student с полями Name, Grade и Course. Сделайте перегруженные конструкторы:
//Только Name
//Name и Grade
//Name, Grade и Course
//Создайте массив студентов с разными конструкторами и выведите их данные.
        //Student[] students = new Student[4];
        //students[0] = new Student();
        //students[1] = new Student("Иванов Иван");
        //students[2] = new Student("Петров Петр", 2);
        //students[3] = new Student("Сидоров Сергей", 3, "Программирование");
        //foreach (Student student in students)
        //{
        //    student.PrintStudent();
        //    Console.WriteLine();
        //}


        //Задание № 3
        Console.WriteLine("\tЗадание № 3");
//3.Поля и свойства
//Создайте класс BankAccount с приватным полем balance. Добавьте свойства: Balance с get только для чтения
//Метод Deposit(amount) для пополнения баланса
//Метод Withdraw(amount) для снятия денег с проверкой, что баланс не отрицательный.
//Дополнительно: использовать автоматические свойства для хранения OwnerName и AccountNumber.
        //BankAccount account = new BankAccount();
        //account.Deposit(1000);                  // пополнение счета
        //Console.WriteLine($"Ваш баланс: {account.Balance}");
        //account.WithDraw(500);                  //снятие со счета
        //Console.WriteLine($"Ваш баланс: {account.Balance}");
        //account.WithDraw(1500);                  //снятие со счета, проверка на отрицательный баланс


                //Задание № 4
        Console.WriteLine("\tЗадание № 4");
        //4.Методы
        //Создайте класс Statistics с методами:
        //Average(int[] numbers) — возвращает среднее арифметическое массива
        //Max(int[] numbers) — возвращает максимальное значение
        //Min(int[] numbers) — возвращает минимальное значение
        //Попрактикуйтесь с перегрузкой: добавить Average(double[] numbers) и Max(double[] numbers).

        //int size = 5;
        //int[] numbersInt = new int[size];
        //Random random = new Random();
        //for (int i = 0; i < numbersInt.Length; i++)
        //{
        //    numbersInt[i] = random.Next(0, 101);
        //}
        //Console.WriteLine("Заданный массив целых чисел:");
        //foreach (int i in numbersInt)
        //{
        //    Console.Write(i + "\t");
        //}
        //Console.WriteLine();
        //Statistics statistic = new Statistics();
        //Console.WriteLine($"Максимальное значение в массиве: {statistic.Max(numbersInt)}");
        //Console.WriteLine($"Минимальное значение в массиве: {statistic.Min(numbersInt)}");
        //Console.WriteLine($"Среднее арифметическое значение массива: {statistic.Average(numbersInt)}");
        //double[] numbersDouble = new double[size];
        //for (int i = 0; i < numbersDouble.Length; i++)
        //{
        //    numbersDouble[i] = random.Next(0, 51) + Math.Round(random.NextDouble(), 2);
        //}
        //Console.WriteLine();
        //Console.WriteLine("Заданный массив дробных чисел:");
        //foreach (double i in numbersDouble)
        //{
        //    Console.Write(i + "\t");
        //}
        //Console.WriteLine();
        //Console.WriteLine($"Максимальное значение в массиве: {statistic.Max(numbersDouble)}");
        //Console.WriteLine($"Минимальное значение в массиве: {statistic.Min(numbersDouble)}");
        //Console.WriteLine($"Среднее арифметическое значение массива: {statistic.Average(numbersDouble)}");

        //Задание № 5
        Console.WriteLine("\tЗадание № 5");
        //5.Ключевое слово this и индексаторы
        //Создайте класс Notebook, который хранит записи(string[] notes).
        //Реализуйте индексатор this[int index] для доступа к заметкам.
        //Добавьте метод AddNote(string note) для добавления заметки.
        //Реализуйте перегруженные конструкторы, которые задают начальное количество заметок.

        //Notebook notebook = new Notebook(5);
        //notebook.AddNote("Сходить в магазин");
        //notebook.AddNote("Позвонить маме");
        //notebook.AddNote("Сделать уборку");
        //Console.WriteLine(notebook[0]);
        //Console.WriteLine();
        //Console.WriteLine(notebook[1]);
        //Console.WriteLine();
        //notebook[1] = "Позвонить папе";
        //Console.WriteLine(notebook[1]);
        //Console.WriteLine();
        //string[] allNotes = notebook.GetAllNotes();
        //foreach (string note in allNotes)
        //{
        //    Console.WriteLine(note);
        //}


        //Задание № 6
        Console.WriteLine("\tЗадание № 6");
        //Пространства имён и using
        //Создайте два пространства имён:
        //Library.Models — класс Book
        //Library.Services — класс LibraryManager с методом AddBook(Book b) и PrintBooks()
        //В главной программе подключите оба пространства с помощью using.
        //Создайте библиотеку, добавьте несколько книг и выведите их на экран.
        //Дополнительно: создайте псевдоним using Lib = Library.Services.LibraryManager; и используйте его.

        //Lib libraryManager = new Lib();
        //Book book = new Book("Война и мир", 1376);
        //Book book2 = new Book("Архипелаг ГУЛАГ", 1472);
        //libraryManager.AddBook(book);
        //libraryManager.AddBook(book2);
        //libraryManager.AddBook(new Book("Мастер и Маргарита", 384));
        //libraryManager.AddBook(new Book("Братья Карамазовы", 832));
        //libraryManager.AddBook(new Book("Судьба человека", 352));
        //libraryManager.PrintBooks();

        //Задание № 7
        Console.WriteLine("\tЗадание № 7");
        //Свойства и null - conditional оператор
        //Создайте класс Person с свойствами Name и Address.
        //Address — это объект другого класса Address с полями City и Street.
        //Создайте несколько объектов Person, некоторые с null в Address.
        //Выведите название города через ?., чтобы программа не падала при null.
        //Дополнительно: попробуйте использовать автоматические свойства с инициализацией по умолчанию для Address.

        //Person person = new Person("Иванов", new Address("Москва", "пр-т Ленина"));
        //Person person1 = new Person("Сидоров", new Address("Барнаул"));
        //Person person2 = new Person("Петров");
        //Person[] peoples = new Person[] { person, person1, person2 };
        //foreach (Person people in peoples )
        //{
        //    string street = people.Address?.Street?? "Улица не указана";
        //    string city = people.Address?.City ?? "Город не указан";
        //    Console.WriteLine($"Имя: {people.Name}\nГород: {city}\nУлица: {street}");
        //    Console.WriteLine();
        //}
    }
}