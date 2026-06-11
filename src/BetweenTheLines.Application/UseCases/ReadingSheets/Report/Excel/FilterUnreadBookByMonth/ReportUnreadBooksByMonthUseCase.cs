
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Reports;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using ClosedXML.Excel;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterUnreadBookByMonth;
public class ReportUnreadBooksByMonthUseCase : IReportUnreadBooksByMonthUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetReadOnlyRepository _repository;

    public ReportUnreadBooksByMonthUseCase(IReadingSheetReadOnlyRepository repository, ILoggedUser loggedUser)
    {
        _repository = repository;
        _loggedUser = loggedUser;
    }
    public async Task<byte[]> Execute(DateOnly month)
    {
        var loggedUser = await _loggedUser.Get();

        var readingSheets = await _repository.FilterUnreadBooksByMonth(loggedUser, month);

        if (readingSheets.Count == 0)
            return [];

        var workbook = new XLWorkbook();

        CongisGeneralWorkboo(workbook);

        var worksheet = workbook.AddWorksheet(month.ToString("Y"));

        InsertHeader(worksheet);

        InsertValuesOnCell(worksheet, readingSheets);

        ConfigColumns(worksheet);

        var file = new MemoryStream();
        workbook.SaveAs(file);

        return file.ToArray();
    }

    private void CongisGeneralWorkboo(XLWorkbook workbook)
    {
        workbook.Author = "Between The Lines Web";
        workbook.Style.Font.FontSize = 12;
        workbook.Style.Font.FontName = "Times New Roman";
    }

    private void InsertHeader(IXLWorksheet worksheet)
    {
        worksheet.Cell("A1").Value = ResourceReportsMessages.TITLE;
        worksheet.Cell("B1").Value = ResourceReportsMessages.AUTHOR;
        worksheet.Cell("C1").Value = ResourceReportsMessages.GENDER;
        worksheet.Cell("D1").Value = ResourceReportsMessages.NUMBER_PAGES;
        worksheet.Cell("E1").Value = ResourceReportsMessages.PUBLISHER;
        worksheet.Cell("F1").Value = ResourceReportsMessages.DATE_START;

        worksheet.Cells("A1:F1").Style.Font.Bold = true;
        worksheet.Cells("A1:F1").Style.Fill.BackgroundColor = XLColor.FromHtml("#80D8C3");
        worksheet.Cells("A1:F1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
    }

    private void ConfigColumns(IXLWorksheet worksheet)
    {
        worksheet.Column("A").Width = 30;
        worksheet.Column("B").Width = 30;
        worksheet.Column("C").Width = 20;
        worksheet.Column("D").Width = 19;
        worksheet.Column("E").Width = 30;
        worksheet.Column("F").Width = 20;
    }

    private void InsertValuesOnCell(IXLWorksheet worksheet, List<ReadingSheet> readingSheets)
    {
        var raw = 2;
        foreach(var sheet in readingSheets)
        {
            worksheet.Cell($"A{raw}").Value = sheet.Title_book;
            worksheet.Cell($"B{raw}").Value = sheet.Author_book;
            worksheet.Cell($"C{raw}").Value = sheet.Gender;
            worksheet.Cell($"D{raw}").Value = sheet.Num_pag;
            worksheet.Cell($"E{raw}").Value = sheet.Publisher;
            worksheet.Cell($"F{raw}").Value = sheet.Date_start;

            raw++;
        }
    }
}
