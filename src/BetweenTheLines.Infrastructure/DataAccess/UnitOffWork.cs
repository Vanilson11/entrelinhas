using BetweenTheLines.Domain.Repositories;

namespace BetweenTheLines.Infrastructure.DataAccess;
internal class UnitOffWork : IUnitOffWork
{
    private readonly BetweenTheLinesDbContext _dbContext;

    public UnitOffWork(BetweenTheLinesDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task Commit() => await _dbContext.SaveChangesAsync();
}
