using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Exception;
using FluentValidation;

namespace BetweenTheLines.Application.UseCases.Users;
public class UserUseCaseValidator : AbstractValidator<RequestUserJson>
{
    public UserUseCaseValidator()
    {
        RuleFor(user => user.Name).NotEmpty().WithMessage(ResourceErrorMessages.NAM_EMPTY);
        RuleFor(user => user.Email)
            .NotEmpty().WithMessage(ResourceErrorMessages.EMAIL_EMPTY)
            .EmailAddress().WithMessage(ResourceErrorMessages.EMAIL_INVALID)
            .When(user => string.IsNullOrWhiteSpace(user.Email) == false, ApplyConditionTo.CurrentValidator);
        RuleFor(user => user.Password).SetValidator(new PasswordValidator<RequestUserJson>());
    }
}
