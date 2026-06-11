using BetweenTheLines.Communication.Requests;
using FluentValidation;

namespace BetweenTheLines.Application.UseCases.Users.ChangePassword;

public class ChangePasswordValidator : AbstractValidator<RequestChangePasswordJson>
{
    public ChangePasswordValidator()
    {
        RuleFor(r => r.NewPassword).SetValidator(new PasswordValidator<RequestChangePasswordJson>());
    }
}
