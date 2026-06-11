using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BetweenTheLines.Api.Fillters;

public class ExceptionFillter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if(context.Exception is BetweenTheLinesException)
        {
            HandleProjectException(context);
        }
        else
        {
            ThrowUnknowError(context);
        }
    }

    private void HandleProjectException(ExceptionContext context)
    {
        var betweenTheLinesException = (BetweenTheLinesException)context.Exception;
        var errorResponse = new ResponseErrorMessagesJson(betweenTheLinesException.GetErrors());

        context.HttpContext.Response.StatusCode = betweenTheLinesException.StatusCode;
        context.Result = new ObjectResult(errorResponse);
    }

    private void ThrowUnknowError(ExceptionContext context)
    {
        var errorMessagesResponse = new ResponseErrorMessagesJson(ResourceErrorMessages.UNKNOW_ERROR);

        context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = new ObjectResult(errorMessagesResponse);
    }
}
