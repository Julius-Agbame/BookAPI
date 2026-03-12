using System.ComponentModel.DataAnnotations;

namespace BookAPI.Dtos;

public record LoginDto([Required]string username, [Required]string password);