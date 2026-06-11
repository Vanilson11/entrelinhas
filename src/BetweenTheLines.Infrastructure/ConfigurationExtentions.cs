using Microsoft.Extensions.Configuration;

namespace BetweenTheLines.Infrastructure;
public static class ConfigurationExtentions
{
    public static bool IsTestEnvironment(this IConfiguration configuration)
    {
        return configuration.GetValue<bool>("InMemoryTest");
    }
}
