using BookAPI.Dtos;
using BookAPI.Models;
using BookAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService,  ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _logger = logger;
    }
    
    [HttpPost]
    public async Task<ActionResult> Register(RegisterDto model)
    {
        var user = new ApplicationUser
        {
            UserName = model.username,
            Email = model.email
        };

        var result = await _userManager.CreateAsync(user, model.password);
        _logger.LogInformation($"checking the result {result.Succeeded}.");
        if(!result.Succeeded)
        {
            // Log the errors
            foreach (var error in result.Errors)
            {
                _logger.LogWarning($"Code: {error.Code}, Description: {error.Description}");
            }

            // Return the errors in the response
            return BadRequest(result.Errors);
        }
        return Ok("User created successfully");
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto model)
    {
        var user = await _userManager.FindByNameAsync(model.username);
        
        if (user == null)
            return Unauthorized();
        
        var validPassword = await _userManager.CheckPasswordAsync(user, model.password);
        
        if (!validPassword)
            return Unauthorized();
        
        var token = _tokenService.GenerateToken(user);
        return Ok(token);
    }

    
}