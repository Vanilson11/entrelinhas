using BetweenTheLines.Application.UseCases.Users;
using BetweenTheLines.Communication.Requests;
using FluentValidation;
using Shouldly;

namespace Validator.Test.UseCases.Users;
public class PasswordValidatorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("a")]
    [InlineData("aa")]
    [InlineData("aaa")]
    [InlineData("aaaa")]
    [InlineData("aaaaa")]
    [InlineData("aaaaaa")]
    [InlineData("aaaaaaa")]
    [InlineData("aaaaaaaa")]
    [InlineData("AAAAAAAA")]
    [InlineData("Aaaaaaaa")]
    [InlineData("Aaaaaaa1")]
    public void Error_Password_Invalid(string password)
    {
        var validator = new PasswordValidator<RequestUserJson>();

        var result = validator.IsValid(new ValidationContext<RequestUserJson>(new RequestUserJson()), password);

        result.ShouldBe(false);
    }
}
