using BetweenTheLines.Application.UseCases.Users.UpdateProfile;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Users;
using CommonTestUtilities.Requests;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.Users.UpdateProfile;

public class UpdateProfileUseCaseTests
{
    private UpdateProfileUseCase CreateUseCase(User user, string? email = null)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var updateOnlyUsersRepository = new UpdateOnlyUsersRepositoryBuilder().GetById(user).Build();
        var readOnlyUsersRepository = new ReadOnlyUsersRepositoryBuilder().EmailExists(email).Build();
        var unitOffWork = UnitOffWorkBuilder.Build();

        return new UpdateProfileUseCase(
            loggedUser,
            updateOnlyUsersRepository,
            readOnlyUsersRepository,
            unitOffWork
        );
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestUpdateProfileJsonBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(request);

        await act.ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Error_Name_Empty()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Name = string.Empty;
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.NAM_EMPTY));
    }

    [Fact]
    public async Task Error_User_With_Email_Exists()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestUpdateProfileJsonBuilder.Build();
        var useCase = CreateUseCase(loggedUser, request.Email);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.EMAIL_ALREADY_REGISTERED));
    }
}
