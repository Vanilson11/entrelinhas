using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.ReadingSheets.GetById;

public class GetReadingSheetByIdTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/readingSheet";
    private readonly string _token;
    private readonly ReadingSheet _readingSheet;
    public GetReadingSheetByIdTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
        _readingSheet = webApplicationFactory.User_Reading_Sheet1.GetReadingSheet();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(requestUri: $"{METHOD}/{_readingSheet.Id}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("id").GetInt64().ShouldBe(_readingSheet.Id);
        response.RootElement.GetProperty("title_book").GetString().ShouldBe(_readingSheet.Title_book);
        response.RootElement.GetProperty("author_book").GetString().ShouldBe(_readingSheet.Author_book);
        response.RootElement.GetProperty("num_pag").GetInt32().ShouldBe(_readingSheet.Num_pag);
        response.RootElement.GetProperty("gender").GetString().ShouldBe(_readingSheet.Gender);
        response.RootElement.GetProperty("publisher").GetString().ShouldBe(_readingSheet.Publisher);
        response.RootElement.GetProperty("date_start").GetDateTime().ShouldBe(_readingSheet.Date_start);
        response.RootElement.GetProperty("review").GetString().ShouldBe(_readingSheet.Review);
        response.RootElement.GetProperty("rating").GetInt32().ShouldBe((int)_readingSheet.Rating!);
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Reading_Sheet_Not_Found(string culture) 
    {
        var result = await DoGet(requestUri: $"{METHOD}/100", token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(error => error.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("READING_SHEET_NOT_FOUND", new CultureInfo(culture));

        errors.Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(expectedMessage));
    }

    [Fact]
    public async Task Error_Unauthorized()
    {
        var result = await DoGet(requestUri: $"{METHOD}/{_readingSheet.Id}");

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
