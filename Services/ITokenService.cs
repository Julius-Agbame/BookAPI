using BookAPI.Models;

namespace BookAPI.Services;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
}