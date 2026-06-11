using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Exception;
using FluentValidation;

namespace BetweenTheLines.Application.UseCases.ReadingSheets;
public class ReadingSheetUseCaseValidator : AbstractValidator<RequestReadingSheetJson>
{
    public ReadingSheetUseCaseValidator()
    {
        RuleFor(sheet => sheet.Title_book).NotEmpty().WithMessage(ResourceErrorMessages.TITLE_REQUIRED)
            .MinimumLength(2).WithMessage(ResourceErrorMessages.TITLE_LESS_THAN_TWO_CHARACTERS)
            .When(request => string.IsNullOrWhiteSpace(request.Title_book) == false, ApplyConditionTo.CurrentValidator)
            .MaximumLength(100).WithMessage(ResourceErrorMessages.TITLE_MORE_THAN_ONE_HUNDRED_CHARACTERS);
        RuleFor(sheet => sheet.Author_book).NotEmpty().WithMessage(ResourceErrorMessages.AUTHOR_REQUIRED)
            .MinimumLength(2).WithMessage(ResourceErrorMessages.AUTHOR_BOOK_NAME_LESS_THAN_TWO_CHARACTERS)
            .When(request => string.IsNullOrWhiteSpace(request.Author_book) == false, ApplyConditionTo.CurrentValidator)
            .MaximumLength(100).WithMessage(ResourceErrorMessages.AUTHOR_BOOK_NAME_MORE_ONE_HUNDRED_CHARACTERS);
        RuleFor(sheet => sheet.Num_pag).GreaterThan(5).WithMessage(ResourceErrorMessages.NUM_PAG_REQUIRED);
        RuleFor(sheet => sheet.Gender).NotEmpty().WithMessage(ResourceErrorMessages.GENDER_REQUIRED)
            .MinimumLength(2).WithMessage(ResourceErrorMessages.GENDER_BOOK_LESS_THAN_TWO_CHARACTERS)
            .When(request => string.IsNullOrWhiteSpace(request.Gender) == false, ApplyConditionTo.CurrentValidator)
            .MaximumLength(100).WithMessage(ResourceErrorMessages.GENDER_BOOK_MORE_ONE_HUNDRED_CHARACTERS);
        RuleFor(sheet => sheet.Publisher).NotEmpty().WithMessage(ResourceErrorMessages.PUBLISHER_REQUIRED)
            .MinimumLength(2).WithMessage(ResourceErrorMessages.PUBLISHER_LESS_THAN_TWO_CHARACTERS)
            .When(request => string.IsNullOrWhiteSpace(request.Publisher) == false, ApplyConditionTo.CurrentValidator)
            .MaximumLength(100).WithMessage(ResourceErrorMessages.PUBLISHER_MORE_ONE_HUNDRED_CHARACTERS);
        RuleFor(sheet => sheet.Date_start).LessThanOrEqualTo(DateTime.UtcNow).WithMessage(ResourceErrorMessages.DATE_START_INVALID);
        RuleFor(sheet => sheet.Date_end).LessThanOrEqualTo(DateTime.UtcNow).WithMessage(ResourceErrorMessages.DATE_END_INVALID);
        RuleFor(sheet => sheet.Rating).IsInEnum().WithMessage(ResourceErrorMessages.RATING_INVALID);
    }
}
