using Microsoft.EntityFrameworkCore;
using BookAPI.Models;

namespace BookAPI.Data;

public class BookContext : DbContext
{
    public BookContext(DbContextOptions<BookContext> options)
        : base(options)
    {
        
    }
    public DbSet<Book>  Books { get; set; }
}