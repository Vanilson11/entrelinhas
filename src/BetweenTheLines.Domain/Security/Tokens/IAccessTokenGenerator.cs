using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Security.Tokens;
public interface IAccessTokenGenerator
{
    string Generate(User user);
}
