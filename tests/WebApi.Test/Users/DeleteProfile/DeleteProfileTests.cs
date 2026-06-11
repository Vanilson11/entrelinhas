using BetweenTheLines.Communication.Requests;
using Shouldly;
using System.Net;

namespace WebApi.Test.Users.DeleteProfile;

public class DeleteProfileTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/users/delete-profile";
    private readonly string _token;
    private readonly string _email;
    private readonly string _password;
    public DeleteProfileTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User1.GetToken();
        _email = webApplicationFactory.User1.GetEmail();
        _password = webApplicationFactory.User1.GetPassword();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoDelete(requestUri: METHOD, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var loginRequest = new RequestDoLoginJson
        {
            Email = _email,
            Password = _password
        };

        result = await DoPost(requestUri: "api/login", request: loginRequest);
        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
