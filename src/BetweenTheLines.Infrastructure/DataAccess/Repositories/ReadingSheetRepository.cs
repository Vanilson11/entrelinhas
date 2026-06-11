using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BetweenTheLines.Infrastructure.DataAccess.Repositories;
internal class ReadingSheetRepository : IReadingSheetReadOnlyRepository, IReadingSheetWriteOnlyRepository, IReadingSheetUpdateOnlyRepository
{
    private readonly BetweenTheLinesDbContext _dbContext;

    public ReadingSheetRepository(BetweenTheLinesDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<ReadingSheet>> GetAll(User user) => await _dbContext.Readingsheets.AsNoTracking().Where(u => u.UserId == user.Id).ToListAsync();

    async Task<ReadingSheet?> IReadingSheetReadOnlyRepository.GetById(User user, long id)
    {
        return await _dbContext.Readingsheets.AsNoTracking().FirstOrDefaultAsync(sheet => sheet.Id == id && sheet.UserId == user.Id);
    }

    async Task<ReadingSheet?> IReadingSheetUpdateOnlyRepository.GetById(User user, long id) 
    { 
        return await _dbContext.Readingsheets.FirstOrDefaultAsync(sheet => sheet.Id == id && sheet.UserId == user.Id);
    }

    public async Task Add(ReadingSheet readingSheet) => await _dbContext.Readingsheets.AddAsync(readingSheet);

    public void Update(ReadingSheet readingSheet)
    {
        _dbContext.Readingsheets.Update(readingSheet);
    }

    public async Task Delete(long id)
    {
        var result = await _dbContext.Readingsheets.FirstAsync(sheet => sheet.Id == id);

        _dbContext.Readingsheets.Remove(result);
    }

    public async Task<List<ReadingSheet>> FilterReadBooksByMonth(User user, DateOnly month)
    {
        var startMonth = new DateTime(year: month.Year, month: month.Month, day: 1).Date;
        var daysInTheMonth = DateTime.DaysInMonth(year: month.Year, month: month.Month);
        var endMonth = new DateTime(year: month.Year, month: month.Month, day: daysInTheMonth, hour: 23, minute: 59, second: 59);

        return await _dbContext.Readingsheets.AsNoTracking()
            .Where(sheet => sheet.Date_end >= startMonth && sheet.Date_end <= endMonth && sheet.UserId == user.Id)
            .OrderBy(sheet => sheet.Num_pag)
            .ThenBy(sheet => sheet.Author_book)
            .ToListAsync();
    }

    public async Task<List<ReadingSheet>> FilterUnreadBooksByMonth(User user, DateOnly month)
    {
        var startMonth = new DateTime(year: month.Year, month: month.Month, day: 1).Date;
        var daysInTheMonth = DateTime.DaysInMonth(year: month.Year, month: month.Month);
        var endMonth = new DateTime(year: month.Year, month: month.Month, day: daysInTheMonth, hour: 23, minute: 59, second: 59);

        return await _dbContext.Readingsheets.AsNoTracking()
            .Where(sheet => sheet.Date_start >= startMonth && sheet.Date_start <= endMonth && sheet.Date_end == null && sheet.UserId == user.Id)
            .OrderBy(sheet => sheet.Num_pag)
            .ThenBy(sheet => sheet.Author_book)
            .ToListAsync();
    }

    public async Task<List<ReadingSheet>> FilterReadBooksByGenderAndMonth(string gender, DateOnly month, User user)
    {
        var startMonth = new DateTime(year: month.Year, month: month.Month, day: 1).Date;
        var daysInMonth = DateTime.DaysInMonth(year: month.Year, month: month.Month);
        var endMonth = new DateTime(year: month.Year, month: month.Month, day: daysInMonth, hour: 23, minute: 59, second: 59);

        return await _dbContext.Readingsheets.AsNoTracking()
            .Where(sheet => sheet.Date_end >= startMonth && sheet.Date_end <= endMonth && sheet.Gender.Contains(gender) && sheet.UserId == user.Id)
            .OrderBy(sheet => sheet.Num_pag)
            .ThenBy(sheet => sheet.Gender)
            .ToListAsync();
    }
}
