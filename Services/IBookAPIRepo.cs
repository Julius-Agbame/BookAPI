using BookAPI.Models;

namespace BookAPI.Services;

public interface IBookAPIRepo
{
    bool SaveChanges();
    IEnumerable<Book> GetAllBooks();
    Book GetBookById(int id);
    Book GetBookByTitle(string title);
    IEnumerable<Book> GetBooksByAuthor(string author);
    void CreateBook(Book book);
    void UpdateBook(Book book);
    void DeleteBook(Book book);
    
    
}