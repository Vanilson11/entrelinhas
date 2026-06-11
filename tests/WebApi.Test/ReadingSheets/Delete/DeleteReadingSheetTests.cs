using BetweenTheLines.Domain.Entities;
using BetweenTheLines.Exception;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.ReadingSheets.Delete;

public class DeleteReadingSheetTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/readingSheet";
    private readonly string _token;
    private readonly ReadingSheet _readingSheet;
    public DeleteReadingSheetTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
        _readingSheet = webApplicationFactory.User_Reading_Sheet1.GetReadingSheet();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoDelete(requestUri: $"{METHOD}/{_readingSheet.Id}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        result = await DoGet($"api/readingSheet/{_readingSheet.Id}", token: _token);
        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Reading_Sheet_Not_Found(string culture)
    {
        var result = await DoDelete(requestUri: $"{METHOD}/100", token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(error => error.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("READING_SHEET_NOT_FOUND", new CultureInfo(culture));

        errors.Single()
            .ShouldBe(expectedMessage);
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var result = await DoDelete(requestUri: $"{METHOD}/100");

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
