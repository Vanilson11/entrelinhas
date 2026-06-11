using BetweenTheLines.Application.UseCases.ReadingSheets.GetById;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using CommonTestUtilities.AutoMapper;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.GetById;

public class GetReadingSheetByIdUseCaseTests
{
    private GetReadingSheetByIdUseCase CreateUseCase(User user, ReadingSheet? readingSheet = null)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().GetById(user, readingSheet).Build();
        var mapper = MapperBuilder.Build();

        return new GetReadingSheetByIdUseCase(loggedUser, readOnlyRepository, mapper);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheet = ReadingSheetBuilder.Build(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheet);

        var result = await useCase.Execute(readingSheet.Id);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(readingSheet.Id);
        result.Title_book.ShouldBe(readingSheet.Title_book);
        result.Author_book.ShouldBe(readingSheet.Author_book);
        result.Num_pag.ShouldBe(readingSheet.Num_pag);
        result.Gender.ShouldBe(readingSheet.Gender);
        result.Publisher.ShouldBe(readingSheet.Publisher);
        result.Date_start.ShouldBe(readingSheet.Date_start);
        result.Rating.Equals((BetweenTheLines.Communication.Enums.Rating)readingSheet.Rating!).ShouldBeTrue();
        result.Review.ShouldBe(readingSheet.Review);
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
