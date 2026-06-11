using BetweenTheLines.Application.UseCases.ReadingSheets.GetBooksReadByMont;
using BetweenTheLines.Domain.Entities;
using CommonTestUtilities.AutoMapper;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.GetBooksReadByMonth;

public class GetBooksReadByMontUseCaseTests
{
    private GetBooksReadByMontUseCase CreateUseCase(User user, List<ReadingSheet> readingSheets)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().FilterReadBooksByMonth(user, readingSheets).Build();
        var mapper = MapperBuilder.Build();

        return new GetBooksReadByMontUseCase(loggedUser, readOnlyRepository, mapper);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheets = ReadingSheetBuilder.Collection(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheets);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.UtcNow));

        result.ReadingSheets.ShouldNotBeNull();
        result.ReadingSheets.ShouldNotBeEmpty();
        result.ReadingSheets.ForEach(sheet =>
        {
            sheet.Id.ShouldBePositive();
            sheet.Title_book.ShouldNotBeNullOrWhiteSpace();
            sheet.Gender.ShouldNotBeNullOrWhiteSpace();
            var rating = (int)sheet.Rating;
            rating.ShouldBeGreaterThanOrEqualTo(0);
        });
    }

    [Fact]
    public async Task Success_Empty()
    {
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser, []);

        var result = await useCase.Execute(DateOnly.FromDateTime(DateTime.UtcNow));

        result.ReadingSheets.ShouldBeEmpty();
    }
}
