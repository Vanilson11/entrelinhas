using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Repositories;
public interface IReadOnlyUsersRepository
{
    Task<User> GetById(long id);
    Task<bool> EmailExists(string email);
    Task<User?> GetByEmail(string email);
}
