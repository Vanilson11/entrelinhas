using BetweenTheLines.Application.UseCases.ReadingSheets.Register;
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

namespace UseCases.Test.ReadingSheets.Register;

public class RegisterReadingSheetUseCaseTests
{
    private RegisterReadingSheetUseCase CreateUseCase(User user)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var writeOnlyRepository = ReadingSheetWriteOnlyRepositoryBuilder.Build();
        var unitOffWork = UnitOffWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        return new RegisterReadingSheetUseCase(writeOnlyRepository, unitOffWork, mapper, loggedUser);
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var result = await useCase.Execute(request);

        result.ShouldNotBeNull();
        result.Id.ShouldBeGreaterThanOrEqualTo(0);
        result.Title_book.ShouldBe(request.Title_book);
        result.Author_book.ShouldBe(request.Author_book);
    }

    [Fact]
    public async Task Error_Title_Book_Empty()
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = string.Empty;
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.TITLE_REQUIRED));
    }
}
