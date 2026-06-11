using BetweenTheLines.Communication.Requests;
using Bogus;

namespace CommonTestUtilities.Requests;

public class RequestUpdateProfileJsonBuilder
{
    public static RequestUpdateProfileJson Build()
    {
        return new Faker<RequestUpdateProfileJson>()
            .RuleFor(r => r.Name, faker => faker.Person.FirstName)
            .RuleFor(r => r.Email, (faker, r) => faker.Internet.Email(r.Name));
    }
}
