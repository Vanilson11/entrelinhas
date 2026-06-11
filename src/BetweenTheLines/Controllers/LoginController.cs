using BetweenTheLines.Application.UseCases.DoLogin;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BetweenTheLines.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterUserJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromServices] IDoLoginUseCase useCase,
        [FromBody] RequestDoLoginJson request
        )
    {
        var response = await useCase.Execute(request);

        return Ok(response);
    }
}
