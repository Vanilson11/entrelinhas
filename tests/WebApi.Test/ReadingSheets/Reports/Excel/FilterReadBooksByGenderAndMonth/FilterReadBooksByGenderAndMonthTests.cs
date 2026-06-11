using Shouldly;
using System.Net;

namespace WebApi.Test.ReadingSheets.Reports.Excel.FilterReadBooksByGenderAndMonth;

public class FilterReadBooksByGenderAndMonthTests : BetweenTheLinesClassFixture
{
    private const string METHOD = "api/reports/books-read-by-gender";
    private readonly string _token;
    private readonly string _tokenAdmin;
    private readonly DateTime? _dateEnd;
    private readonly string _gender;
    public FilterReadBooksByGenderAndMonthTests(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User2.GetToken();
        _tokenAdmin = webApplicationFactory.User_Admin.GetToken();
        _dateEnd = webApplicationFactory.User_Reading_Sheet2.GetDateEnd();
        _gender = webApplicationFactory.User_Reading_Sheet2.GetGenderBook();
    }

    [Fact]
    public async Task Success()
    {
        var result = await DoGet(requestUri: $"{METHOD}/excel?gender={_gender}&month={_dateEnd: yyyy-MM}", token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Success_Empty()
    {
        var result = await DoGet(requestUri: $"{METHOD}/excel?gender={_gender}&month={_dateEnd: yyyy-MM}", token: _tokenAdmin);

        result.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Error_Unauthorized_User()
    {
        var result = await DoGet(requestUri: $"{METHOD}/excel?gender={_gender}&month={_dateEnd: yyyy-MM}");

        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
