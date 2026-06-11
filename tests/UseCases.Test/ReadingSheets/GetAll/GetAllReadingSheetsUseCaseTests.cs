using BetweenTheLines.Application.UseCases.ReadingSheets.GetAll;
using BetweenTheLines.Domain.Entities;
using CommonTestUtilities.AutoMapper;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.GetAll;

public class GetAllReadingSheetsUseCaseTests
{
    private GetAllReadingSheetsUseCase CreateUseCase(User user, List<ReadingSheet> readingSheets)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().GetAll(user, readingSheets).Build();
        var mapper = MapperBuilder.Build();

        return new GetAllReadingSheetsUseCase(loggedUser, readOnlyRepository, mapper);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheets = ReadingSheetBuilder.Collection(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheets);

        var result = await useCase.Execute();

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

        var result = await useCase.Execute();

        result.ReadingSheets.ShouldBeEmpty();
    }
}
