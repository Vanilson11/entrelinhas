using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Repositories;
public interface IReadingSheetReadOnlyRepository
{
    Task<List<ReadingSheet>> GetAll(User user);

    Task<ReadingSheet?> GetById(User user, long id);

    Task<List<ReadingSheet>> FilterReadBooksByMonth(User user, DateOnly month);

    Task<List<ReadingSheet>> FilterUnreadBooksByMonth(User user, DateOnly month);

    Task<List<ReadingSheet>> FilterReadBooksByGenderAndMonth(string gender, DateOnly month, User user);
}
