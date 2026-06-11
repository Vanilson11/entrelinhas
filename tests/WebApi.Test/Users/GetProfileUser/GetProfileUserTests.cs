using Shouldly;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.Users.GetProfileUser;

public class GetProfileUserTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/users/profile";
    private readonly string _token;
    public GetProfileUserTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(requestUri: METHOD, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("name").GetString().ShouldNotBeNullOrWhiteSpace();
        response.RootElement.GetProperty("email").GetString().ShouldNotBeNullOrWhiteSpace();
        response.RootElement.GetProperty("role").GetString().ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var result = await DoGet(requestUri: METHOD);

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
