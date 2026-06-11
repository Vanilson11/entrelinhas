using BetweenTheLines.Application.UseCases.ReadingSheets.Delete;
using BetweenTheLines.Application.UseCases.ReadingSheets.GetAll;
using BetweenTheLines.Application.UseCases.ReadingSheets.GetBooksReadByMont;
using BetweenTheLines.Application.UseCases.ReadingSheets.GetById;
using BetweenTheLines.Application.UseCases.ReadingSheets.Register;
using BetweenTheLines.Application.UseCases.ReadingSheets.Update;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BetweenTheLines.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReadingSheetController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseReadingSheetsJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllSheets([FromServices] IGetAllReadingSheetsUseCase useCase)
    {
        var response = await useCase.Execute();

        return Ok(response);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseReadingSheetJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReadingSheetById(
        [FromServices] IGetReadingSheetByIdUseCase useCase,
        [FromRoute] long id
        )
    {
        var response = await useCase.Execute(id);

        return Ok(response);
    }

    [HttpGet("books-read")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseReadingSheetsJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBooksReadByMont(
        [FromServices] IGetBooksReadByMontUseCase useCase,
        [FromQuery] DateOnly month
        )
    {
        var response = await useCase.Execute(month);

        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseRegisterReadingSheetJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterReadingSheet(
        [FromServices] IRegisterReadingSheetUseCase useCase,
        [FromBody] RequestReadingSheetJson request
        )
    {
        var response = await useCase.Execute(request);

        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateReadingSheet([FromServices] IUpdateReadingSheetUseCase useCase,
        [FromBody] RequestReadingSheetJson request,
        [FromRoute] long id)
    {
        await useCase.Execute(request, id);

        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReadinSheet([FromServices] IDeleteReadingSheetUseCase useCase, [FromRoute] long id)
    {
        await useCase.Execute(id);

        return NoContent();
    }
}
