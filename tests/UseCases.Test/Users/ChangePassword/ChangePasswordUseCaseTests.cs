using BetweenTheLines.Application.UseCases.Users.ChangePassword;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using CommonTestUtilities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Users;
using CommonTestUtilities.Requests;
using CommonTestUtilities.Services.LoggedUser;
using Shouldly;

namespace UseCases.Test.Users.ChangePassword;

public class ChangePasswordUseCaseTests
{
    private ChangePasswordUseCase CreateUseCase(User user, string? password = null)
    {
        var loggedUser = LoggedUserBuilder.Build(user);
        var updateOnlyRepository = new UpdateOnlyUsersRepositoryBuilder().GetById(user).Build();
        var passwordEncripter = new PasswordEncripterBuilder().Verify(password).Build();
        var unitOffWork = UnitOffWorkBuilder.Build();

        return new ChangePasswordUseCase(loggedUser, updateOnlyRepository, passwordEncripter, unitOffWork);
    }

    [Fact]
    public async Task Success()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestChangePasswordJsonBuilder.Build();
        var useCase = CreateUseCase(loggedUser, request.CurrentPassword);

        var act = async () => await useCase.Execute(request);

        await act.ShouldNotThrowAsync();
    }

    [Fact]
    public async Task Error_New_Password_Empty()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestChangePasswordJsonBuilder.Build();
        request.NewPassword = string.Empty;
        var useCase = CreateUseCase(loggedUser, request.CurrentPassword);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.StatusCode.ShouldBe(400);
        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.PASSWORD_EMPTY));
    }

    [Fact]
    public async Task Error_Current_Password_Different()
    {
        var loggedUser = UserBuilder.Build();
        var request = RequestChangePasswordJsonBuilder.Build();
        var useCase = CreateUseCase(loggedUser);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<ErrorOnValidationException>();

        result.StatusCode.ShouldBe(400);
        result.GetErrors().Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(ResourceErrorMessages.CURRENT_PASSWORD_DIFFERENT_PASSWORD));
    }
}
