namespace BookAPI.Models;

public class Book
{
    public int id { get; set; }
    public string Title { get; set; } = string.Empty;
    
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public decimal Price { get; set; } 
    public string Description { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public int Pages { get; set; }
    
    public int CreatedByUserId { get; set; }
}