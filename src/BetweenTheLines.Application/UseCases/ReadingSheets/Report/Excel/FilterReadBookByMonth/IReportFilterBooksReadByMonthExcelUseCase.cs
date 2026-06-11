namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBookByMonth;
public interface IReportFilterBooksReadByMonthExcelUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
