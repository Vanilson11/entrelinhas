using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.ReadingSheets.Register;

public class RegisterReadingSheetTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/readingSheet";
    private readonly string _token;
    public RegisterReadingSheetTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestReadingSheetJsonBuilder.Build();

        var result = await DoPost(requestUri: METHOD, request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.Created);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("id").GetInt64().ShouldBeGreaterThanOrEqualTo(0);
        response.RootElement.GetProperty("title_book").GetString().ShouldBe(request.Title_book);
        response.RootElement.GetProperty("author_book").GetString().ShouldBe(request.Author_book);
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Title_Empty(string culture)
    {
        var request = RequestReadingSheetJsonBuilder.Build();
        request.Title_book = string.Empty;

        var result = await DoPost(requestUri: METHOD, request: request, token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(error => error.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("TITLE_REQUIRED", new CultureInfo(culture));

        errors.Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(expectedMessage));
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var request = RequestReadingSheetJsonBuilder.Build();

        var result = await DoPost(requestUri: METHOD, request: request);

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
