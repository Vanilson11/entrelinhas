using BetweenTheLines.Application.UseCases.Users.UpdateProfile;
using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;

namespace Validator.Test.UseCases.Users.UpdateProfile;

public class UpdateProfileValidatorTests
{
    [Fact]
    public void Success()
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        var validator = new UpdateProfileValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("     ")]
    [InlineData(null)]
    public void Error_Name_Empty(string name)
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Name = name;
        var validator = new UpdateProfileValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.Single()
            .ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.NAM_EMPTY));
    }

    [Fact]
    public void Error_Name_Min_Length()
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Name = "a";
        var validator = new UpdateProfileValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.Single()
            .ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.NAME_MIN_LENGTH));
    }

    [Fact]
    public void Error_Name_Max_Length()
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Name = new string('a', 101);
        var validator = new UpdateProfileValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.Single()
            .ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.NAME_MAX_LENGTH));
    }

    [Theory]
    [InlineData("")]
    [InlineData("     ")]
    [InlineData(null)]
    public void Error_Email_Empty(string email)
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Email = email;
        var validator = new UpdateProfileValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.Single()
            .ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.EMAIL_EMPTY));
    }

    [Fact]
    public void Error_Email_Invalid()
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Email = "invalid-email";
        var validator = new UpdateProfileValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.Single()
            .ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.EMAIL_INVALID));
    }
}
