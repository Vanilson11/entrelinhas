using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories.Users;

public class UpdateOnlyUsersRepositoryBuilder
{
    private readonly Mock<IUpdateOnlyUsersRepository> _mock;

    public UpdateOnlyUsersRepositoryBuilder()
    {
        _mock = new Mock<IUpdateOnlyUsersRepository>();
    }

    public UpdateOnlyUsersRepositoryBuilder GetById(User? user)
    {
        if(user is not null)
        {
            _mock.Setup(repository => repository.GetById(It.IsAny<long>())).ReturnsAsync(user);
        }

        return this;
    }

    public IUpdateOnlyUsersRepository Build()
    {
        return _mock.Object;
    }
}
