using Petopia.DAL.Models;

namespace Petopia.DAL.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetUsersAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task CreateUserAsync(User user);
}
