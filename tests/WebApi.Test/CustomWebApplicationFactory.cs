using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Enums;
using BetweenTheLines.Domain.Security.Criptography;
using BetweenTheLines.Domain.Security.Tokens;
using BetweenTheLines.Infrastructure.DataAccess;
using CommonTestUtilities.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApi.Test.Resources;

namespace WebApi.Test;
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public ReadingSheetIdentityManager User_Reading_Sheet1 { get; private set; } = default!;
    public ReadingSheetIdentityManager User_Reading_Sheet2 { get; private set; } = default!;
    public UserIdentityManager User1 { get; private set; } = default!;
    public UserIdentityManager User2 { get; private set; } = default!;
    public UserIdentityManager User_Admin { get; private set; } = default!;
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test")
            .ConfigureServices(services =>
            {
                var serviceProvider = services.AddEntityFrameworkInMemoryDatabase().BuildServiceProvider();

                services.AddDbContext<BetweenTheLinesDbContext>(config =>
                {
                    config.UseInMemoryDatabase("InMemoryDbForTesting");
                    config.UseInternalServiceProvider(serviceProvider);
                });

                var scope = services.BuildServiceProvider().CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<BetweenTheLinesDbContext>();
                var passwordEncrypter = scope.ServiceProvider.GetRequiredService<IPasswordEncripter>();
                var tokenGenerator = scope.ServiceProvider.GetRequiredService<IAccessTokenGenerator>();

                StartDatabase(dbContext, passwordEncrypter, tokenGenerator);
            });
    }

    private void StartDatabase(BetweenTheLinesDbContext dbContext, IPasswordEncripter passwordEncripter, IAccessTokenGenerator tokenGenerator)
    {
        var user1 = AddUser1(dbContext, passwordEncripter, tokenGenerator);
        var readingSheetUser = AddReadingSheet(dbContext, user1, readingSheetId: 1);
        User_Reading_Sheet1 = new ReadingSheetIdentityManager(readingSheetUser);

        var user2 = AddUser2(dbContext, passwordEncripter, tokenGenerator);
        var readingSheetUser2 = AddReadingSheet(dbContext, user2, readingSheetId: 2, dateEnd: DateTime.Now);
        User_Reading_Sheet2 = new ReadingSheetIdentityManager(readingSheetUser2);

        var userAdmin = AddUserAdmin(dbContext, passwordEncripter, tokenGenerator);

        dbContext.SaveChanges();
    }

    private User AddUser1(BetweenTheLinesDbContext dbContext, IPasswordEncripter passwordEncripter, IAccessTokenGenerator tokenGenerator)
    {
        var user = UserBuilder.Build();
        user.Id = 1;

        var password = user.Password;

        user.Password = passwordEncripter.Encrypt(user.Password);

        dbContext.Users.Add(user);

        var token = tokenGenerator.Generate(user);

        User1 = new UserIdentityManager(password, token, user);

        return user;
    }

    private User AddUser2(BetweenTheLinesDbContext dbContext, IPasswordEncripter passwordEncripter, IAccessTokenGenerator tokenGenerator)
    {
        var user = UserBuilder.Build();
        user.Id = 2;

        var password = user.Password;

        user.Password = passwordEncripter.Encrypt(user.Password);

        dbContext.Users.Add(user);

        var token = tokenGenerator.Generate(user);

        User2 = new UserIdentityManager(password, token, user);

        return user;
    }

    private User AddUserAdmin(BetweenTheLinesDbContext dbContext, IPasswordEncripter passwordEncripter, IAccessTokenGenerator tokenGenerator)
    {
        var user = UserBuilder.Build(Roles.ADMIN);
        user.Id = 3;

        var password = user.Password;

        user.Password = passwordEncripter.Encrypt(user.Password);

        dbContext.Users.Add(user);

        var token = tokenGenerator.Generate(user);

        User_Admin = new UserIdentityManager(password, token, user);

        return user;
    }

    private ReadingSheet AddReadingSheet(BetweenTheLinesDbContext dbContext, User user, long readingSheetId, DateTime? dateEnd = null)
    {
        var readingSheet = ReadingSheetBuilder.Build(user);

        readingSheet.Id = readingSheetId;

        if(dateEnd is not null)
        {
            readingSheet.Date_end = dateEnd;
        }

        dbContext.Readingsheets.Add(readingSheet);

        return readingSheet;
    }
}
