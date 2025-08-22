using GenericCrud.Data;
using GenericCrud.Models;
using Microsoft.EntityFrameworkCore;

namespace GenericCrud.Repositories;

public class UserRepository(MainContext context) : IUserRepository
{
    private readonly MainContext _context = context;

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.AsNoTracking().Where(u => u.DeletedAt == null).ToListAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context
            .Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
    }

    public async Task<User> CreateAsync(CreateUserRequest input)
    {
        var existingUser = await _context
            .Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == input.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException("Email already in use");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = input.Name,
            Email = input.Email,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            DeletedAt = null,
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    public async Task UpdateAsync(UpdateUserRequest user)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u =>
            u.Id == user.Id && u.DeletedAt == null
        );

        if (existingUser == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        existingUser.Name = user.Name;
        existingUser.UpdatedAt = DateTime.UtcNow;

        _context.Users.Update(existingUser);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u =>
            u.Id == id && u.DeletedAt == null
        );

        if (existingUser == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        existingUser.DeletedAt = DateTime.UtcNow;
        existingUser.UpdatedAt = existingUser.DeletedAt.Value;

        _context.Users.Update(existingUser);
        await _context.SaveChangesAsync();
    }
}
