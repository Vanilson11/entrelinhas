namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBooksByGenderAndMonth;
public interface IReportFilterReadBooksByGenderAndMonthUseCase
{
    Task<byte[]> Execute(string gender, DateOnly month);
}
