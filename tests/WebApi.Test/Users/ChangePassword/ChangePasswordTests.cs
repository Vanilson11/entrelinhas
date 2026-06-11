using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.Users.ChangePassword;

public class ChangePasswordTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/users/change-password";
    private readonly string _token;
    private readonly string _password;
    private readonly string _email;
    public ChangePasswordTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
        _password = webApplicationFactory.User1.GetPassword();
        _email = webApplicationFactory.User1.GetEmail();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestChangePasswordJsonBuilder.Build();
        request.CurrentPassword = _password;

        var result = await DoPut(requestUri: METHOD, request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var logginRequest = new RequestDoLoginJson
        {
            Email = _email,
            Password = _password
        };

        result = await DoPost(requestUri: "api/login", request: logginRequest);
        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        logginRequest.Password = request.NewPassword;

        result = await DoPost(requestUri: "api/login", request: logginRequest);
        result.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Current_Password_Different_Password(string culture)
    {
        var request = RequestChangePasswordJsonBuilder.Build();

        var result = await DoPut(requestUri: METHOD, request: request, token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(error => error.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager
            .GetString("CURRENT_PASSWORD_DIFFERENT_PASSWORD", new CultureInfo(culture));

        errors.Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(expectedMessage));
    }
}
