using BetweenTheLines.Application.UseCases.DoLogin;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using BetweenTheLines.Exception.ExceptionBase;
using CommonTestUtilities;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Users;
using CommonTestUtilities.Requests;
using CommonTestUtilities.Security.Criptography;
using Shouldly;

namespace UseCases.Test.Login.DoLogin;
public class DoLoginUseCaseTests
{
    private DoLoginUseCase CreateUseCase(User? user, string? password = null)
    {
        var readOnlyRepository = new ReadOnlyUsersRepositoryBuilder().GetByEmail(user!).Build();
        var passwordEncrypter = new PasswordEncripterBuilder().Verify(password!).Build();
        var tokenGenerator = AccessTokenGeneratorBuilder.Build();
        return new DoLoginUseCase(readOnlyRepository, passwordEncrypter, tokenGenerator);
    }

    private RequestDoLoginJson CreateRequest()
    {
        return RequestDoLoginJsonBuilder.Build();
    }

    [Fact]
    public async Task Success()
    {
        var user = UserBuilder.Build();
        var request = CreateRequest();
        request.Email = user.Email;
        var useCase = CreateUseCase(user, request.Password);

        var result = await useCase.Execute(request);

        result.ShouldNotBeNull();
        result.Name.ShouldBe(user.Name);
        result.Token.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Error_User_Not_Exists()
    {
        var request = CreateRequest();
        var useCase = CreateUseCase(null, request.Password);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<InvalidLoginException>();
        result.GetErrors().Count.ShouldBe(1);
        var errorMessage = result.GetErrors().FirstOrDefault();
        errorMessage.ShouldBe(ResourceErrorMessages.INVALID_LOGIN);
    }

    [Fact]
    public async Task Error_Password_Unmatch()
    {
        var user = UserBuilder.Build();
        var request = CreateRequest();
        request.Email = user.Email;
        var useCase = CreateUseCase(user);

        var act = async () => await useCase.Execute(request);

        var result = await act.ShouldThrowAsync<InvalidLoginException>();
        result.GetErrors().Count.ShouldBe(1);
        var errorMessage = result.GetErrors().FirstOrDefault();
        errorMessage.ShouldBe(ResourceErrorMessages.INVALID_LOGIN);
    }
}
