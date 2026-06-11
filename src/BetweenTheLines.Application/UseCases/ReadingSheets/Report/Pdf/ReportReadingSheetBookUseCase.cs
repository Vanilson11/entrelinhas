using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Pdf.Fonts;
using BetweenTheLines.Domain.Enums;
using BetweenTheLines.Domain.Reports;
using BetweenTheLines.Domain.Repositories;
using BetweenTheLines.Domain.Services.LoggedUser;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace BetweenTheLines.Application.UseCases.ReadingSheets.Report.Pdf;
public class ReportReadingSheetBookUseCase : IReportReadingSheetBookUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IReadingSheetReadOnlyRepository _repository;

    public ReportReadingSheetBookUseCase(ILoggedUser loggedUser, IReadingSheetReadOnlyRepository repository)
    {
        _loggedUser = loggedUser;
        _repository = repository;
        GlobalFontSettings.FontResolver = new FontResolverReadingSheet();
    }
    public async Task<byte[]> Execute(long id)
    {
        var loggedUser = await _loggedUser.Get();

        var book = await _repository.GetById(loggedUser, id);

        if (book is null)
            return [];

        var document = CreateDocument(book.Title_book);
        var page = CreatePage(document);

        var title = page.AddParagraph();
        ConfigTitleOnPage(title, ResourceReportsMessages.READING_SHEET.ToUpper());

        var table = CreateTableBookInfos(page);
        
        var rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.TITLE, book.Title_book);

        rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.AUTHOR, book.Author_book);

        rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.NUMBER_PAGES, $"{book.Num_pag}");

        rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.GENDER, book.Gender);

        rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.PUBLISHER, book.Publisher);

        rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.DATE_START, book.Date_start.ToString("D"));

        if(book.Date_end is null)
        {
            rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.DATE_END, ResourceReportsMessages.READING_IN_PROGRESS);
        }
        else
        {
            rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.DATE_END, textContentParagrapg: book.Date_end.Value.ToString("D"));
        }

        if(book.Rating is null)
        {
            rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.RATING, "No rating");
        }
        else
        {
            rowOnTableInfoBook = CreateAndConfigRowOnTableBookInfos(table, ResourceReportsMessages.RATING, ConvertRatingEnum(book.Rating));
        }

        var title2 = page.AddParagraph();
        ConfigTitleOnPage(title2, ResourceReportsMessages.REVIEW.ToUpper());
        title2.Format.SpaceBefore = "60";

        var tableReview = page.AddTable();
        tableReview.AddColumn("500");
        tableReview.Format.Alignment = ParagraphAlignment.Left;

        var rowOnTableReview = tableReview.AddRow();

        if (book.Review is null)
        {
            rowOnTableReview.Cells[0].AddParagraph("No review");
        }
        else
        {
            rowOnTableReview.Cells[0].AddParagraph(book.Review);
            rowOnTableReview.Cells[0].Format.Font = new Font { Name = FontsHelper.CAVEAT_REGULAR, Size = 12 };
            rowOnTableReview.Cells[0].Format.Alignment = ParagraphAlignment.Left;
        }

        return RenderDocument(document);
    }

    private Document CreateDocument(string nameBook)
    {
        var document = new Document();

        var titleDoc = string.Format(ResourceReportsMessages.READING_SHEET_OF_BOOK, nameBook);
        document.Info.Title = titleDoc;
        document.Info.Author = "Between The Lines Project";

        var style = document.Styles["Normal"];
        style!.Font.Name = FontsHelper.CAVEAT_REGULAR;

        return document;
    }

    private Section CreatePage(Document document)
    {
        var section = document.AddSection();

        section.PageSetup = document.DefaultPageSetup.Clone();
        section.PageSetup.PageFormat = PageFormat.A4;

        section.PageSetup.TopMargin = 40;
        section.PageSetup.LeftMargin = 60;
        section.PageSetup.RightMargin = 60;
        section.PageSetup.BottomMargin = 40;

        return section;
    }

    private void ConfigTitleOnPage(Paragraph title, string text)
    {
        title.AddFormattedText(text, new Font { Name = FontsHelper.LIBRE_BASKERVILLE_BOLD, Size = 18 });
        title.Format.Alignment = ParagraphAlignment.Left;
        title.AddLineBreak();
        title.AddLineBreak();
        title.AddLineBreak();
    }

    private Table CreateTableBookInfos(Section page)
    {
        var table = page.AddTable();
        table.AddColumn("150");
        table.AddColumn("210");

        //table.Borders.Visible = true;
        table.Format.Alignment = ParagraphAlignment.Left;

        return table;
    }

    private Row CreateAndConfigRowOnTableBookInfos(Table table, string textMessage, string textContentParagrapg)
    {
        var row = table.AddRow();

        row.Height = 30;
        row.Cells[0].AddParagraph($"{textMessage}: ");
        row.Cells[0].Format.Font = new Font { Name = FontsHelper.LIBRE_BASKERVILLE_BOLD, Size = 12 };
        SetSyleForReadingSheetTableRow(row.Cells[0]);

        row.Cells[1].AddParagraph(textContentParagrapg);
        row.Cells[1].Format.Font = new Font { Name = FontsHelper.LIBRE_BASKERVILLE_REGULAR, Size = 12 };
        SetSyleForReadingSheetTableRow(row.Cells[1]);

        return row;
    }

    private void SetSyleForReadingSheetTableRow(Cell cell)
    {
        cell.Format.Alignment = ParagraphAlignment.Left;
        cell.VerticalAlignment = VerticalAlignment.Center;
    }

    private string ConvertRatingEnum(Rating? rating)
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

    private byte[] RenderDocument(Document document)
    {
        var renderer = new PdfDocumentRenderer { Document = document };

        renderer.RenderDocument();

        using var file = new MemoryStream();
        renderer.PdfDocument.Save(file);

        return file.ToArray();
    }
}
