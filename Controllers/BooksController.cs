using AutoMapper;
using BookAPI.Data;
using BookAPI.Dtos;
using BookAPI.Models;
using BookAPI.Services;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BookContext _context;
    private readonly IBookAPIRepo _repo;
    private readonly IMapper _mapper;
    
    public BooksController(BookContext context, IBookAPIRepo repo, IMapper mapper)
    {
        _context = context;
        _repo = repo;
        _mapper = mapper;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetBooks([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var books = _repo.GetAllBooks();
        var pagedBooks = books
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Optional: Add metadata about total items/pages
        var totalItems = books.Count();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var response = new
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            Data = pagedBooks
        };

        return Ok(response);
    }

    [HttpGet("{id:int}", Name= "GetBookById")]
    public ActionResult<BookReadDto> GetBook(int id)
    {
        var book = _repo.GetBookById(id);
        if (book != null)
        {
            return Ok(_mapper.Map<BookReadDto>(book));
        }
        return NotFound();
    }

    [HttpPost]
    public ActionResult<BookReadDto> PostBook(CreateBookDto createBookDto)
    {
        var bookModel = _mapper.Map<Book>(createBookDto);
        _repo.CreateBook(bookModel);
        _repo.SaveChanges();
        
        // convert the bookModel into a dto
        var bookReadDto = _mapper.Map<BookReadDto>(bookModel);
        
        return CreatedAtRoute("GetBookById", new { id = bookReadDto.Id }, bookReadDto);
    }

    [HttpDelete("{id:int}/{ownerId:int}")]
    public ActionResult DeleteBook(int id, int ownerId)
    {
        var book = _context.Books.FirstOrDefault(book => book.id == id);
        if (book != null)
        {
            if(book.CreatedByUserId != ownerId)
                return Forbid();
            _repo.DeleteBook(book);
            _repo.SaveChanges();
            return NoContent();
        }
        return NotFound();
    }
    
}