using BetweenTheLines.Domain.Entities;

namespace WebApi.Test.Resources;

public class ReadingSheetIdentityManager
{
    private readonly ReadingSheet _readingSheet;
    public ReadingSheetIdentityManager(ReadingSheet readingSheet)
    {
        _readingSheet = readingSheet;
    }

    public ReadingSheet GetReadingSheet() => _readingSheet;
    public DateTime GetDateStart() => _readingSheet.Date_start;
    public DateTime? GetDateEnd() => _readingSheet.Date_end;
    public string GetGenderBook() => _readingSheet.Gender;
}
