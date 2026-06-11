using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBooksByGenderAndMonth;
using BetweenTheLines.Domain.Entities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.Reports.Excel.FilterReadBooksByGenderAndMonth;

public class ReportFilterReadBooksByGenderAndMonthUseCaseTests
{
    private ReportFilterReadBooksByGenderAndMonthUseCase CreateUseCase(User user, List<ReadingSheet> readingSheets)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().FilterReadBooksByGenderAndMonth(user, readingSheets).Build();

        return new ReportFilterReadBooksByGenderAndMonthUseCase(readOnlyRepository, loggedUser);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheets = ReadingSheetBuilder.Collection(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheets);

        var result = await useCase.Execute("Fiction", DateOnly.FromDateTime(DateTime.Now));

        result.ShouldNotBeEmpty();
        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task Success_Empty()
    {
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser, []);

        var result = await useCase.Execute("Fiction", DateOnly.FromDateTime(DateTime.Now));

        result.ShouldBeEmpty();
    }
}
