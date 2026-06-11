
using System.Net;

namespace BetweenTheLines.Exception.ExceptionBase;
public class NotFoundException : BetweenTheLinesException
{
    public NotFoundException(string message) : base(message)
    {
        
    }

    public override int StatusCode => (int)HttpStatusCode.NotFound;

    public override List<string> GetErrors()
    {
        return [Message];
    }
}
