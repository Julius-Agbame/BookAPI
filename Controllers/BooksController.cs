using AutoMapper;
using AutoMapper.QueryableExtensions;
using BookAPI.Data;
using BookAPI.Dtos;
using BookAPI.Models;
using BookAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BookContext _context;
    private readonly IBookApiRepo _repo;
    private readonly IMapper _mapper;
    private readonly ILogger<BooksController> _logger;
    
    public BooksController(BookContext context, IBookApiRepo repo, IMapper mapper,  
                            ILogger<BooksController> logger)
    {
        _context = context;
        _repo = repo;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IQueryable<BookReadDto>> GetBooks
        (
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
        )
    {
        var query = _repo.GetAllBooks()
            .OrderByDescending(b => b.id)
            .ProjectTo<BookReadDto>(_mapper.ConfigurationProvider);
        
       var totalItems = query.Count();
       var books = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        
        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        _logger.LogInformation("Total Pages {pages}",  totalPages);

        var response = new
        {
            Data = books,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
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

    //Delete books created by owner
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

    [HttpGet("owners/{ownerId:int}")]
    public async Task<ActionResult<IQueryable<BookReadDto>>> GetBookByOwnerId(
                                int ownerId,
                                [FromQuery] int pageNumber = 1, 
                                [FromQuery] int pageSize = 10)
    {
        var query =_context.Books
            .Where(book => book.CreatedByUserId == ownerId)
            .OrderByDescending(b => b.id)
            .ProjectTo<BookReadDto>(_mapper.ConfigurationProvider);
        
        var totalBooks = await query.CountAsync();
        var books = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        var totalPages = (int)Math.Ceiling( (double)totalBooks/ pageSize);
        _logger.LogInformation("Total Items: {totalItems}, and totalPage {pages}", totalBooks,totalPages);

        var response = new
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalBooks,
            TotalPages = totalPages,
            Data = books
        };
        return Ok(response);
    }

    [HttpPut("{id:int}/{ownerId:int}")]
    public ActionResult UpdateBook(int id, int ownerId, BookUpdateDto bookUpdateDto)
    {
        _repo.UpdateBookByOwnerId(id, ownerId, bookUpdateDto);
        return NoContent();
    }
    
}