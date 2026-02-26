using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== Library Menu =====");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Get Book By Id");
            Console.WriteLine("3. Get All Books");
            Console.WriteLine("4. Update Book");
            Console.WriteLine("5. Delete Book");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Book Id: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine();

                    Console.Write("Enter Author: ");
                    string author = Console.ReadLine();

                    Console.Write("Is Available (true/false): ");
                    bool available = bool.Parse(Console.ReadLine());

                    Book newBook = new Book(id, title, author, available);
                    library.AddBook(newBook);
                    break;

                case 2:
                    Console.Write("Enter Book Id: ");
                    int searchId = int.Parse(Console.ReadLine());
                    var book = library.GetBookById(searchId);

                    if (book != null)
                        Console.WriteLine($"{book.BookId} - {book.Title} - {book.Author} - Available: {book.IsAvailable}");
                    else
                        Console.WriteLine("Book not found.");
                    break;

                case 3:
                    List<Book> books_ = library.GetAllBooks();
                    foreach (var b in books_)
                        Console.WriteLine($"{b.BookId} - {b.Title} - {b.Author} - Available: {b.IsAvailable}");
                    break;

                case 4:
                    Console.Write("Enter Book Id to Update: ");
                    int updateId = int.Parse(Console.ReadLine());

                    Console.Write("Enter New Title: ");
                    string newTitle = Console.ReadLine();

                    Console.Write("Enter New Author: ");
                    string newAuthor = Console.ReadLine();

                    Console.Write("Is Available (true/false): ");
                    bool newAvailable = bool.Parse(Console.ReadLine());

                    library.UpdateBook(updateId, newTitle, newAuthor, newAvailable);
                    break;

                case 5:
                    Console.Write("Enter Book Id to Delete: ");
                    int deleteId = int.Parse(Console.ReadLine());
                    library.DeleteBook(deleteId);
                    break;

                case 6:
                    exit = true;
                    Console.WriteLine("Exiting application...");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
