using BetweenTheLines.Communication.Requests;
using Bogus;

namespace CommonTestUtilities.Requests;

public class RequestChangePasswordJsonBuilder
{
    public static RequestChangePasswordJson Build()
    {
        return new Faker<RequestChangePasswordJson>()
            .RuleFor(r => r.CurrentPassword, faker => faker.Internet.Password(prefix: "!Aa1"))
            .RuleFor(r => r.NewPassword, faker => faker.Internet.Password(prefix: "!Aa1"));
    }
}
