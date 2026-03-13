using System.ComponentModel.DataAnnotations;
using AutoMapper;
using BookAPI.Data;
using BookAPI.Dtos;
using BookAPI.Models;

namespace BookAPI.Services;

public class BookApiService : IBookApiRepo
{
    private readonly BookContext _context;
    private readonly IMapper _mapper;

    public BookApiService(BookContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public bool SaveChanges()
    {
       return _context.SaveChanges() >= 0;
    }

    public  IQueryable<Book> GetAllBooks()
    {
        return  _context.Books.AsQueryable();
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

    public IEnumerable<BookReadDto> GetBookByOwnerId(int ownerId)
    {
        var books = _context.Books.AsEnumerable()
            .Where(b => b.CreatedByUserId == ownerId)
            .ToList();
        return _mapper.Map<IEnumerable<BookReadDto>>(books);
            
    }

    public void UpdateBookByOwnerId(int id, int ownerId, BookUpdateDto updateDto)
    {
        var bookToUpdate =  _context.Books.FirstOrDefault(b => b.id == id);
        if (bookToUpdate == null)
        {
            throw new ArgumentNullException(nameof(updateDto));
        }
        if(bookToUpdate.CreatedByUserId != ownerId)
            throw new ArgumentException("You cannot update book by other user");
        _mapper.Map(updateDto, bookToUpdate);
        _context.SaveChanges();
        
    }
}