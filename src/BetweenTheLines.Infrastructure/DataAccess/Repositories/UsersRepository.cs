using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BetweenTheLines.Infrastructure.DataAccess.Repositories;
internal class UsersRepository : IReadOnlyUsersRepository, IWriteOnlyUsersRepository, IUpdateOnlyUsersRepository
{
    private readonly BetweenTheLinesDbContext _dbContext;

    public UsersRepository(BetweenTheLinesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(User user)
    {
        await _dbContext.Users.AddAsync(user);
    }

    public void Delete(User user)
    {
        _dbContext.Users.Remove(user);
    }

    public async Task<bool> EmailExists(string email)
    {
        return await _dbContext.Users.AsNoTracking().AnyAsync(user => user.Email.Equals(email));
    }

    public async Task<User?> GetByEmail(string email)
    {
        return await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email.Equals(email));
    }

    public void Update(User user)
    {
        _dbContext.Users.Update(user);
    }

    async Task<User> IUpdateOnlyUsersRepository.GetById(long id)
    {
        return await _dbContext.Users.FirstAsync(user => user.Id == id);
    }

    async Task<User> IReadOnlyUsersRepository.GetById(long id)
    {
        return await _dbContext.Users.AsNoTracking().FirstAsync(user => user.Id == id);
    }
}
