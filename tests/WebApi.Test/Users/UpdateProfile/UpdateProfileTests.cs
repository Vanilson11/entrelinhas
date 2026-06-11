using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.Users.UpdateProfile;

public class UpdateProfileTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/users/profile";
    private readonly string _token;
    private readonly string _email;
    public UpdateProfileTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
        _email = webApplicationFactory.User_Admin.GetEmail();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestUpdateProfileJsonBuilder.Build();

        var result = await DoPut(requestUri: METHOD, request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Name_Empty(string culture)
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Name = string.Empty;

        var result = await DoPut(requestUri: METHOD, request: request, token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errorMessages = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(e => e.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager
            .GetString("NAM_EMPTY", new CultureInfo(culture));

        errorMessages.Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(expectedMessage));
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_User_With_Email_Exists(string culture)
    {
        var request = RequestUpdateProfileJsonBuilder.Build();
        request.Email = _email;

        var result = await DoPut(requestUri: METHOD, request: request, token: _token, culture: culture);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        using var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errorMessages = response.RootElement.GetProperty("errorMessages").EnumerateArray()
            .Select(e => e.GetString()).ToList();

        var expectedMessage = ResourceErrorMessages.ResourceManager
            .GetString("EMAIL_ALREADY_REGISTERED", new CultureInfo(culture));

        errorMessages.Single()
            .ShouldSatisfyAllConditions(error => error.ShouldBe(expectedMessage));
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var request = RequestUpdateProfileJsonBuilder.Build();

        var result = await DoPut(requestUri: METHOD, request: request);

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
