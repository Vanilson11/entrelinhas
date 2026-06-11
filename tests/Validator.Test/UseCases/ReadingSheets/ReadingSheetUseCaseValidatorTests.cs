using BetweenTheLines.Communication.Enums;
using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using BetweenTheLines.Application.UseCases.ReadingSheets;

namespace Validator.Test.UseCases.ReadingSheets;
public class ReadingSheetUseCaseValidatorTests
{
    [Fact]
    public void Success()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(true);
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(null)]
    public void Error_Title_Book_Empty(string title)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = title;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.TITLE_REQUIRED));
    }

    [Fact]
    public void Error_Title_Book_Less_Than_Two_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.TITLE_LESS_THAN_TWO_CHARACTERS));
    }

    [Fact]
    public void Error_Title_Book_More_Than_One_Hundred_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = new string('A', 101);

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.TITLE_MORE_THAN_ONE_HUNDRED_CHARACTERS));
    }


    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(null)]
    public void Erro_Author_Empty(string author)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Author_book = author;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.AUTHOR_REQUIRED));
    }

    [Fact]
    public void Error_Author_Name_Less_Than_Two_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Author_book = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.AUTHOR_BOOK_NAME_LESS_THAN_TWO_CHARACTERS));
    }

    [Fact]
    public void Error_Author_Name_More_Than_One_Hundred_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Author_book = new string('A', 101);

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.AUTHOR_BOOK_NAME_MORE_ONE_HUNDRED_CHARACTERS));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(0)]
    [InlineData(-10)]
    public void Error_Num_Pag_Less_Than_Five(int numPag)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Num_pag = numPag;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.NUM_PAG_REQUIRED));
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(null)]
    public void Erro_Gender_Empty(string gender)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Gender = gender;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.GENDER_REQUIRED));
    }

    [Fact]
    public void Erro_Gender_Less_Than_Two_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Gender = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.GENDER_BOOK_LESS_THAN_TWO_CHARACTERS));
    }

    [Fact]
    public void Erro_Gender_More_Than_One_Hundred_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Gender = new string('A', 101);

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.GENDER_BOOK_MORE_ONE_HUNDRED_CHARACTERS));
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData(null)]
    public void Erro_Publisher_Empty(string publisher)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Publisher = publisher;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.PUBLISHER_REQUIRED));
    }

    [Fact]
    public void Erro_Publisher_Less_Than_Two_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Publisher = "a";

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.PUBLISHER_LESS_THAN_TWO_CHARACTERS));
    }

    [Fact]
    public void Erro_Publisher_More_Than_One_Hundred_Characters()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Publisher = new string('A', 101);

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single()
            .ShouldSatisfyAllConditions(erro => erro.ErrorMessage.ShouldBe(ResourceErrorMessages.PUBLISHER_MORE_ONE_HUNDRED_CHARACTERS));
    }

    [Fact]
    public void Error_On_Date_Start()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Date_start = DateTime.UtcNow.AddDays(1);

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.DATE_START_INVALID));
    }

    [Fact]
    public void Error_On_Date_End()
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Date_end = DateTime.UtcNow.AddDays(1);

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.DATE_END_INVALID));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-9)]
    [InlineData(9)]
    [InlineData(5)]
    public void Error_On_Rating(int rating)
    {
        var validator = new ReadingSheetUseCaseValidator();
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Rating = (Rating)rating;

        var result = validator.Validate(request);

        result.IsValid.ShouldBe(false);
        result.Errors.Single().ShouldSatisfyAllConditions(error => error.ErrorMessage.ShouldBe(ResourceErrorMessages.RATING_INVALID));
    }
}
