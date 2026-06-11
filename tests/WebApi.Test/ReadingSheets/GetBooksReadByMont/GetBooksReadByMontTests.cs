using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.ReadingSheets.GetBooksReadByMont;

public class GetBooksReadByMontTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/readingSheet/books-read";
    private readonly string _token;
    private readonly string _tokenAdmin;
    private readonly DateTime? _date;
    public GetBooksReadByMontTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User2.GetToken();
        _tokenAdmin = webApplicationFactory.User_Admin.GetToken();
        _date = webApplicationFactory.User_Reading_Sheet2.GetDateEnd();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(requestUri: $"{METHOD}?month={_date:yyyy-MM-dd}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("readingSheets").EnumerateArray().ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Success_Empty()
    {
        var result = await DoGet(requestUri: $"{METHOD}?month={_date:yyyy-MM-dd}", token: _tokenAdmin);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("readingSheets").EnumerateArray().ShouldBeEmpty();
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var result = await DoGet(requestUri: $"{METHOD}?month={_date:yyyy-MM-dd}");

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
