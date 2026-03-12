namespace BookAPI.Dtos;

public class CreateBookDto
{   
    public required String Title { get; set; } 
    public required string Author { get; set; } = string.Empty;
    public required string Genre { get; set; } = string.Empty;
    public required string Price { get; set; } = string.Empty;
    public required string Description { get; set; } = string.Empty;
    public required string Isbn { get; set; } = string.Empty;
    public required bool IsAvailable { get; set; }
    public required int Pages { get; set; }
    public required int CreatedByUserId { get; set; }
}