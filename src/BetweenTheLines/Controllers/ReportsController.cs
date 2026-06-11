using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBookByMonth;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBooksByGenderAndMonth;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterUnreadBookByMonth;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace BetweenTheLines.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReportsController : ControllerBase
{
    [HttpGet("books-read/excel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> FilterBooksReadByMont(
        [FromServices] IReportFilterBooksReadByMonthExcelUseCase useCase,
        [FromQuery] DateOnly month
        )
    {
        byte[] file = await useCase.Execute(month);

        if (file.Length > 0)
            return File(file, MediaTypeNames.Application.Octet, "ReportBooksReadOnMonth.xlsx");

        return NoContent();
    }

    [HttpGet("books-read-by-gender/excel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> FilterReadBooksByGenderAndMonth(
        [FromServices] IReportFilterReadBooksByGenderAndMonthUseCase useCase,
        [FromQuery] string gender,
        [FromQuery] DateOnly month
        )
    {
        byte[] file = await useCase.Execute(gender, month);

        if (file.Length > 0)
            return File(file, MediaTypeNames.Application.Octet, "ReportBooksReadByGenderAndMonth.xlsx");

        return NoContent();
    }

    [HttpGet("books-unread/excel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> FilterUnreadBooksByMonth(
        [FromServices] IReportUnreadBooksByMonthUseCase useCase,
        [FromQuery] DateOnly month
        )
    {
        byte[] file = await useCase.Execute(month);

        if (file.Length > 0)
            return File(file, MediaTypeNames.Application.Octet, "ReportUnreadBooksByMonth.xlsx");

        return NoContent();
    }

    [HttpGet()]
    [Route("pdf/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GenerateReadingSheet(
        [FromServices] IReportReadingSheetBookUseCase useCase,
        [FromRoute] long id
        )
    {
        byte[] file = await useCase.Execute(id);

        if (file.Length > 0)
            return File(file, MediaTypeNames.Application.Pdf, "ReadingSheetBook.pdf");

        return NoContent();
    }
}
