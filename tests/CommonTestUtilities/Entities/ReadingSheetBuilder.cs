using BetweenTheLines.Domain.Entities;
using Bogus;

namespace CommonTestUtilities.Entities;

public class ReadingSheetBuilder
{
    public static List<ReadingSheet> Collection(User user, uint count = 2)
    {
        var list = new List<ReadingSheet>();

        if (count == 0) count = 1;

        var readingSheetId = 1;

        for(int i = 0; i < count; i++)
        {
            var readingSheet = Build(user);

            readingSheet.Id = readingSheetId++;

            list.Add(readingSheet);
        }

        return list;
    }

    public static ReadingSheet Build(User user, DateTime? dateEnd = null)
    {
        return new Faker<ReadingSheet>()
            .RuleFor(r => r.Id, _ => 1)
            .RuleFor(r => r.Title_book, faker => faker.Commerce.ProductName())
            .RuleFor(r => r.Author_book, faker => faker.Person.FirstName)
            .RuleFor(r => r.Num_pag, faker => faker.Random.Int(min: 6, max: 3000))
            .RuleFor(r => r.Gender, faker => faker.Person.FirstName)
            .RuleFor(r => r.Publisher, faker => faker.Person.FirstName)
            .RuleFor(r => r.Date_start, faker => faker.Date.Past())
            .RuleFor(r => r.Date_end, _ => dateEnd)
            .RuleFor(r => r.Review, faker => faker.Commerce.ProductDescription())
            .RuleFor(r => r.Rating, faker => faker.PickRandom<BetweenTheLines.Domain.Enums.Rating>())
            .RuleFor(r => r.UserId, _ => user.Id);
    }
}
