using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Domain.Services.LoggedUser;

public interface ILoggedUser
{
    Task<User> Get();
}
