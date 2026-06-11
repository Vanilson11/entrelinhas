using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.Login.DoLogin;
public class DoLoginTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/login";
    private readonly string _name;
    private readonly string _email;
    private readonly string _password;

    public DoLoginTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _name = webApplicationFactory.User1.GetName();
        _email = webApplicationFactory.User1.GetEmail();
        _password = webApplicationFactory.User1.GetPassword();
    }

    [Fact]
    public async Task Success()
    {
        var request = new RequestDoLoginJson()
        {
            Email = _email,
            Password = _password
        };

        var result = await DoPost(requestUri: METHOD, request: request);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("name").GetString().ShouldBe(_name);
        response.RootElement.GetProperty("token").GetString().ShouldNotBeNullOrWhiteSpace();
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Invalid_Login(string cultureInfo)
    {
        var request = RequestDoLoginJsonBuilder.Build();
        request.Email = _email;

        var result = await DoPost(requestUri: METHOD, request: request, culture: cultureInfo);

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("INVALID_LOGIN", new CultureInfo(cultureInfo));

        errors.Single().ShouldSatisfyAllConditions(error => error.GetString().ShouldBe(expectedMessage));
    }
}
