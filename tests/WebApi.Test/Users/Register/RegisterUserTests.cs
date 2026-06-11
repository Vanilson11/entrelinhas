using BetweenTheLines.Exception;
using CommonTestUtilities.Requests;
using Shouldly;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace WebApi.Test.Users.Register;
public class RegisterUserTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/users";
    private readonly string _email;

    public RegisterUserTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _email = webApplicationFactory.User1.GetEmail();
    }

    [Fact]
    public async Task Sucess()
    {
        var request = RequestRegisterUserJsonBuilder.Build();

        var result = await DoPost(requestUri: METHOD, request: request);

        result.StatusCode.ShouldBe(HttpStatusCode.Created);

        var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("name").GetString().ShouldBe(request.Name);
        response.RootElement.GetProperty("token").GetString().ShouldNotBeNullOrWhiteSpace();
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Name_Empty(string cultureInfo)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        request.Name = string.Empty;

        var resutl = await DoPost(requestUri: METHOD, request: request, culture: cultureInfo);

        resutl.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var body = await resutl.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("NAM_EMPTY", new CultureInfo(cultureInfo));

        errors.Single().ShouldSatisfyAllConditions(error => error.GetString().ShouldBe(expectedMessage));
    }

    [Theory]
    [ClassData(typeof(CultureInfoInlineDataTest))]
    public async Task Error_Email_Allready_Registered(string cultureInfo)
    {
        var request = RequestRegisterUserJsonBuilder.Build();
        request.Email = _email;

        var result = await DoPost(requestUri: METHOD, request: request, culture: cultureInfo);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray();

        var expectedMessage = ResourceErrorMessages.ResourceManager.GetString("EMAIL_ALREADY_REGISTERED", new CultureInfo(cultureInfo));

        errors.Single().ShouldSatisfyAllConditions(error => error.GetString().ShouldBe(expectedMessage));
    }
}
