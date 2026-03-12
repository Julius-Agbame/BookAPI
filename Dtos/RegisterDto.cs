using System.ComponentModel.DataAnnotations;

namespace BookAPI.Dtos;

public record RegisterDto([Required] string username, [Required] string email, [Required] string password);