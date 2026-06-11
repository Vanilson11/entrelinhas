
using System.Net;

namespace BetweenTheLines.Exception.ExceptionBase;
public class InvalidLoginException : BetweenTheLinesException
{
    public override int StatusCode => (int)HttpStatusCode.Unauthorized;

    public InvalidLoginException() : base(ResourceErrorMessages.INVALID_LOGIN)
    {
        
    }

    public override List<string> GetErrors()
    {
        return [Message];
    }
}
