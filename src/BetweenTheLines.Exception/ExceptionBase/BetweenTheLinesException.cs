namespace BetweenTheLines.Exception.ExceptionBase;
public abstract class BetweenTheLinesException : SystemException
{
    protected BetweenTheLinesException(string message) : base(message) { }

    public abstract int StatusCode { get; }
    public abstract List<string> GetErrors();
}
