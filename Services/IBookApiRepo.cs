using BookAPI.Dtos;
using BookAPI.Models;

namespace BookAPI.Services;

public interface IBookApiRepo
{
    bool SaveChanges();
     IQueryable<Book> GetAllBooks();
    Book? GetBookById(int id);
    Book GetBookByTitle(string title);
    IEnumerable<Book> GetBooksByAuthor(string author);
    void CreateBook(Book book);
    void UpdateBook(Book book);
    void DeleteBook(Book book);
    IEnumerable<BookReadDto> GetBookByOwnerId(int ownerId);
    void UpdateBookByOwnerId(int id, int ownerId, BookUpdateDto book);
    
    
    
}