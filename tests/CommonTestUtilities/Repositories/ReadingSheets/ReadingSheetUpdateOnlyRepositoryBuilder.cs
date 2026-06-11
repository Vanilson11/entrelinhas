using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories.ReadingSheets;

public class ReadingSheetUpdateOnlyRepositoryBuilder
{
    private readonly Mock<IReadingSheetUpdateOnlyRepository> _mock;
    public ReadingSheetUpdateOnlyRepositoryBuilder()
    {
        _mock = new Mock<IReadingSheetUpdateOnlyRepository>();
    }

    public ReadingSheetUpdateOnlyRepositoryBuilder GetById(User user, ReadingSheet? readingSheet)
    {
        if(readingSheet is not null)
        {
            _mock.Setup(repository => repository.GetById(user, It.IsAny<long>())).ReturnsAsync(readingSheet);
        }

        return this;
    }

    public IReadingSheetUpdateOnlyRepository Build() => _mock.Object;
}
