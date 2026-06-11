using BetweenTheLines.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories.ReadingSheets;

public class ReadingSheetWriteOnlyRepositoryBuilder
{
    public static IReadingSheetWriteOnlyRepository Build()
    {
        var mock = new Mock<IReadingSheetWriteOnlyRepository>();

        return mock.Object;
    }
}