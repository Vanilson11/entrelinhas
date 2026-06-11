using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Security.Criptography;
using BetweenTheLines.Domain.Security.Tokens;
using BetweenTheLines.Domain.Services.LoggedUser;
using BetweenTheLines.Infrastructure.DataAccess;
using BetweenTheLines.Infrastructure.DataAccess.Repositories;
using BetweenTheLines.Infrastructure.Security.Tokens;
using BetweenTheLines.Infrastructure.Services.LoggedUser;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BetweenTheLines.Infrastructure;
public static class DependencyInjectionExtentions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        if(configuration.IsTestEnvironment() is false)
        {
            AddDbContext(services, configuration);
        }
        
        AddToken(services, configuration);
        AddRepositories(services);

        services.AddScoped<ILoggedUser, LoggedUser>();
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IReadingSheetReadOnlyRepository, ReadingSheetRepository>();
        services.AddScoped<IReadingSheetWriteOnlyRepository, ReadingSheetRepository>();
        services.AddScoped<IReadingSheetUpdateOnlyRepository, ReadingSheetRepository>();
        services.AddScoped<IUnitOffWork, UnitOffWork>();
        services.AddScoped<IReadOnlyUsersRepository, UsersRepository>();
        services.AddScoped<IWriteOnlyUsersRepository, UsersRepository>();
        services.AddScoped<IUpdateOnlyUsersRepository, UsersRepository>();

        services.AddScoped<IPasswordEncripter, Security.Criptography.BCrypt>();
    }

    private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Connection");
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 42));

        services.AddDbContext<BetweenTheLinesDbContext>(config => config.UseMySql(connectionString, serverVersion));
    }

    private static void AddToken(this IServiceCollection services, IConfiguration configuration)
    {
        var signingKey = configuration.GetValue<string>("Setting:Jwt:SigningKey");
        var expiresMinutes = configuration.GetValue<uint>("Setting:Jwt:ExpiresMinutes");

        services.AddScoped<IAccessTokenGenerator>(config => new JwtTokenGenerator(expiresMinutes, signingKey!));
    }
}
