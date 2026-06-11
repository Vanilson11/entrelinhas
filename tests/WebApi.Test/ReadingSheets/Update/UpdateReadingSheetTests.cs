using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.ReadingSheets.Update;

public class UpdateReadingSheetTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/readingSheet";
    private readonly string _token;
    private readonly ReadingSheet _readingSheet;
    public UpdateReadingSheetTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
        _readingSheet = webApplicationFactory.User_Reading_Sheet1.GetReadingSheet();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestReadingSheetJsonBuilder.Build();

        var result = await DoPut(requestUri: $"{METHOD}/{_readingSheet.Id}", request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Title_Empty(string culture)
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = string.Empty;

        var result = await DoPut(requestUri: $"{METHOD}/{_readingSheet.Id}", request: request, token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(error => error.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("TITLE_REQUIRED", new CultureInfo(culture));

        errors.Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(expectedMessage));
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Reading_Sheet_Not_Found(string culture)
    {
        var request = RequestReadingSheetJsonBuilder.Build();

        var result = await DoPut(requestUri: $"{METHOD}/100", request: request, token: _token, culture: culture);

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
    public async Task Error_Unauthorized_User()
    {
        var request = RequestReadingSheetJsonBuilder.Build();

        var result = await DoPut(requestUri: $"{METHOD}/{_readingSheet.Id}", request: request);

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
