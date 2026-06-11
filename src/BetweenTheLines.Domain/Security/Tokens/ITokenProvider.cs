namespace BetweenTheLines.Domain.Security.Tokens;

public interface ITokenProvider
{
    string GetTokenOnRequest();
}
