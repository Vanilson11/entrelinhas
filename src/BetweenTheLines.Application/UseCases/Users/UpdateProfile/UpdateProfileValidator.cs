using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Exception;
using FluentValidation;

namespace BetweenTheLines.Application.UseCases.Users.UpdateProfile;

public class UpdateProfileValidator : AbstractValidator<RequestUpdateProfileJson>
{
    public UpdateProfileValidator()
    {
        RuleFor(r => r.Name).NotEmpty().WithMessage(ResourceErrorMessages.NAM_EMPTY)
            .MinimumLength(2).WithMessage(ResourceErrorMessages.NAME_MIN_LENGTH)
            .When(r => string.IsNullOrWhiteSpace(r.Name) == false, ApplyConditionTo.CurrentValidator)
            .MaximumLength(100).WithMessage(ResourceErrorMessages.NAME_MAX_LENGTH);
        RuleFor(r => r.Email).NotEmpty().WithMessage(ResourceErrorMessages.EMAIL_EMPTY)
            .EmailAddress().WithMessage(ResourceErrorMessages.EMAIL_INVALID)
            .When(r => string.IsNullOrWhiteSpace(r.Email) == false, ApplyConditionTo.CurrentValidator);
    }
}
