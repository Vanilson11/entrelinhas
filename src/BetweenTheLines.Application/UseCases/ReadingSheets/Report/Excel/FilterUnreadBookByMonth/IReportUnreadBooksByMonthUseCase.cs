namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterUnreadBookByMonth;
public interface IReportUnreadBooksByMonthUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
