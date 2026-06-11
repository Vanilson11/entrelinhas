using BetweenTheLines.Communication.Enums;
using BetweenTheLines.Communication.Requests;
using Bogus;

namespace CommonTestUtilities.Requests;
public class RequestReadingSheetJsonBuilder
{
    public static RequestReadingSheetJson Build()
    {
        return new Faker<RequestReadingSheetJson>()
            .RuleFor(sheet => sheet.Title_book, faker => faker.Commerce.ProductName())
            .RuleFor(sheet => sheet.Author_book, faker => faker.Commerce.ProductName())
            .RuleFor(sheet => sheet.Num_pag, faker => faker.Random.Int(5, 2000))
            .RuleFor(sheet => sheet.Gender, faker => faker.Commerce.ProductName())
            .RuleFor(sheet => sheet.Publisher, faker => faker.Commerce.ProductName())
            .RuleFor(sheet => sheet.Date_start, faker => faker.Date.Past())
            .RuleFor(sheet => sheet.Date_end, faker => faker.Date.Past())
            .RuleFor(sheet => sheet.Rating, faker => faker.PickRandom<Rating>());
    }
}
