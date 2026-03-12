using System.ComponentModel.DataAnnotations;
using BookAPI.Data;
using BookAPI.Models;

namespace BookAPI.Services;

public class BookApiService : IBookAPIRepo
{
    private readonly BookContext _context;

    public BookApiService(BookContext context)
    {
        _context = context;
    }
    
    public bool SaveChanges()
    {
       return _context.SaveChanges() >= 0;
    }

    public IEnumerable<Book> GetAllBooks()
    {
        return _context.Books.ToList();
    }


    public Book GetBookById(int id)
    {
        return _context.Books.FirstOrDefault(book => book.id == id)!;
    }

    public Book GetBookByTitle(string title)
    {
        return _context.Books.FirstOrDefault(book => book.Title == title);
    }

    public IEnumerable<Book> GetBooksByAuthor(string author)
    {
        return _context.Books.Where(book => book.Author == author).ToList();
    }

    public void CreateBook(Book book)
    {
        if (book == null)
        {
            throw new ArgumentNullException(nameof(book));
        }
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public void UpdateBook(Book book)
    {
        throw new NotImplementedException();
    }

    public void DeleteBook(Book book)
    {
        if (book == null)
        {
            throw new ArgumentNullException(nameof(book));
        }
        _context.Books.Remove(book);
    }
}