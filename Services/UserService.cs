// Services/UserService.cs
using Microsoft.EntityFrameworkCore;

public class UserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(u => new UserDto { Id = u.Id, Name = u.Name })
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;
        return new UserDto { Id = user.Id, Name = user.Name };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var user = new User { Name = dto.Name ?? string.Empty };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return new UserDto { Id = user.Id, Name = user.Name };
    }

    public async Task<UserDto?> UpdateAsync(int id, CreateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        user.Name = dto.Name ?? string.Empty;
        await _context.SaveChangesAsync();
        return new UserDto { Id = user.Id, Name = user.Name };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}