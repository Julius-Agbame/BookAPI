using System.ComponentModel.DataAnnotations;

namespace BookAPI.Dtos;

public record BookUpdateDto
(
    [Required] String Title, 
    [Required] string Author,
    [Required] string Genre,
    [Required] string Price, 
    [Required] string Description,
    [Required] string Isbn,
    [Required] bool IsAvailable,
    [Required] int Pages,
    [Required] int CreatedByUserId
);