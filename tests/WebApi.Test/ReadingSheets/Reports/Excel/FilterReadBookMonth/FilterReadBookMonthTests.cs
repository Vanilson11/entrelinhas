using Shouldly;
using System.Net;
using System.Net.Mime;

namespace WebApi.Test.ReadingSheets.Reports.Excel.FilterReadBookMonth;

public class FilterReadBookMonthTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/reports/books-read";
    private readonly string _token;
    private readonly string _tokenAdmin;
    private readonly DateTime? _dateEnd;
    public FilterReadBookMonthTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User2.GetToken();
        _tokenAdmin = webApplicationFactory.User_Admin.GetToken();
        _dateEnd = webApplicationFactory.User_Reading_Sheet2.GetDateEnd();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(requestUri: $"{METHOD}/excel?month={_dateEnd:yyyy-MM}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);

        result.Content.Headers.ContentType.ShouldNotBeNull();
        result.Content.Headers.ContentType.MediaType.ShouldBe(MediaTypeNames.Application.Octet);
    }

    [Fact]
    public async Task Success_Empty()
    {
        var result = await DoGet(requestUri: $"{METHOD}/excel?month={_dateEnd:yyyy-MM}", token: _tokenAdmin);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        result.Content.Headers.ContentType.ShouldBeNull();
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var result = await DoGet(requestUri: $"{METHOD}/excel?month={_dateEnd:yyyy-MM}");

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
