using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterUnreadBookByMonth;
using BetweenTheLines.Domain.Entities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.Reports.Excel.UnreadBooksByMonth;

public class ReportUnreadBooksByMonthUseCaseTests
{
    private ReportUnreadBooksByMonthUseCase CreateUseCase(User user, List<ReadingSheet> readingSheets)
    {
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().FilterUnreadBooksByMonth(user, readingSheets).Build();
        var loggedUser = LoggedUserBuilder.Build(user);

        return new ReportUnreadBooksByMonthUseCase(readOnlyRepository, loggedUser);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheets = ReadingSheetBuilder.Collection(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheets);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.Now));

        result.ShouldNotBeEmpty();
        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task Success_Empty()
    {
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser, []);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.Now));

        result.ShouldBeEmpty();
    }
}
