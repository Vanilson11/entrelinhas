using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Repositories;
public interface IReadingSheetUpdateOnlyRepository
{
    Task<ReadingSheet?> GetById(User user, long id);

    void Update(ReadingSheet readingSheet);
}
