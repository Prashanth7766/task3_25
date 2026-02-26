using System;
using System.Collections.Generic;
using System.Linq;

public class Library
{
    private List<Book> books = new List<Book>();

    // Add Book
    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine("Book added successfully.");
    }

    // Get Book By Id
    public Book GetBookById(int id)
    {
        return books.FirstOrDefault(b => b.BookId == id);
    }

    // Get All Books
    public List<Book> GetAllBooks()
    {
        return books;
    }

    // Delete Book
    public void DeleteBook(int id)
    {
        var book = GetBookById(id);
        if (book != null)
        {
            books.Remove(book);
            Console.WriteLine("Book deleted successfully.");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Update Book
    public void UpdateBook(int id, string title, string author, bool isAvailable)
    {
        var book = GetBookById(id);
        if (book != null)
        {
            book.Title = title;
            book.Author = author;
            book.IsAvailable = isAvailable;
            Console.WriteLine("Book updated successfully.");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }
}