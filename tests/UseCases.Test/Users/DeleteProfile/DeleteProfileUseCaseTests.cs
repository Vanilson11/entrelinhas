using BetweenTheLines.Application.UseCases.Users.DeleteProfile;
using BetweenTheLines.Domain.Entities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Users;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.Users.DeleteProfile;

public class DeleteProfileUseCaseTests
{
    private DeleteProfileUseCase CreateUseCase(User user)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var writeOnlyUsersRepository = WriteOnlyUsersRepositoryBuilder.Build();
        var updateOnlyUsersRepository = new UpdateOnlyUsersRepositoryBuilder().GetById(user).Build();
        var unitOffWork = UnitOffWorkBuilder.Build();

        return new DeleteProfileUseCase(loggedUser, writeOnlyUsersRepository, updateOnlyUsersRepository, unitOffWork);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute();

        await act.ShouldNotThrowAsync();
    }
}
