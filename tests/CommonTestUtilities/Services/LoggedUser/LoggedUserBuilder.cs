using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Services.LoggedUser;
using Moq;

namespace CommonTestUtilities.Services.LoggedUser;

public class LoggedUserBuilder
{
    public static ILoggedUser Build(User user)
    {
        var mock = new Mock<ILoggedUser>();

        mock.Setup(loggedUser => loggedUser.Get()).ReturnsAsync(user);

        return mock.Object;
    }
}
