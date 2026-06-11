using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Repositories;
public interface IReadingSheetWriteOnlyRepository
{
    Task Add(ReadingSheet readingSheet);
    Task Delete(long id);
}
