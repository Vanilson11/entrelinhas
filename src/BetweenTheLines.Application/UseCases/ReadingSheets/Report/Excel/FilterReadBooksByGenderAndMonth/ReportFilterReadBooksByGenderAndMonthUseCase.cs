using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Enums;
using BetweenTheLines.Domain.Reports;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using ClosedXML.Excel;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBooksByGenderAndMonth;
public class ReportFilterReadBooksByGenderAndMonthUseCase : IReportFilterReadBooksByGenderAndMonthUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetReadOnlyRepository _repository;

    public ReportFilterReadBooksByGenderAndMonthUseCase(IReadingSheetReadOnlyRepository repository, ILoggedUser loggedUser)
    {
        _repository = repository;
        _loggedUser = loggedUser;
    }
    public async Task<byte[]> Execute(string gender, DateOnly month)
    {
        var user = await _loggedUser.Get();

        var readingSheets = await _repository.FilterReadBooksByGenderAndMonth(gender, month, user);

        if (readingSheets.Count == 0)
            return [];

        var workbook = new XLWorkbook();

        ConfigsGeneralWorkbook(workbook);

        var worksheet = workbook.AddWorksheet($"{gender}, {month:Y}");

        InserHeader(worksheet);

        InsertValuesOnCell(worksheet, readingSheets);

        ConfigColumns(worksheet);

        var file = new MemoryStream();
        workbook.SaveAs(file);

        return file.ToArray();
    }

    private void ConfigsGeneralWorkbook(XLWorkbook workbook)
    {
        workbook.Author = "Between The Lines Web";
        workbook.Style.Font.FontSize = 12;
        workbook.Style.Font.FontName = "Times New Roman";
    }

    private void InserHeader(IXLWorksheet worksheet)
    {
        worksheet.Cell("A1").Value = ResourceReportsMessages.TITLE;
        worksheet.Cell("B1").Value = ResourceReportsMessages.AUTHOR;
        worksheet.Cell("C1").Value = ResourceReportsMessages.GENDER;
        worksheet.Cell("D1").Value = ResourceReportsMessages.NUMBER_PAGES;
        worksheet.Cell("E1").Value = ResourceReportsMessages.PUBLISHER;
        worksheet.Cell("F1").Value = ResourceReportsMessages.DATE_START;
        worksheet.Cell("G1").Value = ResourceReportsMessages.DATE_END;
        worksheet.Cell("H1").Value = ResourceReportsMessages.REVIEW;
        worksheet.Cell("I1").Value = ResourceReportsMessages.RATING;

        worksheet.Cells("A1:I1").Style.Font.Bold = true;
        worksheet.Cells("A1:I1").Style.Fill.BackgroundColor = XLColor.FromHtml("#80D8C3");
        worksheet.Cells("A1:I1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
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
            worksheet.Cell($"G{raw}").Value = sheet.Date_end;
            worksheet.Cell($"H{raw}").Value = sheet.Review;
            worksheet.Cell($"I{raw}").Value = ConvertRating(sheet.Rating);
        }
    }

    private string ConvertRating(Rating? rating)
    {
        return rating switch
        {
            Rating.VeryBad => ResourceReportsMessages.VERY_BAD,
            Rating.Bad => ResourceReportsMessages.BAD,
            Rating.MoreOrLess => ResourceReportsMessages.MORE_OR_LESS,
            Rating.Good => ResourceReportsMessages.GOOD,
            Rating.VeryGood => ResourceReportsMessages.VERY_GOOD,
            _ => string.Empty
        };
    }

    private void ConfigColumns(IXLWorksheet worksheet)
    {
        worksheet.Column("A").Width = 30;
        worksheet.Column("B").Width = 30;
        worksheet.Column("C").Width = 20;
        worksheet.Column("D").Width = 19;
        worksheet.Column("E").Width = 30;
        worksheet.Column("F").Width = 20;
        worksheet.Column("G").Width = 20;
        worksheet.Column("H").Width = 50;
        worksheet.Column("I").Width = 10;
    }
}
