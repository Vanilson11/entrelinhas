using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Repositories;

public interface IUpdateOnlyUsersRepository
{
    Task<User> GetById(long id);
    void Update(User user);
}
