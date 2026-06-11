namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Pdf;
public interface IReportReadingSheetBookUseCase
{
    Task<byte[]> Execute(long id);
}
