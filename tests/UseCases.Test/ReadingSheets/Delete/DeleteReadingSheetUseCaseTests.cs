using BetweenTheLines.Application.UseCases.ReadingSheets.Delete;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.Delete;

public class DeleteReadingSheetUseCaseTests
{
    private DeleteReadingSheetUseCase CreateUseCase(User user, ReadingSheet? readingSheet = null)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var writeOnlyRepository = ReadingSheetWriteOnlyRepositoryBuilder.Build();
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().GetById(user, readingSheet).Build();
        var unitOffWork = UnitOffWorkBuilder.Build();

        return new DeleteReadingSheetUseCase(loggedUser, writeOnlyRepository, readOnlyRepository, unitOffWork);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheet = ReadingSheetBuilder.Build(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheet);

        var act = async () => await useCase.Execute(readingSheet.Id);

        await act.ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Error_Reading_Sheet_Not_Found()
    {
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(id: 100);

        var result = await act.ShouldThrowAsync<NotFoundException>();

        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.READING_SHEET_NOT_FOUND));
    }
}
