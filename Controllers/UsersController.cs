// Updated Controller (with EF + DTO + Validation + Logging
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<UsersController> _logger;

    public UsersController(AppDbContext context, ILogger<UsersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/users
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        _logger.LogInformation("Fetching all users");

        var users = await _context.Users
            .Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name
            })
            .ToListAsync();

        return Ok(users);
    }

    // POST: api/users
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateUserDto dto)
    {
        _logger.LogInformation("Creating a new user with name: {Name}", dto.Name);

        var user = new User
        {
            Name = dto.Name
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var result = new UserDto
        {
            Id = user.Id,
            Name = user.Name
        };

        return Ok(result);
    }
}