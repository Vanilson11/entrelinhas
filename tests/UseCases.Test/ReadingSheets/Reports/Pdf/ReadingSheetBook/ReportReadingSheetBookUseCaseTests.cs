using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Pdf;
using BetweenTheLines.Domain.Entities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories.ReadingSheets;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.ReadingSheets.Reports.Pdf.ReadingSheetBook;

public class ReportReadingSheetBookUseCaseTests
{
    private ReportReadingSheetBookUseCase CreateUseCase(User user, ReadingSheet? readingSheet = null)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var readOnlyRepository = new ReadingSheetReadOnlyRepositoryBuilder().GetById(user, readingSheet).Build();

        return new ReportReadingSheetBookUseCase(loggedUser, readOnlyRepository);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var readingSheet = ReadingSheetBuilder.Build(loggedUser);
        var useCase = CreateUseCase(loggedUser, readingSheet);

        var result = await useCase.Execute(readingSheet.Id);

        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }
}
