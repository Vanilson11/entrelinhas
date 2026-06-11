using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Repositories;
public interface IWriteOnlyUsersRepository
{
    Task Add(User user);

    void Delete(User user);
}
