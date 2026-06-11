using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Security.Tokens;
using Moq;

namespace CommonTestUtilities.Security.Criptography;
public class AccessTokenGeneratorBuilder
{
    public static IAccessTokenGenerator Build()
    {
        var mock = new Mock<IAccessTokenGenerator>();

        mock.Setup(accessTokenGenerator => accessTokenGenerator.Generate(It.IsAny<User>())).Returns("token_teste");

        return mock.Object;
    }
}
