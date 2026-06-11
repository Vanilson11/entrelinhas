using Shouldly;
using System.Text.Json;

namespace WebApi.Test.ReadingSheets.GetAll;

public class GetAllReadingSheetsTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/readingSheet";
    private readonly string _token;
    public GetAllReadingSheetsTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(requestUri: METHOD, token: _token);

        result.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("readingSheets").EnumerateArray().ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var result = await DoGet(requestUri: METHOD);

        result.StatusCode.ShouldBe(System.Net.HttpStatusCode.Unauthorized);
    }
}
