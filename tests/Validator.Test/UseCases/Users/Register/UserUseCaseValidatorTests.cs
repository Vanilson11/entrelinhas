using BetweenTheLines.Application.UseCases.Users;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;

namespace Validator.Test.UseCases.Users.Register;
public class UserUseCaseValidatorTests
{
    private UserUseCaseValidator CreateValidator()
    {
        return new UserUseCaseValidator();
    }
    private RequestUserJson CreateRequest()
    {
        return RequestRegisterUserJsonBuilder.Build();
    }
    [Fact]
    public void Success()
    {
        var validator = CreateValidator();
        var request = CreateRequest();

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(true);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Error_Name_Empty(string name)
    {
        var validator = CreateValidator();
        var request = CreateRequest();
        request.Name = name;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.Equals(ResourceErrorMessages.NAM_EMPTY));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Error_Email_Empty(string email)
    {
        var validator = CreateValidator();
        var request = CreateRequest();
        request.Email = email;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.Equals(ResourceErrorMessages.EMAIL_EMPTY));
    }

    [Fact]
    public void Error_Email_Invalid()
    {
        var validator = CreateValidator();
        var request = CreateRequest();
        request.Email = "vanilson.com";

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.Equals(ResourceErrorMessages.EMAIL_INVALID));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Error_Password_Empty(string password)
    {
        var validator = CreateValidator();
        var request = CreateRequest();
        request.Password = password;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.Equals(ResourceErrorMessages.PASSWORD_EMPTY));
    }
}
