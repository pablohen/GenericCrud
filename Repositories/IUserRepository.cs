using GenericCrud.Models;

namespace GenericCrud.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<User> CreateAsync(CreateUserRequest input);
    Task UpdateAsync(UpdateUserRequest user);
    Task DeleteAsync(Guid id);
}
