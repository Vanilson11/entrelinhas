using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories.ReadingSheets;

public class ReadingSheetReadOnlyRepositoryBuilder
{
    private readonly Mock<IReadingSheetReadOnlyRepository> _mock;
    public ReadingSheetReadOnlyRepositoryBuilder()
    {
        _mock = new Mock<IReadingSheetReadOnlyRepository>();
    }

    public ReadingSheetReadOnlyRepositoryBuilder GetAll(User user, List<ReadingSheet> readingSheets)
    {
        _mock.Setup(repository => repository.GetAll(user)).ReturnsAsync(readingSheets);

        return this;
    }

    public ReadingSheetReadOnlyRepositoryBuilder FilterReadBooksByMonth(User user, List<ReadingSheet> readingSheets)
    {
        _mock.Setup(repository => repository.FilterReadBooksByMonth(user, It.IsAny<DateOnly>())).ReturnsAsync(readingSheets);

        return this;
    }

    public ReadingSheetReadOnlyRepositoryBuilder FilterReadBooksByGenderAndMonth(User user, List<ReadingSheet> readingSheets)
    {
        _mock.Setup(repository => repository.FilterReadBooksByGenderAndMonth(It.IsAny<string>(), It.IsAny<DateOnly>(), user)).ReturnsAsync(readingSheets);

        return this;
    }

    public ReadingSheetReadOnlyRepositoryBuilder FilterUnreadBooksByMonth(User user, List<ReadingSheet> readingSheets)
    {
        _mock.Setup(repository => repository.FilterUnreadBooksByMonth(user, It.IsAny<DateOnly>())).ReturnsAsync(readingSheets);

        return this;
    }

    public ReadingSheetReadOnlyRepositoryBuilder GetById(User user, ReadingSheet? readingSheet)
    {
        if(readingSheet is not null)
        {
            _mock.Setup(repository => repository.GetById(user, It.IsAny<long>())).ReturnsAsync(readingSheet);
        }

        return this;
    }

    public IReadingSheetReadOnlyRepository Build() => _mock.Object;
}
