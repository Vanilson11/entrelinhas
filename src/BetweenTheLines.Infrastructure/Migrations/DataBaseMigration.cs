using BetweenTheLines.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BetweenTheLines.Infrastructure.Migrations;
public static class DataBaseMigration
{
    public async static Task MigrateDataBase(IServiceProvider serviceProvider) {
        var dbContext = serviceProvider.GetRequiredService<BetweenTheLinesDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
