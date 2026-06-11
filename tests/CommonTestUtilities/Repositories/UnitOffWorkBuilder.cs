using BetweenTheLines.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories;
public class UnitOffWorkBuilder
{
    public static IUnitOffWork Build()
    {
        var mock = new Mock<IUnitOffWork>();

        return mock.Object;
    }
}
