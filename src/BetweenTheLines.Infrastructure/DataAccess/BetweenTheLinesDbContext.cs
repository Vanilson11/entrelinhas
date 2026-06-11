using BetweenTheLines.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BetweenTheLines.Infrastructure.DataAccess;
public class BetweenTheLinesDbContext : DbContext
{
    public DbSet<ReadingSheet> Readingsheets {  get; set; }
    public DbSet<User> Users { get; set; }
    public BetweenTheLinesDbContext(DbContextOptions options) : base(options) { }
}
