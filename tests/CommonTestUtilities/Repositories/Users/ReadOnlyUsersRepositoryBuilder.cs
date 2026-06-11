using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories.Users;
public class ReadOnlyUsersRepositoryBuilder
{
    private readonly Mock<IReadOnlyUsersRepository> _repository;

    public ReadOnlyUsersRepositoryBuilder()
    {
        _repository = new Mock<IReadOnlyUsersRepository>();
    }

    public ReadOnlyUsersRepositoryBuilder EmailExists(string? email)
    {
        if(string.IsNullOrWhiteSpace(email) == false)
        {
            _repository.Setup(readOnlyRepository => readOnlyRepository.EmailExists(email)).ReturnsAsync(true);
        }

        return this;
    }

    public ReadOnlyUsersRepositoryBuilder GetByEmail(User user)
    {
        if(user != null)
        {
            _repository.Setup(readOnlyRepository => readOnlyRepository.GetByEmail(user.Email)).ReturnsAsync(user);
        }

        return this;
    }

    public ReadOnlyUsersRepositoryBuilder GetById(User user)
    {
        if (user != null)
        {
            _repository.Setup(readOnlyRepository => readOnlyRepository.GetById(It.IsAny<long>())).ReturnsAsync(user);
        }

        return this;
    }

    public IReadOnlyUsersRepository Build()
    {
        return _repository.Object;
    }
}
