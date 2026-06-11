using BetweenTheLines.Application.UseCases.ReadingSheets.Update;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using CommonTestUtilities.AutoMapper;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Requests;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.Update;

public class UpdateReadingSheetUseCaseTests
{
    private UpdateReadingSheetUseCase CreateUseCase(User user, ReadingSheet? readingSheet = null)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var updateOnlyRepository = new ReadingSheetUpdateOnlyRepositoryBuilder().GetById(user, readingSheet).Build();
        var unitOffWork = UnitOffWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        return new UpdateReadingSheetUseCase(loggedUser, updateOnlyRepository, unitOffWork, mapper);
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        var loggedUser = UserBuilder.Build();
        var readingSheet = ReadingSheetBuilder.Build(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheet);

        var act = async () => await useCase.Execute(request, readingSheet.Id);

        await act.ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Error_Title_Empty()
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = string.Empty;
        var loggedUser = UserBuilder.Build();
        var readingSheet = ReadingSheetBuilder.Build(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheet);

        var act = async () => await useCase.Execute(request, readingSheet.Id);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.TITLE_REQUIRED));
    }

    [Fact]
    public async Task Error_Reading_Sheet_Not_Found()
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(request, id: 100);

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.READING_SHEET_NOT_FOUND));
    }
}
